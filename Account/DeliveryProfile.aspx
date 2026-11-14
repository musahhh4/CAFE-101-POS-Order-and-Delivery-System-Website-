<%@ Page Title="My Account" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeliveryProfile.aspx.cs" Inherits="Cafe101Website.Account.DeliveryProfile" %>

<%-- NOTE: change "MainContent" below if your Site.Master uses a different ContentPlaceHolder ID --%>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<style>
    .profile-wrap { max-width: 1185px; margin: 50px auto; padding: 0 16px; }
    .profile-card { display: flex; background: #1a1512; border: 1px solid #2e2620; border-radius: 22px;
                    overflow: hidden; box-shadow: 0 20px 60px rgba(0,0,0,.55); color: #f3ece2; }
    .profile-side { width: 340px; background: #231c18; padding: 32px 0 20px; text-align: center; }
    .avatar-ring { width: 136px; height: 136px; margin: 0 auto 16px; border-radius: 50%;
                   border: 2px solid #d9b26a; padding: 5px; box-sizing: border-box; }
    .avatar { width: 100%; height: 100%; border-radius: 50%; display: flex; align-items: center; justify-content: center;
              background: linear-gradient(145deg, #e0bb77, #b88d45); color: #1c140d; font-size: 40px; font-weight: 700; }
    .side-name { font-size: 20px; font-weight: 700; margin: 0; }
    .side-role { color: #a89c8d; font-size: 15px; margin: 4px 0 28px; }
    .side-nav { text-align: left; }
    .side-nav a { display: flex; align-items: center; gap: 14px; padding: 16px 32px; color: #a89c8d;
                  text-decoration: none; font-size: 16px; border-left: 3px solid transparent; }
    .side-nav a.active { background: #30271d; color: #e0b86a; border-left-color: #d9b26a; }
    .side-nav a:hover:not(.active) { color: #e0b86a; }
    .profile-main { flex: 1; padding: 52px 60px 60px; }
    .profile-main h2 { margin: 0 0 40px; font-size: 28px; font-weight: 700; color: #fbf4ea; }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 24px 32px; }
    .field label { display: block; font-size: 14px; color: #a89c8d; margin-bottom: 8px; }
    .field .form-input { width: 100%; box-sizing: border-box; background: #120e0b; border: 1px solid #2e2620;
                         border-radius: 12px; padding: 15px 18px; font-size: 16px; color: #f3ece2; outline: none; }
    .field .form-input:focus { border-color: #d9b26a; }
    .field .err { color: #ff8a7a; font-size: 13px; margin-top: 6px; display: block; }
    .actions { margin-top: 36px; display: flex; align-items: center; gap: 36px; }
    .btn-save { background: linear-gradient(145deg, #e0bb77, #b88d45); color: #1c140d; border: 0; border-radius: 999px;
                padding: 17px 52px; font-size: 17px; font-weight: 700; cursor: pointer;
                box-shadow: 0 8px 24px rgba(217,178,106,.25); }
    .btn-cancel { color: #e0b86a; font-size: 16px; font-weight: 600; text-decoration: none; background: none; border: 0; cursor: pointer; }
    .msg { padding: 14px 18px; border-radius: 12px; margin-bottom: 28px; font-size: 15px; }
    .msg.success { background: rgba(76,175,110,.14); border: 1px solid #4caf6e; color: #8fe0a8; }
    .msg.error { background: rgba(255,106,90,.12); border: 1px solid #ff6a5a; color: #ff9d90; }
    @media (max-width: 800px) {
        .profile-card { flex-direction: column; }
        .profile-side { width: 100%; }
        .profile-main { padding: 32px 24px; }
        .form-grid { grid-template-columns: 1fr; }
    }
</style>

<div class="profile-wrap">
  <div class="profile-card">

    <div class="profile-side">
        <div class="avatar-ring"><div class="avatar"><asp:Literal ID="litInitials" runat="server" /></div></div>
        <p class="side-name"><asp:Literal ID="litFullName" runat="server" /></p>
        <p class="side-role"><asp:Literal ID="litRole" runat="server" /></p>
        <div class="side-nav">
            <a href="DeliveryProfile.aspx" class="active">&#9881;&nbsp; Account Settings</a>
            <a href="DeliveryDashboard.aspx">&#8592;&nbsp; Back to Dashboard</a>
            <asp:LinkButton ID="lnkSignOut" runat="server" CausesValidation="false" OnClick="lnkSignOut_Click">&#10162;&nbsp; Sign Out</asp:LinkButton>
        </div>
    </div>

    <div class="profile-main">
        <h2>Account Settings</h2>

        <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="msg success">
            <asp:Literal ID="litSuccess" runat="server" />
        </asp:Panel>
        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="msg error">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <div class="form-grid">
            <div class="field">
                <label for="<%= txtFirstName.ClientID %>">First name</label>
                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-input" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirstName" CssClass="err"
                    Display="Dynamic" ErrorMessage="First name is required." ValidationGroup="Profile" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtFirstName" CssClass="err"
                    Display="Dynamic" ErrorMessage="First name can only contain letters." ValidationGroup="Profile"
                    ValidationExpression="^[A-Za-z]+$" />
            </div>
            <div class="field">
                <label for="<%= txtLastName.ClientID %>">Last name</label>
                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-input" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLastName" CssClass="err"
                    Display="Dynamic" ErrorMessage="Last name is required." ValidationGroup="Profile" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtLastName" CssClass="err"
                    Display="Dynamic" ErrorMessage="Last name can only contain letters." ValidationGroup="Profile"
                    ValidationExpression="^[A-Za-z]+$" />
            </div>
            <div class="field">
                <label for="<%= txtEmail.ClientID %>">E-mail</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" TextMode="Email" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="err"
                    Display="Dynamic" ErrorMessage="E-mail is required." ValidationGroup="Profile" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="err"
                    Display="Dynamic" ErrorMessage="Enter a valid e-mail address." ValidationGroup="Profile"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
            </div>
            <div class="field">
                <label for="<%= txtPhone.ClientID %>">Phone number</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input" TextMode="Phone" MaxLength="12" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" CssClass="err"
                    Display="Dynamic" ErrorMessage="Phone number is required." ValidationGroup="Profile" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" CssClass="err"
                    Display="Dynamic" ErrorMessage="Phone number must start with 0 (10 digits, e.g. 0763586517) or +27 (e.g. +27763586517)." ValidationGroup="Profile"
                    ValidationExpression="^(0[0-9]{9}|\+27[0-9]{9})$" />
            </div>
        </div>

        <div class="actions">
            <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn-save"
                ValidationGroup="Profile" OnClick="btnSave_Click" />
            <asp:LinkButton ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-cancel"
                CausesValidation="false" OnClick="btnCancel_Click" />
        </div>
    </div>

  </div>
</div>

</asp:Content>
