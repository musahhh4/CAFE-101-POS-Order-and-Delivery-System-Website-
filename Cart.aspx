<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="Cafe101Website.Cart" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Your cart</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <h2>Your cart</h2>
        <asp:Label ID="lblStockNotice" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;max-width:720px;margin:0 auto 16px;" />

        <asp:Panel ID="pnlCart" runat="server">
            <table style="max-width:720px;margin:0 auto 20px;">
                <tr><th>Item</th><th>Qty</th><th>Unit price</th><th>Subtotal</th><th></th><th></th></tr>
                <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Name") %></td>
                            <td style="display:flex;gap:6px;align-items:center;">
                                <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Quantity") %>'
                                    title="Enter a quantity of 1 or more" style="width:56px;padding:6px;border-radius:6px;border:1px solid var(--border);" />
                                <asp:RangeValidator runat="server" ControlToValidate="txtQty" CssClass="field-error"
                                    MinimumValue="1" MaximumValue="99" Type="Integer" Display="Dynamic" Text="Qty 1-99" />
                            </td>
                            <td>R<%# Eval("Price", "{0:0.00}") %></td>
                            <td>R<%# Eval("Subtotal", "{0:0.00}") %></td>
                            <td><asp:LinkButton runat="server" CommandName="UpdateQty" CommandArgument='<%# Eval("ItemID") %>'
                                    Text="Update" ToolTip="Update this item's quantity" /></td>
                            <td><asp:LinkButton runat="server" CommandName="Remove" CommandArgument='<%# Eval("ItemID") %>'
                                    Text="Remove" style="color:var(--danger);" ToolTip="Remove this item from your cart"
                                    CausesValidation="false" OnClientClick="return confirm('Remove this item from your cart?');" /></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
            <div style="max-width:720px;margin:0 auto;text-align:right;font-size:18px;font-weight:700;">
                Total: R<asp:Label ID="lblTotal" runat="server" />
            </div>
            <div style="max-width:720px;margin:20px auto;display:flex;gap:12px;justify-content:flex-end;">
                <a class="btn btn-outline" href="Menu.aspx">Continue shopping</a>
                <a class="btn btn-primary" href="Checkout.aspx">Checkout</a>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-state" Visible="false">
            <p>Your cart is empty.</p>
            <a class="btn btn-primary" href="Menu.aspx">Browse the menu</a>
        </asp:Panel>
    </section>
</asp:Content>
