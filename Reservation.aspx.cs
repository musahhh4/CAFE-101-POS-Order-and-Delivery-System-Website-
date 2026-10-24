using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Reservation : System.Web.UI.Page
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        const int MaxUpcomingPerCustomer = 3;

        int CustomerId => Convert.ToInt32(Session["UserId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            // Reserving is a Customer-only action (guests are sent to log in first).
            if (!AccessControl.Require(this, "Customer")) return;

            if (!IsPostBack)
            {
                // Seatings 07:00 - 16:30 (cafe closes at 17:00)
                for (int h = 7; h <= 16; h++)
                {
                    ddlTime.Items.Add(h.ToString("00") + ":00");
                    ddlTime.Items.Add(h.ToString("00") + ":30");
                }
                for (int n = 1; n <= 12; n++)
                    ddlParty.Items.Add(new ListItem(n == 1 ? "1 guest" : n + " guests", n.ToString()));

                DateTime today = DatabaseHelper.SouthAfricaNow().Date;
                txtDate.Attributes["min"] = today.ToString("yyyy-MM-dd", Inv);
                txtDate.Attributes["max"] = today.AddDays(60).ToString("yyyy-MM-dd", Inv);
                BindReservations();
            }
        }

        void BindReservations()
        {
            try
            {
                var dt = DatabaseHelper.GetCustomerReservations(CustomerId, DatabaseHelper.SouthAfricaNow().Date);
                rptReservations.DataSource = dt;
                rptReservations.DataBind();
                pnlNoReservations.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Reservation.BindReservations", ex);
                ShowError("We couldn't load your reservations right now. Please try again shortly.");
            }
        }

        void ShowError(string message)
        {
            lblError.Visible = true;
            lblError.Text = message;
        }

        protected void btnReserve_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            lblError.Visible = false;

            DateTime now = DatabaseHelper.SouthAfricaNow();
            DateTime date;
            if (!DateTime.TryParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", Inv, DateTimeStyles.None, out date))
            {
                ShowError("Please choose a valid date.");
                return;
            }
            if (date.Date < now.Date) { ShowError("That date has already passed."); return; }
            if (date.Date > now.Date.AddDays(60)) { ShowError("Reservations can be made up to 60 days ahead."); return; }
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                ShowError("We're closed on weekends. Please choose a weekday (Monday to Friday).");
                return;
            }

            TimeSpan time = TimeSpan.Parse(ddlTime.SelectedValue, Inv);
            if (date.Date == now.Date && time <= now.TimeOfDay.Add(TimeSpan.FromMinutes(30)))
            {
                ShowError("Please pick a time at least 30 minutes from now, or choose another day.");
                return;
            }

            int party = int.Parse(ddlParty.SelectedValue);
            string requests = string.IsNullOrWhiteSpace(txtRequests.Text) ? null : txtRequests.Text.Trim();

            try
            {
                if (DatabaseHelper.CountUpcomingReservations(CustomerId, now.Date) >= MaxUpcomingPerCustomer)
                {
                    ShowError("You already have " + MaxUpcomingPerCustomer + " upcoming reservations. Please cancel one before booking another.");
                    return;
                }

                int id = DatabaseHelper.CreateReservation(CustomerId, date, time, party, requests);
                ViewState["NewReservationId"] = id;

                string name = Session["FullName"]?.ToString() ?? "A customer";
                string email = Session["Email"]?.ToString() ?? "";
                string when = date.ToString("dddd d MMMM yyyy", Inv) + " at " + ddlTime.SelectedValue;

                // Manager mailbox
                DatabaseHelper.PostManagerMail("Reservation",
                    "New reservation: " + name + " - " + date.ToString("ddd d MMM", Inv) + ", " + ddlTime.SelectedValue + ", party of " + party,
                    "Customer: " + name + "\n" +
                    (email.Length > 0 ? "Email: " + email + "\n" : "") +
                    "When: " + when + "\n" +
                    "Guests: " + party + "\n" +
                    "Special requests: " + (requests ?? "(none)") + "\n" +
                    "Reservation #" + id);

                lblDone.Text = "Table for " + party + " on " + when + ". Reservation #" + id + ".";
                pnlForm.Visible = false;
                pnlDone.Visible = true;
                BindReservations();
            }
            catch (Exception ex)
            {
                Logger.LogError("Reservation.btnReserve_Click", ex);
                ShowError("We couldn't make your reservation just now. Please try again in a moment.");
            }
        }

        protected void btnPreorderNow_Click(object sender, EventArgs e)
        {
            if (ViewState["NewReservationId"] is int id) StartPreorder(id);
        }

        protected void btnBookAnother_Click(object sender, EventArgs e)
        {
            pnlDone.Visible = false;
            pnlForm.Visible = true;
            txtDate.Text = "";
            txtRequests.Text = "";
        }

        protected void rptReservations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "Preorder")
            {
                StartPreorder(id);
            }
            else if (e.CommandName == "Cancel")
            {
                try
                {
                    if (DatabaseHelper.CancelReservation(id, CustomerId))
                    {
                        string name = Session["FullName"]?.ToString() ?? "A customer";
                        DatabaseHelper.PostManagerMail("Reservation",
                            "Reservation cancelled: " + name + " (#" + id + ")",
                            name + " cancelled reservation #" + id + ". The table is free again.");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError("Reservation.Cancel", ex);
                    ShowError("We couldn't cancel that reservation just now. Please try again.");
                }
                BindReservations();
            }
        }

        // Remember which reservation the next order is for, then go pick food.
        void StartPreorder(int reservationId)
        {
            var dt = DatabaseHelper.GetReservationForCustomer(reservationId, CustomerId, DatabaseHelper.SouthAfricaNow().Date);
            if (dt.Rows.Count == 0)
            {
                ShowError("That reservation can't take a pre-order (it may be cancelled, past, or already have an order).");
                BindReservations();
                return;
            }
            Session["ReservationId"] = reservationId;
            Response.Redirect("~/Menu.aspx");
        }
    }
}