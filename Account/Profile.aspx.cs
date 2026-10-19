using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;
            if (!IsPostBack) LoadProfile();
        }

        void LoadProfile()
        {
            try
            {
                var dt = DatabaseHelper.GetCustomerProfile((int)Session["UserId"]);
                if (dt.Rows.Count == 0) return;
                var row = dt.Rows[0];
                txtEmail.Text = row["Email"].ToString();
                txtFirst.Text = row["FirstName"].ToString();
                txtLast.Text = row["LastName"].ToString();
                txtPhone.Text = row["Phone"]?.ToString();
                txtAddress.Text = row["Address"]?.ToString();
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.Profile.aspx.cs", ex);
                lblMsg.Visible = true; lblMsg.CssClass = "alert alert-danger";
                lblMsg.Text = "We couldn't load your profile right now.";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                DatabaseHelper.UpdateCustomerProfile((int)Session["UserId"],
                    txtFirst.Text.Trim(), txtLast.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim());

                Session["FullName"] = txtFirst.Text.Trim() + " " + txtLast.Text.Trim();

                lblMsg.Visible = true; lblMsg.CssClass = "alert alert-success";
                lblMsg.Text = "Your profile has been updated.";
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.Profile.aspx.cs", ex);
                lblMsg.Visible = true; lblMsg.CssClass = "alert alert-danger";
                lblMsg.Text = "We couldn't save your changes just now. Please try again.";
            }
        }
    }
}
