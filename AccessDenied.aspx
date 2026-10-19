<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="Cafe101Website.AccessDenied" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Access denied</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section empty-state">
        <h2>Access denied</h2>
        <p>Your account doesn't have permission to view that page.</p>
        <a class="btn btn-primary" href="Default.aspx">Back to home</a>
    </section>
</asp:Content>
