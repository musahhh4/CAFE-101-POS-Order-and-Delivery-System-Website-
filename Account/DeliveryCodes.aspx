<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeliveryCodes.aspx.cs" Inherits="Cafe101Website.Account.DeliveryCodes" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Locked deliveries</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <h2>Locked deliveries</h2>
        <p class="lede">Orders where the driver entered the wrong delivery code too many times</p>

        <asp:Label ID="lblMsg" runat="server" CssClass="alert" Visible="false" style="display:block;max-width:900px;margin:0 auto 14px;" />

        <table style="max-width:900px;margin:0 auto;">
            <tr><th>Order #</th><th>Customer</th><th>Address</th><th>Driver</th><th>Status</th><th>Action</th></tr>
            <asp:Repeater ID="rptLocked" runat="server" OnItemCommand="rptLocked_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("CustomerName") %></td>
                        <td><%# Eval("DeliveryAddress") %></td>
                        <td><%# Eval("Driver") %></td>
                        <td><span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span></td>
                        <td>
                            <asp:LinkButton runat="server" CssClass="btn btn-primary" CommandName="Unlock"
                                CommandArgument='<%# Eval("OrderID") %>' Text="Unlock (same code)"
                                OnClientClick="return confirm('Give the driver 5 more tries with the same code?');" />
                            <asp:LinkButton runat="server" CssClass="btn btn-outline" CommandName="Reissue"
                                CommandArgument='<%# Eval("OrderID") %>' Text="New code &amp; email customer"
                                OnClientClick="return confirm('Generate a new code and email it to the customer?');" />
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No locked deliveries." Visible="false" />
    </section>
</asp:Content>
