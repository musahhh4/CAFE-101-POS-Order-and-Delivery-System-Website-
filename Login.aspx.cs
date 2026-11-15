using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // After a successful registration we redirect back here with
            // ?registered=1 so the person gets a clear confirmation their
            // account was actually created, instead of landing back on a
            // blank login form with no feedback at all.
            if (!IsPostBack && Request.QueryString["registered"] == "1")
            {
                lblRegisteredSuccess.Visible = true;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                var auth = DatabaseHelper.Login(txtEmail.Text.Trim(), txtPassword.Text);
                if (auth == null)
                {
                    lblLoginError.Visible = true;
                    lblLoginError.Text = "Incorrect email or password. Please try again.";
                    return;
                }

                // Correct email + password, but the account has been deactivated
                // by the manager/admin: say so clearly instead of the generic error.
                if (auth.IsDeactivated)
                {
                    lblLoginError.Visible = true;
                    lblLoginError.Text = "Your account has been deactivated. Please contact the administrator or the manager.";
                    return;
                }

                // If this browser session already had a DIFFERENT account
                // signed in (most commonly: someone used a shared/campus
                // computer and didn't click Logout), that account's cart is
                // still sitting in Session["Cart"] and would otherwise
                // silently carry over into whoever logs in next here - so a
                // customer could end up seeing a stranger's cart, looking
                // like everyone shares "the first" person's cart. Clear it
                // whenever the remembered identity is about to change.
                object previousUserId = Session["UserId"];
                if (previousUserId != null && !previousUserId.Equals(auth.Id))
                    Session["Cart"] = null;

                Session["UserId"] = auth.Id;
                Session["FullName"] = auth.FullName;
                Session["Email"] = auth.Email;
                Session["Role"] = auth.Role;

                // If the user was sent here from a page that required login
                // (e.g. "Add to cart" on the menu), send a Customer back
                // there. Staff roles always go to their own dashboard, since
                // a returnUrl to a customer-only page wouldn't make sense.
                string returnUrl = Request.QueryString["returnUrl"];
                if (auth.Role == "Customer" && !string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl))
                {
                    Response.Redirect(returnUrl);
                    return;
                }

                switch (auth.Role)
                {
                    case "Manager":
                    case "Owner":
                        Response.Redirect("~/Account/ManagerDashboard.aspx"); break;
                    case "DeliveryStaff":
                        Response.Redirect("~/Account/DeliveryDashboard.aspx"); break;
                    case "Customer":
                        Response.Redirect("~/Account/CustomerDashboard.aspx"); break;
                    default: // Cashier, HeadChef \u2014 use the FES, not the website
                        Response.Redirect("~/StaffUseFES.aspx"); break;
                }
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Login.aspx.cs", ex);
                lblLoginError.Visible = true;
                lblLoginError.Text = "We couldn't log you in just now. Please try again shortly.";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Server-side validation (cannot be bypassed from the browser)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text.Trim(), @"^0[0-9]{9}$"))
            {
                lblRegError.Visible = true;
                lblRegError.Text = "Phone number must be 10 digits and start with 0.";
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtRegPassword.Text,
                @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$"))
            {
                lblRegError.Visible = true;
                lblRegError.Text = "Password must have at least 8 characters, a number, a capital letter, a small letter and a special character.";
                return;
            }

            try
            {
                if (DatabaseHelper.EmailInUse(txtRegEmail.Text.Trim()))
                {
                    lblRegError.Visible = true;
                    lblRegError.Text = "That email is already registered. Try logging in instead.";
                    return;
                }

                DatabaseHelper.RegisterCustomer(
                    txtFirst.Text.Trim(), txtLast.Text.Trim(), txtRegEmail.Text.Trim(),
                    txtPhone.Text.Trim(), txtAddress.Text.Trim(), txtRegPassword.Text);

                Response.Redirect("~/Login.aspx?registered=1");
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Login.aspx.cs", ex);
                lblRegError.Visible = true;
                lblRegError.Text = "We couldn't create your account just now. Please try again shortly.";
            }
        }

        // Prevents open-redirect: only allow returnUrl values that point
        // back into this site (a relative path), never an absolute URL to
        // an external domain.
        bool IsLocalUrl(string url) =>
            !string.IsNullOrEmpty(url) && url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\");

        // CheckBoxes can't use RequiredFieldValidator (an unchecked box is
        // still a valid, present value as far as that validator is
        // concerned) - a CustomValidator is the correct way to force
        // "must be ticked" behaviour, both client- and server-side.
        protected void cvTerms_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms.Checked;
        }
    }
}
