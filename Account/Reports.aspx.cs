using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;

            if (!IsPostBack)
            {
                txtFrom.Text = DateTime.Today.AddDays(-7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                BindReports();
            }
        }

        protected void Period_Changed(object sender, EventArgs e)
        {
            pnlCustomRange.Visible = ddlPeriod.SelectedValue == "custom";
            BindReports();
        }

        protected void btnApplyRange_Click(object sender, EventArgs e) => BindReports();

        (DateTime from, DateTime to) GetSelectedRange()
        {
            DateTime today = DateTime.Today;
            switch (ddlPeriod.SelectedValue)
            {
                case "today":
                    return (today, today.AddDays(1));
                case "30d":
                    return (today.AddDays(-29), today.AddDays(1));
                case "custom":
                    DateTime from = DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var f) ? f : today.AddDays(-7);
                    DateTime to = DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t) ? t.AddDays(1) : today.AddDays(1);
                    if (to <= from) to = from.AddDays(1); // guard against an inverted range
                    return (from, to);
                default: // "7d"
                    return (today.AddDays(-6), today.AddDays(1));
            }
        }

        void BindReports()
        {
            var (from, to) = GetSelectedRange();

            try
            {
                lblRevenue.Text = DatabaseHelper.GetRevenueForRange(from, to).ToString("0.00");
                int orderCount = DatabaseHelper.GetOrderCountForRange(from, to);
                lblOrderCount.Text = orderCount.ToString();
                lblAvgOrder.Text = DatabaseHelper.GetAverageOrderValue(from, to).ToString("0.00");

                var channels = DatabaseHelper.GetOnlineVsInPerson(from, to);
                int online = 0, inPerson = 0;
                foreach (System.Data.DataRow row in channels.Rows)
                {
                    if (row["Channel"].ToString() == "Online") online = Convert.ToInt32(row["OrderCount"]);
                    else inPerson = Convert.ToInt32(row["OrderCount"]);
                }
                lblOnlineVsInPerson.Text = $"{online} online / {inPerson} in-person";

                var peakHours = DatabaseHelper.GetPeakHours(from, to);
                if (peakHours.Rows.Count == 0)
                {
                    lblNoPeakData.Visible = true;
                    rptPeakHours.DataSource = null;
                }
                else
                {
                    int maxCount = peakHours.Rows.Cast<System.Data.DataRow>().Max(r => Convert.ToInt32(r["OrderCount"]));
                    var view = peakHours.Rows.Cast<System.Data.DataRow>().Select(r =>
                    {
                        int hour = Convert.ToInt32(r["HourOfDay"]);
                        int count = Convert.ToInt32(r["OrderCount"]);
                        return new
                        {
                            HourLabel = (hour % 12 == 0 ? 12 : hour % 12) + (hour < 12 ? "am" : "pm"),
                            OrderCount = count,
                            BarPercent = maxCount == 0 ? 0 : (count * 100 / maxCount)
                        };
                    }).ToList();
                    lblNoPeakData.Visible = false;
                    rptPeakHours.DataSource = view;
                }
                rptPeakHours.DataBind();

                var topSellers = DatabaseHelper.GetTopSellersForRange(from, to);
                rptTopSellers.DataSource = topSellers;
                rptTopSellers.DataBind();
                lblNoTopSellers.Visible = topSellers.Rows.Count == 0;

                // Feedback and cancellations are shown all-time (not period-scoped)
                // since they're relatively rare events best viewed in full.
                var feedbackSummary = DatabaseHelper.GetFeedbackSummary();
                if (feedbackSummary.Rows.Count > 0 && feedbackSummary.Rows[0]["AvgRating"] != DBNull.Value)
                {
                    lblAvgRating.Text = Convert.ToDecimal(feedbackSummary.Rows[0]["AvgRating"]).ToString("0.0");
                    lblReviewCount.Text = feedbackSummary.Rows[0]["TotalReviews"].ToString();
                }
                else { lblAvgRating.Text = "-"; lblReviewCount.Text = "0"; }

                var feedback = DatabaseHelper.GetRecentFeedback();
                rptFeedback.DataSource = feedback;
                rptFeedback.DataBind();
                lblNoFeedback.Visible = feedback.Rows.Count == 0;

                lblCancelledCount.Text = DatabaseHelper.GetCancelledOrderCount().ToString();
                var cancellations = DatabaseHelper.GetCancellationReport();
                rptCancellations.DataSource = cancellations;
                rptCancellations.DataBind();
                lblNoCancellations.Visible = cancellations.Rows.Count == 0;

                BindCharts(from, to, online, inPerson);
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.Reports.BindReports", ex);
                lblRevenue.Text = "-"; lblOrderCount.Text = "-"; lblAvgOrder.Text = "-"; lblOnlineVsInPerson.Text = "-";
            }
        }

        // Builds the JS data arrays Chart.js reads (see the <script> block in
        // Reports.aspx). Every number here comes straight from the same
        // queries backing the KPI cards above - nothing invented for the
        // chart specifically, so the visuals can't drift out of sync with
        // the numbers next to them.
        void BindCharts(DateTime from, DateTime to, int online, int inPerson)
        {
            var sb = new StringBuilder();

            try
            {
                var trend = DatabaseHelper.GetSalesTrendByDay(from, to);
                if (trend.Rows.Count == 0)
                {
                    lblNoTrend.Visible = true;
                }
                else
                {
                    lblNoTrend.Visible = false;
                    var labels = trend.Rows.Cast<System.Data.DataRow>()
                        .Select(r => JsString(Convert.ToDateTime(r["OrderDate"]).ToString("dd MMM", CultureInfo.InvariantCulture)));
                    var onlineVals = trend.Rows.Cast<System.Data.DataRow>()
                        .Select(r => Convert.ToDecimal(r["OnlineRevenue"]).ToString("0.00", CultureInfo.InvariantCulture));
                    var inPersonVals = trend.Rows.Cast<System.Data.DataRow>()
                        .Select(r => Convert.ToDecimal(r["InPersonRevenue"]).ToString("0.00", CultureInfo.InvariantCulture));

                    sb.Append("window.cafe101TrendLabels=[").Append(string.Join(",", labels)).Append("];");
                    sb.Append("window.cafe101TrendOnline=[").Append(string.Join(",", onlineVals)).Append("];");
                    sb.Append("window.cafe101TrendInPerson=[").Append(string.Join(",", inPersonVals)).Append("];");
                }

                if (online > 0 || inPerson > 0)
                {
                    sb.Append("window.cafe101ChannelLabels=[\"Online\",\"In-person\"];");
                    sb.Append("window.cafe101ChannelValues=[").Append(online).Append(",").Append(inPerson).Append("];");
                }

                var byCategory = DatabaseHelper.GetRevenueByCategory(from, to);
                lblNoCategory.Visible = byCategory.Rows.Count == 0;
                if (byCategory.Rows.Count > 0)
                {
                    var catLabels = byCategory.Rows.Cast<System.Data.DataRow>().Select(r => JsString(r["Category"].ToString()));
                    var catVals = byCategory.Rows.Cast<System.Data.DataRow>()
                        .Select(r => Convert.ToDecimal(r["Revenue"]).ToString("0.00", CultureInfo.InvariantCulture));
                    sb.Append("window.cafe101CategoryLabels=[").Append(string.Join(",", catLabels)).Append("];");
                    sb.Append("window.cafe101CategoryValues=[").Append(string.Join(",", catVals)).Append("];");
                }

                var byPayment = DatabaseHelper.GetPaymentMethodDistribution(from, to);
                lblNoPayment.Visible = byPayment.Rows.Count == 0;
                if (byPayment.Rows.Count > 0)
                {
                    var payLabels = byPayment.Rows.Cast<System.Data.DataRow>().Select(r => JsString(r["Method"].ToString()));
                    var payVals = byPayment.Rows.Cast<System.Data.DataRow>().Select(r => r["OrderCount"].ToString());
                    sb.Append("window.cafe101PaymentLabels=[").Append(string.Join(",", payLabels)).Append("];");
                    sb.Append("window.cafe101PaymentValues=[").Append(string.Join(",", payVals)).Append("];");
                }

                var delivery = DatabaseHelper.GetDeliveryPerformance(from, to);
                if (delivery.Rows.Count > 0)
                {
                    int total = Convert.ToInt32(delivery.Rows[0]["TotalDeliveries"]);
                    int completed = Convert.ToInt32(delivery.Rows[0]["Completed"]);
                    int outstanding = Convert.ToInt32(delivery.Rows[0]["Outstanding"]);
                    lblTotalDeliveries.Text = total.ToString();
                    lblCompletedDeliveries.Text = completed.ToString();
                    lblOutstandingDeliveries.Text = outstanding.ToString();
                    lblDeliveryCompletionRate.Text = total == 0 ? "0" : Math.Round(completed * 100.0 / total).ToString();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.Reports.BindCharts", ex);
            }

            litChartData.Text = sb.ToString();
        }

        // Minimal, safe JS string-literal escaping for the handful of
        // server-generated labels (dates, category names) injected into the
        // inline script - avoids a JSON library dependency for this small a job.
        static string JsString(string value)
        {
            if (value == null) return "null";
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
