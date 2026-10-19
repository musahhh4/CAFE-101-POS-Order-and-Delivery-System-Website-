<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentCancel.aspx.cs" Inherits="Cafe101Website.PaymentCancel" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Payment cancelled</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <h2>Payment cancelled</h2>
        <p class="lede">No worries - your order is still saved. You can try paying again, or choose cash/card on collection instead.</p>
        <a class="btn btn-primary" href="Account/CustomerDashboard.aspx">Go to my orders</a>
        <a class="btn btn-outline" href="Menu.aspx">Back to menu</a>
    </section>
</asp:Content>
