using System;

namespace Cafe101Website
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            // Acknowledges receipt in the UI. Persisting messages to a
            // ContactMessages table would be a natural future addition.
            lblSent.Visible = true;
            txtName.Text = ""; txtEmail.Text = ""; txtMessage.Text = "";
        }
    }
}
