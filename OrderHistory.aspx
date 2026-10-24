<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderHistory.aspx.cs" Inherits="Cafe101Website.OrderHistory" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Order history</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <span class="section-tag">Your orders</span>
        <h2>Order history</h2>
        <p class="lede"><asp:Label ID="lblSummary" runat="server" /></p>

        <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound">
            <ItemTemplate>
                <div class="card" style="max-width:860px;margin:0 auto 18px;text-align:left;">
                    <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:10px;">
                        <div>
                            <h3 style="margin:0;">Order #<%# Eval("OrderID") %></h3>
                            <p class="desc" style="margin:4px 0 0;"><%# Eval("OrderTime") %> &middot; <%# Eval("OrderType") %></p>
                        </div>
                        <span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span>
                    </div>

                    <table style="margin:14px 0;">
                        <tr><th>Item</th><th>Qty</th><th>Price</th><th>Subtotal</th></tr>
                        <asp:Repeater ID="rptItems" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %></td>
                                    <td><%# Eval("Quantity") %></td>
                                    <td>R<%# Eval("UnitPrice", "{0:0.00}") %></td>
                                    <td>R<%# Eval("LineTotal", "{0:0.00}") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>

                    <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:10px;">
                        <strong>Total: R<%# Eval("TotalAmount", "{0:0.00}") %></strong>
                        <span style="display:flex;gap:14px;flex-wrap:wrap;">
                            <a href='<%# ResolveUrl("~/TrackOrder.aspx?id=") + Eval("OrderID") %>'>Track</a>
                            <a runat="server" visible='<%# (int)Eval("CanReview") == 1 %>'
                               href='<%# ResolveUrl("~/OrderReview.aspx?id=") + Eval("OrderID") %>'>Leave a review</a>
                        </span>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="You haven't placed any orders yet." Visible="false" />

        <div style="text-align:center;margin-top:24px;display:flex;gap:12px;justify-content:center;flex-wrap:wrap;">
            <a class="btn btn-primary" href="Menu.aspx">Order again</a>
            <a class="btn btn-outline" href="Default.aspx">Back to home</a>
        </div>
    </section>
</asp:Content>
