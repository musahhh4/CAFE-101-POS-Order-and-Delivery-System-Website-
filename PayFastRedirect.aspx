<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PayFastRedirect.aspx.cs" Inherits="Cafe101Website.PayFastRedirect" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Redirecting to payment</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <h2>Redirecting you to PayFast...</h2>
        <p class="lede">Please wait a moment while we take you to our secure payment page.</p>
        <asp:PlaceHolder ID="phForm" runat="server" />
    </section>
</asp:Content>
