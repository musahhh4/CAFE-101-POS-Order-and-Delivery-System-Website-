<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentReturn.aspx.cs" Inherits="Cafe101Website.PaymentReturn" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Payment complete</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <h2>Thank you</h2>
        <p class="lede"><asp:Label ID="lblMessage" runat="server" /></p>
        <a class="btn btn-primary" runat="server" ID="lnkConfirmation">View order confirmation</a>
    </section>
</asp:Content>
