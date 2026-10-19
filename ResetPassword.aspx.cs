using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        Guid token;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Guid.TryParse(Request.QueryString["token"], out token))
            {
                pnlForm.Visible = false;
                pnlInvalid.Visible = true;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                bool success = DatabaseHelper.ResetPasswordWithToken(token, txtPassword.Text);
                if (!success)
                {
                    pnlForm.Visible = false;
                    pnlInvalid.Visible = true;
                    return;
                }

                pnlForm.Visible = false;
                pnlDone.Visible = true;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("ResetPassword.aspx.cs", ex);
                lblError.Visible = true;
                lblError.Text = "We couldn't reset your password just now. Please try again.";
            }
        }
    }
}
