using System.Data;
using System;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class EmployeeManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            if (!IsPostBack) BindEmployees();
        }
        void BindEmployees(string search = "")
        {
            try
            {
                var dt = DatabaseHelper.GetAllEmployees();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string[] searchCols = { "FirstName", "LastName", "Email", "Phone", "Role" };
                    var filtered = dt.Clone();

                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (string col in searchCols)
                        {
                            if (dt.Columns.Contains(col) && row[col] != DBNull.Value &&
                                row[col].ToString().IndexOf(search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                filtered.ImportRow(row);
                                break;
                            }
                        }
                    }
                    dt = filtered;
                }

                rptEmployees.DataSource = dt;
                rptEmployees.DataBind();
                lblCount.Text = dt.Rows.Count.ToString();
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.EmployeeManagement.BindEmployees", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "The employee list is temporarily unavailable.";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindEmployees(txtSearch.Text.Trim());
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindEmployees();
        }

        void ShowError(string message)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "alert alert-danger";
            lblMessage.Text = message;
        }

        protected void rptEmployees_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int userId = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "ToggleActive")
            {
                try
                {
                    var dt = DatabaseHelper.GetAllEmployees();
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        if ((int)row["UserID"] == userId)
                        {
                            bool currentlyActive = (bool)row["IsActive"];
                            DatabaseHelper.SetEmployeeActive(userId, !currentlyActive);
                            lblMessage.Visible = true;
                            lblMessage.CssClass = "alert alert-success";
                            lblMessage.Text = currentlyActive ? "Employee deactivated." : "Employee reactivated.";
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError("Account.EmployeeManagement.ToggleActive", ex);
                    ShowError("We couldn't update that employee's status right now.");
                }
                BindEmployees();
            }
        }
    }
}