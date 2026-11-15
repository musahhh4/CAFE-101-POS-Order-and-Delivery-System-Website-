<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerDashboard.aspx.cs" Inherits="Cafe101Website.Account.CustomerDashboard" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">My account</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlFrequent" runat="server" Visible="false">
        <section class="section" style="padding-bottom:0;">
            <h2>Reorder your usual</h2>
            <p class="lede">Your most-ordered items, one tap away</p>
            <asp:Label ID="lblReorderMsg" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;max-width:900px;margin:0 auto 16px;" />
            <div class="grid grid-4">
                <asp:Repeater ID="rptFrequent" runat="server" OnItemCommand="rptFrequent_ItemCommand">
                    <ItemTemplate>
                        <div class="card">
                            <h3><%# Eval("ItemName") %></h3>
                            <p class="desc">Ordered <%# Eval("TimesOrdered") %> time<%# (int)Eval("TimesOrdered") == 1 ? "" : "s" %> before</p>
                            <div class="price">R<%# Eval("Price","{0:0.00}") %></div>
                            <asp:LinkButton runat="server" CssClass="btn btn-primary btn-full" style="margin-top:12px;"
                                CommandName="AddToCart" CommandArgument='<%# Eval("ItemID") + "|" + Eval("ItemName") %>'
                                Enabled='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 %>'
                                Text='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "Add to cart" : "Unavailable" %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>
    </asp:Panel>

    <section class="section">
        <h2>My orders</h2>
        <p class="lede"><%= WelcomePrefix %> <asp:Label ID="lblName" runat="server" /></p>

        <asp:Panel ID="pnlRate" runat="server" Visible="false" CssClass="rate-banner">
            <span><strong>How was order #<asp:Label ID="lblRateOrder" runat="server" />?</strong> It's complete &mdash; rate our service and the items.</span>
            <asp:HyperLink ID="lnkRate" runat="server" CssClass="btn btn-primary">&#9733; Rate this order</asp:HyperLink>
        </asp:Panel>

        <asp:Label ID="lblCancelMsg" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;max-width:900px;margin:0 auto 16px;" />

        <table style="max-width:960px;margin:0 auto;">
            <tr><th>Order #</th><th>Type</th><th>Status</th><th>Total</th><th>Placed</th><th colspan="3"></th></tr>
            <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("OrderType") %></td>
                        <td><span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span></td>
                        <td>R<%# Eval("TotalAmount","{0:0.00}") %></td>
                        <td><%# Eval("OrderTime") %></td>
                        <td><a href='<%# "../TrackOrder.aspx?id=" + Eval("OrderID") %>'>Track</a></td>
                        <td>
                            <asp:LinkButton runat="server" Visible='<%# (int)Eval("CanCancel")==1 %>'
                                CommandName="CancelOrder" CommandArgument='<%# Eval("OrderID") %>'
                                style="color:var(--danger);" ToolTip="Cancel this order before the kitchen starts preparing it"
                                OnClientClick="return confirm('Are you sure you want to cancel this order? This cannot be undone.');">Cancel</asp:LinkButton>
                        </td>
                        <td>
                            <a runat="server" Visible='<%# (int)Eval("CanReview")==1 %>'
                               href='<%# "../OrderReview.aspx?id=" + Eval("OrderID") %>' title="Review items from this completed order">Leave a review</a>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="You haven't placed any orders yet." Visible="false" />
        <div style="text-align:center;margin-top:24px;display:flex;gap:12px;justify-content:center;flex-wrap:wrap;">
            <a class="btn btn-primary" href="../Menu.aspx">Order again</a>
            <a class="btn btn-outline" style="color:var(--text);border-color:var(--border);" href="../TrackOrder.aspx">Track an order</a>
            <a class="btn btn-outline" style="color:var(--text);border-color:var(--border);" href="Profile.aspx">Edit profile</a>
        </div>
    </section>
</asp:Content>
