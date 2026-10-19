<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="Cafe101Website.ResetPassword" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Reset password</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card">
            <asp:Panel ID="pnlForm" runat="server">
                <h2>Choose a new password</h2>
                <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />
                <div class="field">
                    <label>New password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" CssClass="field-error" Text="Required" Display="Dynamic" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" CssClass="field-error" Display="Dynamic"
                        ValidationExpression=".{8,}" Text="Use at least 8 characters" />
                </div>
                <asp:Button ID="btnReset" runat="server" Text="Update password" CssClass="btn btn-primary btn-full" OnClick="btnReset_Click" />
            </asp:Panel>
            <asp:Panel ID="pnlInvalid" runat="server" Visible="false" CssClass="empty-state">
                <p>This reset link is invalid or has expired.</p>
                <a class="btn btn-primary" href="ForgotPassword.aspx">Request a new link</a>
            </asp:Panel>
            <asp:Panel ID="pnlDone" runat="server" Visible="false">
                <div class="alert alert-success">Your password has been updated.</div>
                <a class="btn btn-primary btn-full" href="Login.aspx">Back to login</a>
            </asp:Panel>
        </div>
    </section>
</asp:Content>
