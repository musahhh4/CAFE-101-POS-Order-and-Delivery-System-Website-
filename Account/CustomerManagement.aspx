<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerManagement.aspx.cs" Inherits="Cafe101Website.Account.CustomerManagement" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manage customers</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Customers</h2>
            <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
        </div>
<asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false" EnableViewState="false" style="display:block;max-width:1160px;margin:16px auto 0;" />
    </section>

    <section class="section">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Customers (<asp:Label ID="lblCount" runat="server" />)</h3>
                <asp:Panel runat="server" DefaultButton="btnSearch" style="max-width:1160px;margin:0 auto 16px;display:flex;gap:12px;flex-wrap:wrap;align-items:center;">
            <div class="field" style="flex:1;min-width:240px;margin:0;">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name, email or phone" />
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClearSearch_Click" CausesValidation="false" />
        </asp:Panel>
        <table style="max-width:1160px;margin:0 auto;">
            <tr><th>Name</th><th>Email</th><th>Phone</th><th>Status</th><th></th></tr>
            <asp:Repeater ID="rptCustomers" runat="server" OnItemCommand="rptCustomers_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Phone") %></td>
                        <td><span class='badge <%# (bool)Eval("IsActive") ? "badge-ready" : "badge-cancelled" %>'>
                            <%# (bool)Eval("IsActive") ? "Active" : "Inactive" %></span></td>
                        <td><asp:LinkButton runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("CustomerID") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Reactivate" %>'
                                style='<%# (bool)Eval("IsActive") ? "color:var(--danger);" : "color:var(--success);" %>'
                                CausesValidation="false"
                                OnClientClick='<%# (bool)Eval("IsActive") ? "return confirm(\"Deactivate this customer?\");" : "" %>' /></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No customers yet." Visible="false" />
    
    </section>
</asp:Content>
