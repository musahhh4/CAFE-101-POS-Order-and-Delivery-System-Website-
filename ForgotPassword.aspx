<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="Cafe101Website.ForgotPassword" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Forgot password</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card">
            <h2>Reset your password</h2>
            <p class="lede" style="margin-bottom:20px;">Enter the email on your account and we'll email you a reset link.</p>

            <asp:Panel ID="pnlRequest" runat="server">
                <div class="field">
                    <label>Email address</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Text="Required" Display="Dynamic" />
                </div>
                <asp:Button ID="btnSend" runat="server" Text="Send reset link" CssClass="btn btn-primary btn-full" OnClick="btnSend_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlResult" runat="server" Visible="false">
                <div class="alert alert-success">If that email exists on our system, we've sent a reset link to it.</div>
                <p style="font-size:13px;color:var(--sub);">
                    Check your inbox (and spam folder) for an email from Cafe101. The link expires in 30 minutes.
                </p>
                <asp:Panel ID="pnlDebug" runat="server" Visible="false" CssClass="alert alert-danger" style="text-align:left;margin-top:16px;">
                    <strong>Temporary developer diagnostic</strong> (remove Debug:ShowEmailErrors from Web.config once email is working):<br />
                    <asp:Label ID="lblDebugError" runat="server" style="font-family:monospace;font-size:12px;word-break:break-word;" />
                </asp:Panel>
            </asp:Panel>

            <p style="text-align:center;margin-top:16px;font-size:13.5px;"><a href="Login.aspx">&larr; Back to login</a></p>
        </div>
    </section>
</asp:Content>
