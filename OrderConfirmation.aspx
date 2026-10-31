<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderConfirmation.aspx.cs" Inherits="Cafe101Website.OrderConfirmation" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Order confirmed</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <asp:Panel ID="pnlFound" runat="server">
            <h2>Thank you &mdash; your order is confirmed</h2>
            <p class="lede">Order #<asp:Label ID="lblOrderId" runat="server" /></p>
            <p><asp:Label ID="lblSchedule" runat="server" Visible="false" style="font-weight:700;" /></p>
            <p>Keep this order number to track your order at any time.</p>
            <p style="font-size:20px;font-weight:700;">Total: R<asp:Label ID="lblTotal" runat="server" /></p>
            <a class="btn btn-primary" runat="server" ID="lnkTrack">Track this order</a>
            <a class="btn btn-outline" href="Menu.aspx">Back to menu</a>
        </asp:Panel>
        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty-state">
            <p>We couldn't find that order.</p>
            <a class="btn btn-primary" href="Menu.aspx">Back to menu</a>
        </asp:Panel>
    </section>
</asp:Content>
