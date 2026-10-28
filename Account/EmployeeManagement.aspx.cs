using System.Data;
using System;
using System.Linq;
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

        void ClearForm()
        {
            EditingUserId = null;
            txtFirst.Text = ""; txtLast.Text = ""; txtEmail.Text = ""; txtPhone.Text = "";
            ddlRole.SelectedIndex = 0;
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

        static int RandomInt(int max)
        {
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                var buf = new byte[4];
                uint limit = uint.MaxValue - (uint.MaxValue % (uint)max);
                uint v;
                do { rng.GetBytes(buf); v = BitConverter.ToUInt32(buf, 0); } while (v >= limit);
                return (int)(v % (uint)max);
            }
        }

        static string GeneratePassword(int length = 10)
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string symbols = "!@#$%&*";
            string all = upper + lower + digits + symbols;

            var chars = new System.Collections.Generic.List<char> {
        upper[RandomInt(upper.Length)],
        lower[RandomInt(lower.Length)],
        digits[RandomInt(digits.Length)],
        symbols[RandomInt(symbols.Length)]
    };
            while (chars.Count < length) chars.Add(all[RandomInt(all.Length)]);

            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = RandomInt(i + 1);
                var t = chars[i]; chars[i] = chars[j]; chars[j] = t;
            }
            return new string(chars.ToArray());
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
                    lblMessage.CssClass = "alert alert-success";
                }
                else
                {
                    string tempPassword = GeneratePassword(10);
                    string fullName = txtFirst.Text.Trim() + " " + txtLast.Text.Trim();

                    DatabaseHelper.AddEmployee(txtFirst.Text.Trim(), txtLast.Text.Trim(), email,
                        txtPhone.Text.Trim(), ddlRole.SelectedValue, tempPassword);

                    try
                    {
                        EmailService.SendStaffWelcomeEmail(email, txtFirst.Text.Trim(), tempPassword);

                        lblMessage.Text = fullName + " was added as " + ddlRole.SelectedItem.Text +
                            ". The temporary password has been sent to " + email + ".";
                        lblMessage.CssClass = "alert alert-success";
                    }
                    catch (Exception mailEx)
                    {
                        Logger.LogError("Account.EmployeeManagement.SendPasswordEmail", mailEx);

                        lblMessage.Text = fullName + " was added as " + ddlRole.SelectedItem.Text +
                            ", but the temporary password could NOT be sent to " + email +
                            ". Please check the email address or try again.";
                        lblMessage.CssClass = "alert alert-danger";
                    }
                }
                lblMessage.Visible = true;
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
