<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManagerDashboard.aspx.cs" Inherits="Cafe101Website.Account.ManagerDashboard" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manager dashboard</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Today's business status</h2>
            <div style="display:flex;gap:10px;flex-wrap:wrap;">
                <a class="btn btn-outline" href="Reports.aspx" title="Sales trends, peak hours, and feedback">Reports</a>
                <a class="btn btn-outline" href="CustomerManagement.aspx" title="Add, edit, or deactivate customers">Customers</a>
                <a class="btn btn-outline" href="EmployeeManagement.aspx" title="Add, edit, or deactivate staff">Employees</a>
                <a class="btn btn-primary" href="MenuManagement.aspx" title="Add, edit, or remove menu items">Manage menu items</a>
            </div>
        </div>
    </section>
    <section class="section" style="padding-top:20px;">
        <div class="grid grid-4">
            <div class="card reveal"><h3>Sales today</h3><div class="price" style="font-size:22px;">R<asp:Label ID="lblSales" runat="server" /></div></div>
            <div class="card reveal"><h3>Orders today</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblOrders" runat="server" /></div></div>
            <div class="card reveal"><h3>Active orders</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblActive" runat="server" /></div></div>
            <div class="card reveal"><h3>Low-stock items</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblLowStockCount" runat="server" /></div></div>
        </div>
    </section>

    <section class="section section-alt">
        <h2 style="text-align:left;">Kitchen queue</h2>
        <p class="lede" style="text-align:left;margin-bottom:16px;">Orders waiting to be prepared, oldest first</p>
        <table style="max-width:900px;">
            <tr><th>Order #</th><th>Customer</th><th>Type</th><th>Status</th><th>Notes</th><th>Waiting</th><th>Action</th></tr>
            <asp:Repeater ID="rptKitchen" runat="server" OnItemCommand="rptKitchen_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("CustomerName") %></td>
                        <td><%# Eval("OrderType") %></td>
                        <td><span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span></td>
                        <td><%# string.IsNullOrEmpty(Eval("SpecialInstructions").ToString()) ? "&mdash;" : Eval("SpecialInstructions") %></td>
                        <td><%# Eval("MinutesAgo") %> min</td>
                        <td>
                            <asp:LinkButton runat="server" CssClass="btn btn-primary"
                                CommandName="Advance" CommandArgument='<%# Eval("OrderID") + "|" + Eval("Status") %>'
                                Text='<%# (string)Eval("Status") == "Pending" ? "Start preparing" : "Mark ready" %>' />
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblKitchenEmpty" runat="server" CssClass="empty-state" Text="No orders waiting &mdash; the queue is clear." Visible="false" />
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

    <section class="section section-alt">
        <h2 style="text-align:left;">Delivery queue</h2>
        <p class="lede" style="text-align:left;margin-bottom:16px;">Orders ready for delivery or currently out &mdash; managed here or by delivery staff directly</p>
        <table style="max-width:900px;">
            <tr><th>Order #</th><th>Customer</th><th>Address</th><th>Total</th><th>Status</th><th>Action</th></tr>
            <asp:Repeater ID="rptDelivery" runat="server" OnItemCommand="rptDelivery_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("CustomerName") %></td>
                        <td><%# Eval("DeliveryAddress") %></td>
                        <td>R<%# Eval("TotalAmount","{0:0.00}") %></td>
                        <td><span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span></td>
                        <td>
                            <asp:LinkButton runat="server" CssClass="btn btn-primary"
                                CommandName="Advance" CommandArgument='<%# Eval("OrderID") + "|" + Eval("Status") %>'
                                Text='<%# (string)Eval("Status") == "Ready" ? "Out for delivery" : "Mark delivered" %>' />
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblDeliveryEmpty" runat="server" CssClass="empty-state" Text="No deliveries pending right now." Visible="false" />
    </section>

    <section class="section section-alt">
        <h2 style="text-align:left;">Collection queue</h2>
        <p class="lede" style="text-align:left;margin-bottom:16px;">Orders ready for collection at the counter</p>
        <table style="max-width:900px;">
            <tr><th>Order #</th><th>Customer</th><th>Total</th><th>Status</th><th>Action</th></tr>
            <asp:Repeater ID="rptCollection" runat="server" OnItemCommand="rptCollection_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("CustomerName") %></td>
                        <td>R<%# Eval("TotalAmount","{0:0.00}") %></td>
                        <td><span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span></td>
                        <td>
                            <asp:LinkButton runat="server" CssClass="btn btn-primary"
                                CommandName="Advance" CommandArgument='<%# Eval("OrderID") + "|" + Eval("Status") %>'
                                Text='<%# (string)Eval("Status") == "Ready" ? "Ready for collection" : "Mark collected" %>' />
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblCollectionEmpty" runat="server" CssClass="empty-state" Text="No collections pending right now." Visible="false" />
    </section>

    <section class="section">
        <p class="empty-state" style="font-size:13px;">
            This dashboard shows today's live operations. For sales trends, peak hours, online vs
            in-person split, customer feedback, and cancellations, see the <a href="Reports.aspx">Reports</a> page.
        </p>
    </section>
</asp:Content>
