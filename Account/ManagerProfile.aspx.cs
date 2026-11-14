using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace Cafe101Website.Account
{
    public partial class ManagerProfile : Page
    {
        // ---- adjust if your Web.config connection string has a different name ----
        private const string ConnName = "Cafe101DB";

        private static string ConnStr
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings[ConnName]
                         ?? ConfigurationManager.ConnectionStrings[ConfigurationManager.ConnectionStrings.Count - 1];
                return cs.ConnectionString;
            }
        }

        private int _userId;

        protected void Page_Load(object sender, EventArgs e)
        {
            _userId = GetCurrentUserId();
            if (_userId == 0)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        /// <summary>
        /// Resolves the logged-in user's ID from Session["UserID"], falling back to the
        /// authenticated e-mail (User.Identity.Name). Returns 0 if not logged in.
        /// </summary>
        private int GetCurrentUserId()
        {
            int id;

            // 1) common session keys for the user id
            foreach (var key in new[] { "UserID", "UserId", "userId", "userID" })
            {
                if (Session[key] != null && int.TryParse(Session[key].ToString(), out id) && id > 0)
                    return id;
            }

            // 2) fall back to an e-mail from the session or forms authentication
            string email = null;
            foreach (var key in new[] { "Email", "UserEmail", "email" })
            {
                if (Session[key] != null) { email = Session[key].ToString(); break; }
            }
            if (string.IsNullOrWhiteSpace(email) && User != null && User.Identity.IsAuthenticated)
                email = User.Identity.Name;

            if (!string.IsNullOrWhiteSpace(email))
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SELECT UserID FROM Users WHERE Email = @Email", con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    con.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null) return Convert.ToInt32(result);
                }
            }
            return 0;
        }

        protected void lnkSignOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx", true);
        }

        private void LoadProfile()
        {
            try
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT FirstName, LastName, Email, Phone, Role FROM Users WHERE UserID = @Id AND IsActive = 1", con))
                {
                    cmd.Parameters.AddWithValue("@Id", _userId);
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            Response.Redirect("~/Login.aspx", true);
                            return;
                        }

                        string role = r["Role"].ToString();
                        if (!string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase)
                            && !string.Equals(role, "Owner", StringComparison.OrdinalIgnoreCase))
                        {
                            Response.Redirect("~/AccessDenied.aspx", true);
                            return;
                        }

                        string first = r["FirstName"].ToString();
                        string last = r["LastName"].ToString();

                        txtFirstName.Text = first;
                        txtLastName.Text = last;
                        txtEmail.Text = r["Email"].ToString();
                        txtPhone.Text = r["Phone"].ToString();

                        litFullName.Text = Server.HtmlEncode((first + " " + last).Trim());
                        litRole.Text = Server.HtmlEncode(role);
                        litInitials.Text = Server.HtmlEncode(GetInitials(first, last));
                    }
                }
            }
            catch (Exception)
            {
                ShowError("We couldn't load your profile. Please try again.");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Server-side validation (runs even if the browser skips client-side checks)
            if (!Regex.IsMatch(first, @"^[A-Za-z]+$"))
            {
                ShowError("First name can only contain letters.");
                return;
            }
            if (!Regex.IsMatch(last, @"^[A-Za-z]+$"))
            {
                ShowError("Last name can only contain letters.");
                return;
            }
            if (!Regex.IsMatch(phone, @"^(0[0-9]{9}|\+27[0-9]{9})$"))
            {
                ShowError("Phone number must start with 0 (10 digits, e.g. 0763586517) or +27 (e.g. +27763586517).");
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();

                    // E-mail must be unique across users
                    using (var chk = new SqlCommand(
                        "SELECT COUNT(1) FROM Users WHERE Email = @Email AND UserID <> @Id", con))
                    {
                        chk.Parameters.AddWithValue("@Email", email);
                        chk.Parameters.AddWithValue("@Id", _userId);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            ShowError("That e-mail address is already used by another account.");
                            return;
                        }
                    }

                    int rows;
                    using (var upd = new SqlCommand(
                        @"UPDATE Users
                             SET FirstName = @First, LastName = @Last, Email = @Email, Phone = @Phone
                           WHERE UserID = @Id AND Role IN ('Manager', 'Owner')", con))
                    {
                        upd.Parameters.AddWithValue("@First", first);
                        upd.Parameters.AddWithValue("@Last", last);
                        upd.Parameters.AddWithValue("@Email", email);
                        upd.Parameters.AddWithValue("@Phone", phone);
                        upd.Parameters.AddWithValue("@Id", _userId);
                        rows = upd.ExecuteNonQuery();
                    }

                    if (rows == 0)
                    {
                        ShowError("Your profile could not be updated. Please try again.");
                        return;
                    }
                }

                // Keep any cached session values in sync (only if the app uses them)
                if (Session["FirstName"] != null) Session["FirstName"] = first;
                if (Session["LastName"] != null) Session["LastName"] = last;
                if (Session["Email"] != null) Session["Email"] = email;
                if (Session["UserName"] != null) Session["UserName"] = (first + " " + last).Trim();
                if (Session["FullName"] != null) Session["FullName"] = (first + " " + last).Trim();

                // Re-read from the database so the page shows the latest stored data
                LoadProfile();
                ShowSuccess("Your profile has been updated successfully.");
            }
            catch (Exception)
            {
                ShowError("Something went wrong while saving your changes. Please try again.");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            HideMessages();
            LoadProfile(); // discard edits, show stored values
        }

        private static string GetInitials(string first, string last)
        {
            string a = string.IsNullOrWhiteSpace(first) ? "" : first.Trim().Substring(0, 1);
            string b = string.IsNullOrWhiteSpace(last) ? "" : last.Trim().Substring(0, 1);
            return (a + b).ToUpperInvariant();
        }

        private void ShowSuccess(string msg)
        {
            pnlError.Visible = false;
            litSuccess.Text = Server.HtmlEncode(msg);
            pnlSuccess.Visible = true;
        }

        private void ShowError(string msg)
        {
            pnlSuccess.Visible = false;
            litError.Text = Server.HtmlEncode(msg);
            pnlError.Visible = true;
        }

        private void HideMessages()
        {
            pnlSuccess.Visible = false;
            pnlError.Visible = false;
        }
    }
}