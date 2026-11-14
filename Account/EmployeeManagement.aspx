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

    <section class="section">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Staff (<asp:Label ID="lblCount" runat="server" />)</h3>
            <div style="display:flex;gap:12px;max-width:1160px;margin:0 auto 16px;">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="input" style="flex:1;"
            placeholder="Search by name, email, phone or role" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary"
            OnClick="btnSearch_Click" CausesValidation="false" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline"
            OnClick="btnClear_Click" CausesValidation="false" />
    </div>
        <table style="max-width:1160px;margin:0 auto;">
            <tr><th>Name</th><th>Email</th><th>Phone</th><th>Role</th><th>Status</th><th></th></tr>
            <asp:Repeater ID="rptEmployees" runat="server" OnItemCommand="rptEmployees_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Phone") %></td>
                        <td><%# Eval("Role") %></td>
                        <td><span class='badge <%# (bool)Eval("IsActive") ? "badge-ready" : "badge-cancelled" %>'>
                            <%# (bool)Eval("IsActive") ? "Active" : "Inactive" %></span></td>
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
