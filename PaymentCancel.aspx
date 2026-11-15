<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentCancel.aspx.cs" Inherits="Cafe101Website.PaymentCancel" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Payment cancelled</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <h2>Payment cancelled</h2>
        <p class="lede">No worries - your order is still saved. You can find it under your orders and try paying again.</p>
        <a class="btn btn-primary" href="Account/CustomerDashboard.aspx">Go to my orders</a>
        <a class="btn btn-outline" href="Menu.aspx">Back to menu</a>
    </section>
</asp:Content>
