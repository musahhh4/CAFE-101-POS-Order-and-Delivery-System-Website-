using System;
using System.Net.Mail;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            lblSent.Visible = false;
            lblFail.Visible = false;

            // One message per visitor every 30 seconds - stops the form being used to flood the mailbox.
            object last = Session["LastContactAt"];
            if (last is DateTime && (DateTime.Now - (DateTime)last).TotalSeconds < 30)
            {
                Fail("Please wait a few seconds before sending another message.");
                return;
            }

            string name = Clean(txtName.Text, 80);
            string email = Clean(txtEmail.Text, 100);
            string message = (txtMessage.Text ?? "").Trim();
            if (message.Length > 750) message = message.Substring(0, 750);

            if (!IsPlainEmail(email) || name.Length == 0 || message.Length == 0)
            {
                Fail("Please check your name, email address and message and try again.");
                return;
            }

            // Lands in the manager's Mailbox (Customer messages). "Open" there starts a reply email to the sender.
            string body = "From: " + name + " <" + email + ">\n\n" + message;
            bool saved = DatabaseHelper.PostManagerMailChecked("Contact", "Message from " + name, body,
                "mailto:" + email + "?subject=" + Uri.EscapeDataString("Re: your message to Caf\u00e9101"));

            if (!saved)
            {
                Fail("Sorry - we couldn't send your message just now. Please try again in a moment, or call us on 031 123 4567.");
                return;
            }

            Session["LastContactAt"] = DateTime.Now;
            lblSent.Visible = true;
            txtName.Text = ""; txtEmail.Text = ""; txtMessage.Text = "";
        }

        void Fail(string text) { lblFail.Text = text; lblFail.Visible = true; }

        // Single line, no control characters (the name becomes part of the mailbox subject).
        static string Clean(string s, int max)
        {
            s = (s ?? "").Trim();
            var sb = new System.Text.StringBuilder();
            foreach (char c in s) sb.Append(char.IsControl(c) ? ' ' : c);
            s = sb.ToString().Trim();
            return s.Length > max ? s.Substring(0, max) : s;
        }

        // The address is placed in a mailto: link, so only accept a plain address.
        static bool IsPlainEmail(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOfAny(new[] { ' ', '<', '>', '"', '\'', '&', '?', '#' }) >= 0) return false;
            try { return new MailAddress(s).Address == s; }
            catch (FormatException) { return false; }
        }
    }
}
