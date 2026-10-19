using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class EmployeeManagement : System.Web.UI.Page
    {
        int? EditingUserId
        {
            get => ViewState["EditingUserId"] as int?;
            set => ViewState["EditingUserId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            if (!IsPostBack) BindEmployees();
        }

        void BindEmployees()
        {
            try
            {
                var dt = DatabaseHelper.GetAllEmployees();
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

        void ClearForm()
        {
            EditingUserId = null;
            txtFirst.Text = ""; txtLast.Text = ""; txtEmail.Text = ""; txtPhone.Text = "";
            ddlRole.SelectedIndex = 0;
            txtPassword.Text = "";
            pnlPasswordField.Visible = true;
            lblFormTitle.Text = "Add a new employee";
            btnSave.Text = "Add employee";
            btnCancelEdit.Visible = false;
        }

        void ShowError(string message)
        {
            lblMessage.Visible = true;
            lblMessage.CssClass = "alert alert-danger";
            lblMessage.Text = message;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();
            if (DatabaseHelper.EmployeeEmailInUse(email, EditingUserId))
            {
                ShowError("That email is already used by another employee.");
                return;
            }

            try
            {
                if (EditingUserId.HasValue)
                {
                    DatabaseHelper.UpdateEmployee(EditingUserId.Value, txtFirst.Text.Trim(), txtLast.Text.Trim(),
                        email, txtPhone.Text.Trim(), ddlRole.SelectedValue);
                    lblMessage.Text = $"{txtFirst.Text.Trim()} {txtLast.Text.Trim()} was updated.";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 8)
                    {
                        ShowError("Please set a temporary password of at least 8 characters for the new employee.");
                        return;
                    }
                    DatabaseHelper.AddEmployee(txtFirst.Text.Trim(), txtLast.Text.Trim(), email,
                        txtPhone.Text.Trim(), ddlRole.SelectedValue, txtPassword.Text);
                    lblMessage.Text = $"{txtFirst.Text.Trim()} {txtLast.Text.Trim()} was added as {ddlRole.SelectedItem.Text}.";
                }

                lblMessage.Visible = true;
                lblMessage.CssClass = "alert alert-success";
                ClearForm();
                BindEmployees();
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.EmployeeManagement.btnSave_Click", ex);
                ShowError("We couldn't save that employee just now. Please try again shortly.");
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e) => ClearForm();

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
            else if (e.CommandName == "Edit")
            {
                try
                {
                    var dt = DatabaseHelper.GetAllEmployees();
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        if ((int)row["UserID"] == userId)
                        {
                            EditingUserId = userId;
                            txtFirst.Text = row["FirstName"].ToString();
                            txtLast.Text = row["LastName"].ToString();
                            txtEmail.Text = row["Email"].ToString();
                            txtPhone.Text = row["Phone"].ToString();
                            ddlRole.SelectedValue = row["Role"].ToString();
                            pnlPasswordField.Visible = false; // editing never changes the password here
                            lblFormTitle.Text = "Editing " + row["FirstName"] + " " + row["LastName"];
                            btnSave.Text = "Save changes";
                            btnCancelEdit.Visible = true;
                            break;
                        }
                    }
                }
                catch (Exception ex) { Logger.LogError("Account.EmployeeManagement.Edit", ex); }
            }
        }
    }
}
