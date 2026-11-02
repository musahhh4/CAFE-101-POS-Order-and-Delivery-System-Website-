<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="Cafe101Website.Cart" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Your cart</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <h2>Your cart</h2>
        <asp:Label ID="lblStockNotice" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;max-width:720px;margin:0 auto 16px;" />

        <asp:Panel ID="pnlCart" runat="server">
            <%= WelcomeBanner %>
            <table style="max-width:720px;margin:0 auto 20px;">
                <tr><th>Item</th><th>Qty</th><th>Unit price</th><th>Subtotal</th><th></th></tr>
                <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Name") %></td>
                            <td><%# Eval("Quantity") %></td>
                            <td><%# UnitPriceHtml(Eval("OriginalPrice"), Eval("Price"), Eval("Discounted")) %></td>
                            <td>R<%# Eval("Subtotal", "{0:0.00}") %></td>
                            <td><asp:LinkButton runat="server" CommandName="Remove" CommandArgument='<%# Eval("ItemID") %>'
                                    Text="Remove" style="color:var(--danger);" ToolTip="Remove this item from your cart"
                                    CausesValidation="false" OnClientClick="return confirm('Remove this item from your cart?');" /></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
            <div style="max-width:720px;margin:0 auto;text-align:right;font-size:18px;font-weight:700;">
                
Subtotal: R<asp:Label ID="lblSubtotal" runat="server" />
<asp:Panel ID="pnlBirthday" runat="server">
    <br />
    Birthday Discount: R<asp:Label ID="lblBirthdayDiscount" runat="server" />
</asp:Panel>
<br />Total: R<asp:Label ID="lblTotal" runat="server" />

                <div style="font-size:13px;font-weight:600;color:var(--success);"><%= SavingsText %></div>
            </div>
            <div class="plan-banner" style="max-width:720px;">
                <span class="plan-icon">&#9200;</span>
                <div>
                    <strong>Need it later?</strong><br />
                    <span class="plan-sub">Schedule this order for tomorrow, or any weekday this week.<br />Delivery orders have a R35.00 delivery fee, added at checkout.</span>
                </div>
                <a class="btn btn-schedule" href="Checkout.aspx?when=later">Schedule for later</a>
            </div>
            <div style="max-width:720px;margin:20px auto;display:flex;gap:12px;justify-content:flex-end;flex-wrap:wrap;">
                <a class="btn btn-outline" href="Menu.aspx">Continue shopping</a>
                <a class="btn btn-primary" href="Checkout.aspx">Checkout now</a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-state" Visible="false">
            <p>Your cart is empty.</p>
            <a class="btn btn-primary" href="Menu.aspx">Browse the menu</a>
        </asp:Panel>
    </section>
</asp:Content>