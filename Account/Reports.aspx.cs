using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class Reports : System.Web.UI.Page
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;

            if (!IsPostBack)
            {
                txtFrom.Text = DateTime.Today.AddDays(-7).ToString("yyyy-MM-dd", Inv);
                txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd", Inv);
                BindReports();
            }
        }

        // 28.4 -> "28 min", NULL -> a dash
        protected string Mins(object v)
        {
            if (v == null || v == DBNull.Value) return "&mdash;";
            return Math.Round(Convert.ToDouble(v)).ToString("0", Inv) + " min";
        }

        // 4.33, 6 -> "4.3 / 5 (6 ratings)"
        protected string Rating(object avg, object count)
        {
            if (avg == null || avg == DBNull.Value) return "&mdash;";
            int n = count == null || count == DBNull.Value ? 0 : Convert.ToInt32(count);
            return Convert.ToDouble(avg).ToString("0.0", Inv) + " / 5 (" + n + (n == 1 ? " rating)" : " ratings)");
        }

        protected void Period_Changed(object sender, EventArgs e)
        {
            pnlCustomRange.Visible = ddlPeriod.SelectedValue == "custom";
            BindReports();
        }

        protected void btnApplyRange_Click(object sender, EventArgs e) => BindReports();

        // Shows / hides the pending-orders list. The rest of the page is
        // rebound too so the charts survive the postback.
        protected void btnPending_Click(object sender, EventArgs e)
        {
            pnlPending.Visible = !pnlPending.Visible;
            BindReports();
        }

        // Returns [start, end) - end is exclusive (midnight after the last day).
        (DateTime start, DateTime end) GetSelectedRange()
        {
            DateTime today = DateTime.Today;
            DateTime start, end;
            switch (ddlPeriod.SelectedValue)
            {
                case "today":
                    start = today; end = today.AddDays(1); break;
                case "30d":
                    start = today.AddDays(-29); end = today.AddDays(1); break;
                case "custom":
                    start = DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", Inv, DateTimeStyles.None, out var f) ? f : today.AddDays(-7);
                    end = DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", Inv, DateTimeStyles.None, out var t) ? t.AddDays(1) : today.AddDays(1);
                    if (end <= start) end = start.AddDays(1);          // inverted range guard
                    if ((end - start).TotalDays > 366) start = end.AddDays(-366); // date-spine recursion limit
                    break;
                default: // "7d"
                    start = today.AddDays(-6); end = today.AddDays(1); break;
            }
            return (start, end);
        }

        // Runs one report section; if it fails, only that section is affected
        // (previously one failing query blanked the KPI cards AND all charts).
        void Guard(string where, Action work, Action onFail = null)
        {
            try { work(); }
            catch (Exception ex)
            {
                Logger.LogError("Account.Reports." + where, ex);
                if (onFail != null) onFail();
            }
        }

        void BindReports()
        {
            var (start, end) = GetSelectedRange();
            bool singleDay = (end - start).TotalDays <= 1;
            var js = new StringBuilder();
            decimal revenue = 0m;

            lblPeriodNote.Text = singleDay
                ? start.ToString("dd MMM yyyy", Inv)
                : start.ToString("dd MMM yyyy", Inv) + " to " + end.AddDays(-1).ToString("dd MMM yyyy", Inv);

            // ── KPI cards + online/in-person (ONE query, so they always agree) ──
            Guard("Summary", () =>
            {
                var s = ReportsData.GetSalesSummary(start, end);
                revenue = s.Revenue;
                lblRevenue.Text = "R" + s.Revenue.ToString("0.00");
                lblOrderCount.Text = s.Orders.ToString();
                lblAvgOrder.Text = "R" + s.AverageOrder.ToString("0.00");
                lblOnlineVsInPerson.Text = s.OnlineOrders + " online / " + s.InPersonOrders + " in-person";
                lblOnlineVsInPersonRevenue.Text = "R" + s.OnlineRevenue.ToString("0.00") + " online, R" + s.InPersonRevenue.ToString("0.00") + " in-person";

                lblNoChannel.Visible = s.Orders == 0;
                if (s.Orders > 0)
                {
                    js.Append("window.cafe101ChannelLabels=[\"Online\",\"In-person\"];");
                    js.Append("window.cafe101ChannelValues=[").Append(s.OnlineOrders).Append(",").Append(s.InPersonOrders).Append("];");
                }
            }, () =>
            {
                lblRevenue.Text = "-"; lblOrderCount.Text = "-"; lblAvgOrder.Text = "-";
                lblOnlineVsInPerson.Text = "-"; lblOnlineVsInPersonRevenue.Text = "";
            });

            // ── Sales trend (hourly for a single day, daily otherwise) ──
            Guard("Trend", () =>
            {
                DataTable trend = singleDay
                    ? ReportsData.GetSalesTrendByHour(start, end)
                    : ReportsData.GetSalesTrendByDay(start, end);

                var rows = trend.Rows.Cast<DataRow>().ToList();
                decimal sum = rows.Sum(r => Convert.ToDecimal(r["OnlineRevenue"]) + Convert.ToDecimal(r["InPersonRevenue"]));
                bool any = sum > 0;
                lblNoTrend.Visible = !any;

                if (any)
                {
                    string fmt = singleDay ? "HH:mm" : "dd MMM";
                    js.Append("window.cafe101TrendLabels=[").Append(string.Join(",", rows.Select(r => JsString(Convert.ToDateTime(r["Bucket"]).ToString(fmt, Inv))))).Append("];");
                    js.Append("window.cafe101TrendOnline=[").Append(string.Join(",", rows.Select(r => Convert.ToDecimal(r["OnlineRevenue"]).ToString("0.00", Inv)))).Append("];");
                    js.Append("window.cafe101TrendInPerson=[").Append(string.Join(",", rows.Select(r => Convert.ToDecimal(r["InPersonRevenue"]).ToString("0.00", Inv)))).Append("];");
                    js.Append("window.cafe101TrendTotal=[").Append(string.Join(",", rows.Select(r => (Convert.ToDecimal(r["OnlineRevenue"]) + Convert.ToDecimal(r["InPersonRevenue"])).ToString("0.00", Inv)))).Append("];");

                    lblTrendTotal.Text = "Chart total: R" + sum.ToString("0.00") +
                        (sum == revenue ? " (matches Revenue above)" : " (Revenue above: R" + revenue.ToString("0.00") + " - please check)");
                }
                else lblTrendTotal.Text = "";
            });

            // ── Pending orders button (+ list when opened) ──
            Guard("Pending", () =>
            {
                var pending = ReportsData.GetPendingOrders();
                btnPending.Text = (pnlPending.Visible ? "Hide pending orders" : "Pending orders") + " (" + pending.Rows.Count + ")";
                if (pnlPending.Visible)
                {
                    rptPending.DataSource = pending;
                    rptPending.DataBind();
                    lblNoPending.Visible = pending.Rows.Count == 0;
                }
            });

            // ── Category + payment doughnuts ──
            Guard("Category", () =>
            {
                var byCategory = DatabaseHelper.GetRevenueByCategory(start, end);
                lblNoCategory.Visible = byCategory.Rows.Count == 0;
                if (byCategory.Rows.Count > 0)
                {
                    js.Append("window.cafe101CategoryLabels=[").Append(string.Join(",", byCategory.Rows.Cast<DataRow>().Select(r => JsString(r["Category"].ToString())))).Append("];");
                    js.Append("window.cafe101CategoryValues=[").Append(string.Join(",", byCategory.Rows.Cast<DataRow>().Select(r => Convert.ToDecimal(r["Revenue"]).ToString("0.00", Inv)))).Append("];");
                }
            });

            Guard("Payment", () =>
            {
                var byPayment = DatabaseHelper.GetPaymentMethodDistribution(start, end);
                lblNoPayment.Visible = byPayment.Rows.Count == 0;
                if (byPayment.Rows.Count > 0)
                {
                    js.Append("window.cafe101PaymentLabels=[").Append(string.Join(",", byPayment.Rows.Cast<DataRow>().Select(r => JsString(r["Method"].ToString())))).Append("];");
                    js.Append("window.cafe101PaymentValues=[").Append(string.Join(",", byPayment.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["OrderCount"]).ToString(Inv)))).Append("];");
                }
            });

            // ── Delivery performance ──
            Guard("Delivery", () =>
            {
                var d = ReportsData.GetDeliveryPerformance(start, end);
                int total = 0, completed = 0, outstanding = 0;
                if (d.Rows.Count > 0)
                {
                    total = Convert.ToInt32(d.Rows[0]["TotalDeliveries"]);
                    completed = Convert.ToInt32(d.Rows[0]["Completed"]);
                    outstanding = Convert.ToInt32(d.Rows[0]["Outstanding"]);
                }
                lblTotalDeliveries.Text = total.ToString();
                lblCompletedDeliveries.Text = completed.ToString();
                lblOutstandingDeliveries.Text = outstanding.ToString();
                lblDeliveryCompletionRate.Text = total == 0 ? "0" : Math.Round(completed * 100.0 / total).ToString();
            });

            // ── Delivery times + per delivery person (needs the tracking columns; hides itself if absent) ──
            Guard("DeliveryTimes", () =>
            {
                var tm = ReportsData.GetDeliveryTimes(start, end);
                lblAvgDeliveryTotal.Text = tm.Rows.Count > 0 ? Mins(tm.Rows[0]["AvgTotalMinutes"]) : "&mdash;";
                lblAvgDeliveryRoad.Text = tm.Rows.Count > 0 ? Mins(tm.Rows[0]["AvgOnRoadMinutes"]) : "&mdash;";
                var staff = ReportsData.GetDeliveryByStaff(start, end);
                rptDrivers.DataSource = staff;
                rptDrivers.DataBind();
                lblNoDrivers.Visible = staff.Rows.Count == 0;
            });

            // ── Peak hours ──
            Guard("PeakHours", () =>
            {
                var peak = DatabaseHelper.GetPeakHours(start, end);
                lblNoPeakData.Visible = peak.Rows.Count == 0;
                if (peak.Rows.Count == 0) { rptPeakHours.DataSource = null; }
                else
                {
                    int max = peak.Rows.Cast<DataRow>().Max(r => Convert.ToInt32(r["OrderCount"]));
                    rptPeakHours.DataSource = peak.Rows.Cast<DataRow>().Select(r =>
                    {
                        int hour = Convert.ToInt32(r["HourOfDay"]);
                        int count = Convert.ToInt32(r["OrderCount"]);
                        return new
                        {
                            HourLabel = (hour % 12 == 0 ? 12 : hour % 12) + (hour < 12 ? "am" : "pm"),
                            OrderCount = count,
                            BarPercent = max == 0 ? 0 : (count * 100 / max)
                        };
                    }).ToList();
                }
                rptPeakHours.DataBind();
            });

            // ── Top sellers ──
            Guard("TopSellers", () =>
            {
                var top = DatabaseHelper.GetTopSellersForRange(start, end);
                rptTopSellers.DataSource = top;
                rptTopSellers.DataBind();
                lblNoTopSellers.Visible = top.Rows.Count == 0;
            });

            // ── Feedback (all-time) ──
            Guard("FeedbackSummary", () =>
            {
                var fs = ReportsData.GetFeedbackSummaryAll();   // service ratings + item reviews
                if (fs.Rows.Count > 0 && fs.Rows[0]["AvgRating"] != DBNull.Value)
                {
                    lblAvgRating.Text = Convert.ToDecimal(fs.Rows[0]["AvgRating"]).ToString("0.0");
                    lblReviewCount.Text = fs.Rows[0]["TotalReviews"].ToString();
                }
                else { lblAvgRating.Text = "-"; lblReviewCount.Text = "0"; }
            }, () => { lblAvgRating.Text = "-"; lblReviewCount.Text = "0"; });

            Guard("Feedback", () =>
            {
                var feedback = ReportsData.GetRecentFeedback(20);
                rptFeedback.DataSource = feedback;
                rptFeedback.DataBind();
                lblNoFeedback.Visible = feedback.Rows.Count == 0;
            });

            // ── Cancellations (all-time) ──
            Guard("CancelledCount", () =>
            {
                lblCancelledCount.Text = DatabaseHelper.GetCancelledOrderCount().ToString();
            }, () => { lblCancelledCount.Text = "-"; });

            Guard("Cancellations", () =>
            {
                var c = DatabaseHelper.GetCancellationReport();
                rptCancellations.DataSource = c;
                rptCancellations.DataBind();
                lblNoCancellations.Visible = c.Rows.Count == 0;
            });

            litChartData.Text = "<script>" + js.ToString() + "</script>";
        }

        // ── Markup helpers ──
        protected static string Waiting(object minutes)
        {
            int m = (minutes == null || minutes == DBNull.Value) ? 0 : Convert.ToInt32(minutes);
            if (m < 0) m = 0;
            if (m < 60) return m + " min";
            if (m < 1440) return (m / 60) + " h " + (m % 60) + " min";
            return (m / 1440) + " day(s)";
        }

        protected static string StatusColor(object status)
        {
            switch (Convert.ToString(status))
            {
                case "Pending": return "#E8B04A";
                case "Preparing": return "#6FB7E9";
                default: return "inherit";
            }
        }

        // Safe JS string literal for labels injected into the inline script.
        static string JsString(string value)
        {
            if (value == null) return "null";
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"")
                               .Replace("\r", " ").Replace("\n", " ")
                               .Replace("<", "\\u003c").Replace(">", "\\u003e") + "\"";
        }
    }
}