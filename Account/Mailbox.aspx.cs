using System;
using System.Web.UI.WebControls;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class Mailbox : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;

            if (!IsPostBack)
            {
                string f = Request.QueryString["f"];
                if (f != null && ddlFilter.Items.FindByValue(f) != null) ddlFilter.SelectedValue = f;
                BindMail();
            }
        }

        void BindMail()
        {
            try
            {
                var dt = DatabaseHelper.GetManagerMail(ddlFilter.SelectedValue);
                rptMail.DataSource = dt;
                rptMail.DataBind();
                pnlEmpty.Visible = dt.Rows.Count == 0;

                int unread = DatabaseHelper.GetUnreadManagerMailCount();
                lblUnread.Text = unread == 0 ? "You're all caught up" : unread + " unread";
                btnMarkAll.Visible = unread > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Mailbox.BindMail", ex);
                lblError.Visible = true;
                lblError.Text = "We couldn't load the mailbox right now. Please try again shortly.";
            }
        }

        protected void ddlFilter_Changed(object sender, EventArgs e) { BindMail(); }

        // After a change we redirect (rather than just rebind) so the unread
        // badge in the navbar - already drawn by the master page - refreshes too.
        void Reload()
        {
            Response.Redirect("~/Account/Mailbox.aspx?f=" + Server.UrlEncode(ddlFilter.SelectedValue));
        }

        protected void rptMail_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName == "Read" && int.TryParse(Convert.ToString(e.CommandArgument), out id))
            {
                DatabaseHelper.MarkManagerMailRead(id);
                Reload();
            }
        }

        protected void btnMarkAll_Click(object sender, EventArgs e)
        {
            DatabaseHelper.MarkAllManagerMailRead();
            Reload();
        }
    }
}
