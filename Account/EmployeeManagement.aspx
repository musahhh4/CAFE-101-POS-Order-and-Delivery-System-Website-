<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EmployeeManagement.aspx.cs" Inherits="Cafe101Website.Account.EmployeeManagement" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manage employees</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Employees</h2>
            <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
        </div>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;max-width:1160px;margin:16px auto 0;" />
    </section>

    <section class="section section-alt">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">
            <asp:Label ID="lblFormTitle" runat="server" Text="Add a new employee" />
        </h3>
        <div class="grid grid-4" style="max-width:1160px;margin:0 auto 8px;align-items:end;">
            <div class="field"><label>First name</label>
                <asp:TextBox ID="txtFirst" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="EmpForm" /></div>
            <div class="field"><label>Last name</label>
                <asp:TextBox ID="txtLast" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="EmpForm" /></div>
            <div class="field"><label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="EmpForm" /></div>
            <div class="field"><label>Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" title="10-digit phone number" /></div>
        </div>
        <div class="grid grid-4" style="max-width:1160px;margin:0 auto 16px;align-items:end;">
            <div class="field"><label>Role</label>
                <asp:DropDownList ID="ddlRole" runat="server">
                    <asp:ListItem Text="Cashier" Value="Cashier" />
                    <asp:ListItem Text="Kitchen Staff (HeadChef)" Value="HeadChef" />
                    <asp:ListItem Text="Delivery Staff" Value="DeliveryStaff" />
                    <asp:ListItem Text="Manager" Value="Manager" />
                    <asp:ListItem Text="Owner" Value="Owner" />
                </asp:DropDownList></div>
            <div class="field" id="pnlPasswordField" runat="server"><label>Temporary password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" title="At least 8 characters" /></div>
        </div>
        <div style="max-width:1160px;margin:0 auto;display:flex;gap:12px;">
            <asp:Button ID="btnSave" runat="server" Text="Add employee" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="EmpForm" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel edit" CssClass="btn btn-outline" OnClick="btnCancelEdit_Click" Visible="false" CausesValidation="false" />
        </div>
    </section>

    <section class="section">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Staff (<asp:Label ID="lblCount" runat="server" />)</h3>
        <table style="max-width:1160px;margin:0 auto;">
            <tr><th>Name</th><th>Email</th><th>Phone</th><th>Role</th><th>Status</th><th colspan="2"></th></tr>
            <asp:Repeater ID="rptEmployees" runat="server" OnItemCommand="rptEmployees_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Phone") %></td>
                        <td><%# Eval("Role") %></td>
                        <td><span class='badge <%# (bool)Eval("IsActive") ? "badge-ready" : "badge-cancelled" %>'>
                            <%# (bool)Eval("IsActive") ? "Active" : "Inactive" %></span></td>
                        <td><asp:LinkButton runat="server" CommandName="Edit" CommandArgument='<%# Eval("UserID") %>' Text="Edit" CausesValidation="false" /></td>
                        <td><asp:LinkButton runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("UserID") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Reactivate" %>'
                                style='<%# (bool)Eval("IsActive") ? "color:var(--danger);" : "color:var(--success);" %>'
                                CausesValidation="false"
                                OnClientClick='<%# (bool)Eval("IsActive") ? "return confirm(\"Deactivate this employee? They will no longer be able to log in.\");" : "" %>' /></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No employees yet." Visible="false" />
    </section>
</asp:Content>
