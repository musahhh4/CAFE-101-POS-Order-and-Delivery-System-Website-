<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Cafe101Website.Account.Profile" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">My profile</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card">
            <h2>My profile</h2>
            <asp:Label ID="lblMsg" runat="server" Visible="false" style="display:block;" />

            <div class="field"><label>Email (cannot be changed)</label>
                <asp:TextBox ID="txtEmail" runat="server" Enabled="false" /></div>
            <div class="field"><label>First name</label>
                <asp:TextBox ID="txtFirst" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Text="Required" Display="Dynamic" /></div>
            <div class="field"><label>Last name</label>
                <asp:TextBox ID="txtLast" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Text="Required" Display="Dynamic" /></div>
            <div class="field"><label>Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" /></div>
            <div class="field"><label>Delivery address</label>
                <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" /></div>

            <asp:Button ID="btnSave" runat="server" Text="Save changes" CssClass="btn btn-primary btn-full" OnClick="btnSave_Click" />
            <p style="text-align:center;margin-top:16px;"><a href="../Account/CustomerDashboard.aspx">&larr; Back to my orders</a></p>
        </div>
    </section>
</asp:Content>
