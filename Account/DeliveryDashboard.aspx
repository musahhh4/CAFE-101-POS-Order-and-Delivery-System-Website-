<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeliveryDashboard.aspx.cs" Inherits="Cafe101Website.Account.DeliveryDashboard" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Deliveries</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <h2>Delivery queue</h2>
        <p class="lede">Orders ready for delivery or currently out</p>

        <table style="max-width:900px;margin:0 auto;">
            <tr><th>Order #</th><th>Customer</th><th>Address</th><th>Total</th><th>Due</th><th>Status</th><th>Action</th></tr>
            <asp:Repeater ID="rptQueue" runat="server" OnItemCommand="rptQueue_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderID") %></td>
                        <td><%# Eval("CustomerName") %></td>
                        <td><%# Eval("DeliveryAddress") %></td>
                        <td>R<%# Eval("TotalAmount","{0:0.00}") %></td>
                        <td><%# Eval("DueText") %></td>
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
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No deliveries pending right now." Visible="false" />
    </section>
</asp:Content>
