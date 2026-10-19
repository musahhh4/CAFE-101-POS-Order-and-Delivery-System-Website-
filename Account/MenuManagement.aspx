<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MenuManagement.aspx.cs" Inherits="Cafe101Website.Account.MenuManagement" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manage menu</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Menu management</h2>
            <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
        </div>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;max-width:1160px;margin:16px auto 0;" />
    </section>

    <section class="section section-alt">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">
            <asp:Label ID="lblFormTitle" runat="server" Text="Add a new item" />
        </h3>
        <div class="grid grid-4" style="max-width:1160px;margin:0 auto 8px;align-items:end;">
            <div class="field"><label>Name</label>
                <asp:TextBox ID="txtName" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="ItemForm" /></div>
            <div class="field"><label>Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" /></div>
            <div class="field"><label>Price (R)</label>
                <asp:TextBox ID="txtPrice" runat="server" title="e.g. 45.00" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrice" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="ItemForm" /></div>
            <div class="field"><label>Stock qty</label>
                <asp:TextBox ID="txtStock" runat="server" title="Whole number, e.g. 20" /></div>
        </div>
        <div class="grid grid-4" style="max-width:1160px;margin:0 auto 16px;align-items:end;">
            <div class="field" style="grid-column:span 2;"><label>Description</label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="2" /></div>
            <div class="field"><label>Low-stock threshold</label>
                <asp:TextBox ID="txtMinStock" runat="server" Text="5" /></div>
            <div class="field">
                <label><asp:CheckBox ID="chkAvailable" runat="server" Checked="true" /> Available for order</label>
            </div>
        </div>
        <div style="max-width:1160px;margin:0 auto;display:flex;gap:12px;">
            <asp:Button ID="btnSave" runat="server" Text="Add item" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="ItemForm" ToolTip="Save this item to the live menu" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel edit" CssClass="btn btn-outline" OnClick="btnCancelEdit_Click" Visible="false" CausesValidation="false" />
        </div>
    </section>

    <section class="section">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Current menu (<asp:Label ID="lblCount" runat="server" />)</h3>
        <table style="max-width:1160px;margin:0 auto;">
            <tr><th>Name</th><th>Category</th><th>Price</th><th>Stock</th><th>Status</th><th colspan="2"></th></tr>
            <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Name") %></td>
                        <td><%# Eval("Category") %></td>
                        <td>R<%# Eval("Price","{0:0.00}") %></td>
                        <td><%# Eval("StockQty") %> <%# (int)Eval("StockQty") <= (int)Eval("MinStockQty") ? "<span class='badge badge-lowstock'>Low</span>" : "" %></td>
                        <td><span class='badge <%# (bool)Eval("IsAvailable") ? "badge-ready" : "badge-cancelled" %>'>
                            <%# (bool)Eval("IsAvailable") ? "Available" : "Unavailable" %></span></td>
                        <td><asp:LinkButton runat="server" CommandName="Edit" CommandArgument='<%# Eval("ItemID") %>' Text="Edit" ToolTip="Edit this item" CausesValidation="false" /></td>
                        <td><asp:LinkButton runat="server" CommandName="Delete" CommandArgument='<%# Eval("ItemID") %>' Text="Delete" style="color:var(--danger);"
                                ToolTip="Delete this item permanently" CausesValidation="false"
                                OnClientClick="return confirm('Delete this menu item? This cannot be undone.');" /></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No menu items yet &mdash; add your first one above." Visible="false" />
    </section>
</asp:Content>
