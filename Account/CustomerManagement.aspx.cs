using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class CustomerManagement : System.Web.UI.Page
    {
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
        }
    }
}