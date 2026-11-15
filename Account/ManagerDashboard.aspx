<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManagerDashboard.aspx.cs" Inherits="Cafe101Website.Account.ManagerDashboard" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manager dashboard</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Today's business status</h2>
            <div style="display:flex;gap:10px;flex-wrap:wrap;">
                <a class="btn btn-outline" href="Reports.aspx" title="Sales trends, peak hours, and feedback">Reports</a>
                <a class="btn btn-outline" href="CustomerManagement.aspx" title="Deactivate or reactivate customers">Customers</a>
                <a class="btn btn-outline" href="EmployeeManagement.aspx" title="Deactivate or reactivate staff">Employees</a>
                <a class="btn btn-outline" href="DeliveryCodes.aspx" title="Delivery orders locked after wrong codes">Locked deliveries<asp:Label ID="lblLockedBadge" runat="server" Visible="false" style="margin-left:8px;padding:1px 8px;border-radius:10px;background:#c0392b;color:#fff;font-size:12px;font-weight:700;" /></a>
                <a class="btn btn-primary" href="MenuManagement.aspx" title="Add, edit, or remove menu items">Manage menu items</a>
            </div>
        </div>
    </section>

    <asp:Panel ID="pnlLocked" runat="server" Visible="false" CssClass="section" style="padding-top:20px;padding-bottom:0;">
        <div class="alert alert-danger" style="max-width:1160px;margin:0 auto;">
            <strong><asp:Label ID="lblLockedCount" runat="server" /></strong> delivery order(s) locked after too many wrong delivery codes.
            <a href="DeliveryCodes.aspx" style="font-weight:700;text-decoration:underline;">Review and unlock</a>
        </div>
    </asp:Panel>

    <section class="section" style="padding-top:20px;">
        <div class="grid grid-4">
            <div class="card reveal"><h3>Sales today</h3><div class="price" style="font-size:22px;">R<asp:Label ID="lblSales" runat="server" /></div></div>
            <div class="card reveal"><h3>Orders today</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblOrders" runat="server" /></div></div>
            <div class="card reveal"><h3>Active orders</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblActive" runat="server" /></div></div>
            <div class="card reveal"><h3>Low-stock items</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblLowStockCount" runat="server" /></div></div>
        </div>
    </section>

    <section class="section section-alt">
        <h2 style="text-align:left;">Orders are run from the FES</h2>
        <p class="lede" style="text-align:left;margin-bottom:0;max-width:820px;">
            Kitchen and counter staff prepare orders &mdash; including online orders &mdash; and mark them <strong>Ready</strong>
            in the Caf&eacute;101 desktop app (FES). Customers are notified automatically as soon as their order is ready, and delivery
            staff take it from there. This page is for monitoring: sales, stock, and how the team is performing.
        </p>
    </section>

    <section class="section">
        <div class="grid grid-2">
            <div>
                <h2 style="text-align:left;">Top sellers today</h2>
                <table>
                    <tr><th>Item</th><th>Qty sold</th></tr>
                    <asp:Repeater ID="rptTopSellers" runat="server">
                        <ItemTemplate><tr><td><%# Eval("ItemName") %></td><td><%# Eval("Qty") %></td></tr></ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoSales" runat="server" CssClass="empty-state" Text="No sales recorded yet today." Visible="false" />
            </div>
            <div>
                <h2 style="text-align:left;">Attention required</h2>
                <table>
                    <tr><th>Item</th><th>Category</th><th>Stock</th></tr>
                    <asp:Repeater ID="rptLowStock" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("Name") %></td><td><%# Eval("Category") %></td>
                                <td><span class="badge badge-lowstock"><%# Eval("StockQty") %> left</span></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoLowStock" runat="server" CssClass="empty-state" Text="No low-stock alerts." Visible="false" />
            </div>
        </div>
    </section>


    <section class="section">
        <p class="empty-state" style="font-size:13px;">
            This dashboard shows today's live operations. For sales trends, peak hours, online vs
            in-person split, customer feedback, and cancellations, see the <a href="Reports.aspx">Reports</a> page.
        </p>
    </section>
</asp:Content>
