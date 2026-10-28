using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class CustomerManagement : System.Web.UI.Page
    {
        int? EditingCustomerId
        {
            get => ViewState["EditingCustomerId"] as int?;
            set => ViewState["EditingCustomerId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            if (!IsPostBack) BindCustomers();
        }

        void BindCustomers()
        {
            string search = txtSearch.Text.Trim();
            try
            {
                var dt = DatabaseHelper.GetAllCustomers(search);
                rptCustomers.DataSource = dt;
                rptCustomers.DataBind();
                lblCount.Text = dt.Rows.Count.ToString();
                lblEmpty.Text = search.Length == 0 ? "No customers yet." : "No customers match your search.";
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.CustomerManagement.BindCustomers", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "The customer list is temporarily unavailable.";
            }
        }

        void ClearForm()
        {
            EditingCustomerId = null;
            txtFirst.Text = ""; txtLast.Text = ""; txtEmail.Text = ""; txtPhone.Text = "";
            lblFormTitle.Text = "Add a new customer";
            btnSave.Text = "Add customer";
            btnCancelEdit.Visible = false;
        }

        void ShowError(string message)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "alert alert-danger";
            lblMessage.Text = message;
        }

        protected void btnSearch_Click(object sender, EventArgs e) => BindCustomers();

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindCustomers();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string first = txtFirst.Text.Trim();
            string last = txtLast.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            DateTime dob = default(DateTime);
            if (!EditingCustomerId.HasValue)
            {
                string dobText = (txtDOB.Text ?? "").Trim().Replace("/", "-");

                if (!DateTime.TryParseExact(dobText, "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out dob)
                    || dob > DateTime.Today || dob.Year < 1900)
                {
                    ShowError("Please enter a valid date of birth.");
                    return;
                }
            }

            if (DatabaseHelper.EmployeeEmailInUse(email, EditingCustomerId))
            {
                ShowError("That email is already registered.");
                return;
            }

            string safeName = Server.HtmlEncode(first) + " " + Server.HtmlEncode(last);
            string safeEmail = Server.HtmlEncode(email);

            // Editing an existing customer: no password involved.
            if (EditingCustomerId.HasValue)
            {
                try
                {
                    DatabaseHelper.UpdateCustomer(EditingCustomerId.Value, first, last, email, phone);
                    lblMessage.Text = safeName + " was updated.";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    ClearForm();
                    BindCustomers();
                }
                catch (Exception ex)
                {
                    Logger.LogError("Account.CustomerManagement.btnSave_Click", ex);
                    ShowError("We couldn't save that customer just now. Please try again shortly.");
                }
                return;
            }

            // New customer: save first, then email the temporary password.
            string tempPassword = DatabaseHelper.GenerateTemporaryPassword();
            try
            {
                DatabaseHelper.AddCustomer(first, last, email, phone, tempPassword, dob);
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.CustomerManagement.btnSave_Click", ex);
                ShowError("We couldn't save that customer just now. Please try again shortly.");
                return;
            }

            bool emailSent = false;
            try
            {
                EmailService.SendCustomerWelcomeEmail(email, first, tempPassword);
                emailSent = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.CustomerManagement.SendWelcomeEmail", ex);
            }

            if (emailSent)
            {
                lblMessage.CssClass = "alert alert-success";
                lblMessage.Text = safeName + " was added as a customer. A temporary password has been emailed to <strong>" + safeEmail + "</strong>.";
            }
            else
            {
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Text = safeName + " was added, but we couldn't email the temporary password to <strong>" + safeEmail +
                    "</strong>. Please check the address, or ask the customer to use <em>Forgot password</em> on the login page.";
            }
            lblMessage.Visible = true;

            txtSearch.Text = ""; // so the new customer is visible in the list
            ClearForm();
            BindCustomers();
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e) => ClearForm();

        protected void rptCustomers_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int customerId = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "ToggleActive")
            {
                try
                {
                    var dt = DatabaseHelper.GetAllCustomers();
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        if ((int)row["CustomerID"] == customerId)
                        {
                            bool currentlyActive = (bool)row["IsActive"];
                            DatabaseHelper.SetCustomerActive(customerId, !currentlyActive);
                            lblMessage.Visible = true;
                            lblMessage.CssClass = "alert alert-success";
                            lblMessage.Text = currentlyActive ? "Customer deactivated." : "Customer reactivated.";
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError("Account.CustomerManagement.ToggleActive", ex);
                    ShowError("We couldn't update that customer's status right now.");
                }
                BindCustomers();
            }
            else if (e.CommandName == "Edit")
            {
                try
                {
                    var dt = DatabaseHelper.GetAllCustomers();
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        if ((int)row["CustomerID"] == customerId)
                        {
                            EditingCustomerId = customerId;
                            txtFirst.Text = row["FirstName"].ToString();
                            txtLast.Text = row["LastName"].ToString();
                            txtEmail.Text = row["Email"].ToString();
                            txtPhone.Text = row["Phone"].ToString();
                            LoadDOB(customerId);
                            lblFormTitle.Text = "Editing " + row["FirstName"] + " " + row["LastName"];
                            btnSave.Text = "Save changes";
                            btnCancelEdit.Visible = true;
                            break;
                        }
                    }
                }
                catch (Exception ex) { Logger.LogError("Account.CustomerManagement.Edit", ex); }
            }
        }
        private void LoadDOB(int userId)
        {
            string cs = ConfigurationManager.ConnectionStrings["Cafe101DB"].ConnectionString;
            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand("SELECT DOB FROM Users WHERE UserID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                object result = cmd.ExecuteScalar();

                hfUserId.Value = userId.ToString();
                txtDOB.Text = (result != null && result != DBNull.Value)
                    ? ((DateTime)result).ToString("yyyy-MM-dd")
                    : "";
            }
        }

        protected void btnSaveDOB_Click(object sender, EventArgs e)
        {
            // Only staff may change a DOB
            if (!(User.IsInRole("Manager") || User.IsInRole("Employee")))
            {
                lblDOBMessage.Text = "You are not allowed to do this.";
                return;
            }

            if (string.IsNullOrEmpty(hfUserId.Value))
            {
                lblDOBMessage.Text = "Click Edit on a customer first.";
                return;
            }

            // Valid date, not in the future
            if (!DateTime.TryParseExact(txtDOB.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob)
                || dob > DateTime.Today)
            {
                lblDOBMessage.Text = "Please enter a valid date of birth.";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["Cafe101DB"].ConnectionString;
            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand("UPDATE Users SET DOB = @dob WHERE UserID = @id", con))
            {
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@id", int.Parse(hfUserId.Value));
                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblDOBMessage.Text = "Date of birth saved.";
        }
    }
}