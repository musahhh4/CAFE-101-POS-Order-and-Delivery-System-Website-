using System;
using System.Collections.Generic;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class TrackOrder : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string q = Request.QueryString["id"];
            if (!IsPostBack && !string.IsNullOrEmpty(q))
            {
                txtOrderId.Text = q;
                LookUp();
            }
        }

        protected void btnTrack_Click(object sender, EventArgs e) => LookUp();

        void LookUp()
        {
            lblError.Visible = false;
            pnlResult.Visible = false;
            pnlOtp.Visible = false;

            if (!int.TryParse(txtOrderId.Text.Trim(), out int orderId))
            {
                lblError.Visible = true; lblError.Text = "Please enter a valid order number.";
                return;
            }

            try
            {
                var dt = DatabaseHelper.GetOrderStatus(orderId);
                if (dt.Rows.Count == 0)
                {
                    lblError.Visible = true; lblError.Text = "We couldn't find an order with that number.";
                    return;
                }

                var row = dt.Rows[0];
                string status = row["Status"].ToString();
                string orderType = row["OrderType"].ToString();

                lblOrderId.Text = orderId.ToString();
                lblType.Text = orderType == "Delivery" ? "Delivery" : "Collection";
                if (!(row["ScheduledText"] is DBNull))
                    lblType.Text += " - scheduled for " + row["ScheduledText"];
                lblTime.Text = row["OrderTime"].ToString();
                lblTotal.Text = Convert.ToDecimal(row["TotalAmount"]).ToString("0.00");

                // Two lifecycle paths, matching the Orders.Status check-constraint values
                List<(string label, string[] doneWhen)> steps;
                if (orderType == "Delivery")
                {
                    steps = new List<(string, string[])> {
                        ("Received",         new[]{"Pending","Preparing","Ready","OutForDelivery","Delivered"}),
                        ("Preparing",        new[]{"Preparing","Ready","OutForDelivery","Delivered"}),
                        ("Ready",            new[]{"Ready","OutForDelivery","Delivered"}),
                        ("Out for delivery", new[]{"OutForDelivery","Delivered"}),
                        ("Delivered",        new[]{"Delivered"}),
                    };
                }
                else
                {
                    steps = new List<(string, string[])> {
                        ("Received",             new[]{"Pending","Preparing","Ready","ReadyForCollection","Collected"}),
                        ("Preparing",            new[]{"Preparing","Ready","ReadyForCollection","Collected"}),
                        ("Ready for collection", new[]{"Ready","ReadyForCollection","Collected"}),
                        ("Collected",            new[]{"Collected"}),
                    };
                }

                var view = new List<object>();
                foreach (var s in steps)
                    view.Add(new { Label = s.label, Done = Array.IndexOf(s.doneWhen, status) >= 0 });

                rptSteps.DataSource = view;
                rptSteps.DataBind();
                pnlResult.Visible = true;

                ShowOtpIfOwner(orderId, orderType);
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("TrackOrder.aspx.cs", ex);
                lblError.Visible = true; lblError.Text = "Order status is temporarily unavailable. Please try again shortly.";
            }
        }

        // Only the logged-in customer who placed the order ever sees its code.
        void ShowOtpIfOwner(int orderId, string orderType)
        {
            if (orderType != "Delivery") return;
            if (Session["Role"]?.ToString() != "Customer" || Session["UserId"] == null) return;
            try
            {
                string otp = DeliveryOtp.GetForOwner(orderId, Convert.ToInt32(Session["UserId"]));
                if (otp == null) return;
                lblOtp.Text = otp;
                pnlOtp.Visible = true;
            }
            catch (Exception ex) { Logger.LogError("TrackOrder.ShowOtpIfOwner", ex); }
        }
    }
}