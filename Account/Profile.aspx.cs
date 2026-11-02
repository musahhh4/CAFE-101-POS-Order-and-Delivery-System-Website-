using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace Cafe101Website.Account
{
    public partial class Profile : Page
    {
        // Put the exact name from Web.config here if you know it, e.g. "Cafe101ConnectionString".
        // If it's left empty or wrong, the first real connection string in Web.config is used.
        private const string PreferredName = "";

        private static string ConnStr
        {
            get
            {
                if (!string.IsNullOrEmpty(PreferredName))
                {
                    var preferred = ConfigurationManager.ConnectionStrings[PreferredName];
                    if (preferred != null) return preferred.ConnectionString;
                }

                foreach (ConnectionStringSettings cs in ConfigurationManager.ConnectionStrings)
                {
                    if (cs.Name == "LocalSqlServer" || cs.Name == "LocalMySqlServer") continue;
                    if (string.IsNullOrWhiteSpace(cs.ConnectionString)) continue;
                    return cs.ConnectionString;
                }

                throw new InvalidOperationException(
                    "No connection string found in Web.config. Add one inside <connectionStrings>.");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
                LoadProfile();
        }

        // ------------------------------------------------------------------
        // Load the logged-in user's details from the Users table
        // ------------------------------------------------------------------
        private void LoadProfile()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            const string sql = @"SELECT FirstName, LastName, Email, Phone, Role,
                                        Gender, DateOfBirth, Address, CreatedAt
                                 FROM Users WHERE UserID = @id";

            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        Response.Redirect("~/Login.aspx");
                        return;
                    }

                    string first = r["FirstName"].ToString();
                    string last = r["LastName"].ToString();
                    string role = r["Role"].ToString();

                    txtFirstName.Text = first;
                    txtLastName.Text = last;
                    txtEmail.Text = r["Email"].ToString();
                    txtPhone.Text = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString();
                    txtRole.Text = role;
                    txtAddress.Text = r["Address"] == DBNull.Value ? "" : r["Address"].ToString();

                    string gender = r["Gender"] == DBNull.Value ? "" : r["Gender"].ToString();
                    ddlGender.ClearSelection();
                    var item = ddlGender.Items.FindByValue(gender);
                    if (item != null) item.Selected = true;

                    // DateOfBirth may be DATE/DATETIME or text containing junk like "null"
                    txtDob.Text = "";
                    if (r["DateOfBirth"] != DBNull.Value &&
                        DateTime.TryParse(r["DateOfBirth"].ToString(), out DateTime dob))
                    {
                        txtDob.Text = dob.ToString("yyyy-MM-dd");
                    }

                    txtMember.Text = "";
                    if (r["CreatedAt"] != DBNull.Value &&
                        DateTime.TryParse(r["CreatedAt"].ToString(), out DateTime created))
                    {
                        txtMember.Text = created.ToString("dd MMM yyyy");
                    }

                    SetSidebar(first, last, role);
                }
            }
        }

        private void SetSidebar(string first, string last, string role)
        {
            lblSideName.Text = Server.HtmlEncode((first + " " + last).Trim());
            lblSideRole.Text = Server.HtmlEncode(role);

            string initials = "";
            if (!string.IsNullOrWhiteSpace(first)) initials += char.ToUpper(first.Trim()[0]);
            if (!string.IsNullOrWhiteSpace(last)) initials += char.ToUpper(last.Trim()[0]);
            lblAvatar.Text = Server.HtmlEncode(initials);
        }

        // ------------------------------------------------------------------
        // Save Account Settings + Personal Information
        // ------------------------------------------------------------------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Page.Validate("Profile");
            if (!Page.IsValid || Session["UserId"] == null) return;

            int userId = Convert.ToInt32(Session["UserId"]);
            string email = txtEmail.Text.Trim();

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();

                // Email must stay unique across other users
                using (var chk = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Email=@e AND UserID<>@id", con))
                {
                    chk.Parameters.AddWithValue("@e", email);
                    chk.Parameters.AddWithValue("@id", userId);
                    if ((int)chk.ExecuteScalar() > 0)
                    {
                        ShowMessage("That e-mail is already used by another account.", false);
                        SetSidebar(txtFirstName.Text, txtLastName.Text, txtRole.Text);
                        return;
                    }
                }

                const string sql = @"UPDATE Users SET
                        FirstName=@fn, LastName=@ln, Email=@em, Phone=@ph,
                        Gender=@ge, DateOfBirth=@dob, Address=@ad
                    WHERE UserID=@id";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@em", email);
                    cmd.Parameters.AddWithValue("@ph", NullIfEmpty(txtPhone.Text));
                    cmd.Parameters.AddWithValue("@ge", NullIfEmpty(ddlGender.SelectedValue));
                    cmd.Parameters.AddWithValue("@ad", NullIfEmpty(txtAddress.Text));

                    object dobValue = DBNull.Value;
                    if (DateTime.TryParse(txtDob.Text, out DateTime dob)) dobValue = dob;
                    cmd.Parameters.AddWithValue("@dob", dobValue);

                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }

            SetSidebar(txtFirstName.Text, txtLastName.Text, txtRole.Text);
            ShowMessage("Your details were updated successfully.", true);
        }

        // ------------------------------------------------------------------
        // Change password (Privacy tab)
        // Assumes passwords are stored as SHA-256 hex (64 chars). If your
        // login hashes differently, change Hash() to match it.
        // ------------------------------------------------------------------
        protected void btnPwd_Click(object sender, EventArgs e)
        {
            hfTab.Value = "privacy";

            Page.Validate("Pwd");
            if (!Page.IsValid || Session["UserId"] == null) return;

            int userId = Convert.ToInt32(Session["UserId"]);

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();

                string stored;
                using (var cmd = new SqlCommand("SELECT PasswordHash FROM Users WHERE UserID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    stored = Convert.ToString(cmd.ExecuteScalar()) ?? "";
                }

                if (!string.Equals(stored.Trim(), Hash(txtCurrentPwd.Text), StringComparison.OrdinalIgnoreCase))
                {
                    ShowMessage("Your current password is incorrect.", false);
                    SetSidebarFromBoxes();
                    return;
                }
                if (!IsStrongPassword(txtNewPwd.Text))
                {
                    ShowMessage("Your new password must be at least 8 characters and include a number, a capital letter, a small letter and a special character.", false);
                    SetSidebarFromBoxes();
                    return;
                }

                if (txtNewPwd.Text != txtConfirmPwd.Text)
                {
                    ShowMessage("The new passwords do not match.", false);
                    SetSidebarFromBoxes();
                    return;
                }

                using (var cmd = new SqlCommand("UPDATE Users SET PasswordHash=@h WHERE UserID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@h", Hash(txtNewPwd.Text));
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }

            SetSidebarFromBoxes();
            ShowMessage("Your password was updated successfully.", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Discard unsaved edits by reloading the page from the database
            Response.Redirect(Request.RawUrl);
        }

        protected void lnkSignOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------
        private void SetSidebarFromBoxes()
        {
            SetSidebar(txtFirstName.Text, txtLastName.Text, txtRole.Text);
        }

        private static string Hash(string s)
        {
            using (var sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes(s ?? ""));
                return BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
            }
        }

        private static object NullIfEmpty(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private void ShowMessage(string text, bool ok)
        {
            litMessage.Text = "<div class='acct-toast " + (ok ? "ok" : "bad") + "'>"
                              + Server.HtmlEncode(text) + "</div>";
        }
        private static bool IsStrongPassword(string p)
        {
            if (string.IsNullOrEmpty(p) || p.Length < 8 || p.Length > 100) return false;
            return System.Text.RegularExpressions.Regex.IsMatch(p, "[0-9]")
                && System.Text.RegularExpressions.Regex.IsMatch(p, "[A-Z]")
                && System.Text.RegularExpressions.Regex.IsMatch(p, "[a-z]")
                && System.Text.RegularExpressions.Regex.IsMatch(p, "[^A-Za-z0-9]");
        }
    }
}