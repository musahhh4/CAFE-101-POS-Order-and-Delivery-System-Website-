<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StaffUseFES.aspx.cs" Inherits="Cafe101Website.StaffUseFES" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Staff login</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <div class="card-icon" style="margin:0 auto 16px;width:60px;height:60px;font-size:28px;">&#127859;</div>
        <h2>Counter &amp; kitchen staff use the in-store system</h2>
        <p class="lede" style="max-width:480px;margin:0 auto;">
            Your role (<asp:Label ID="lblRole" runat="server" />) works from the till/kitchen terminal &mdash;
            the Caf&eacute;101 front-end system (FES) &mdash; rather than this website. The website is for customers,
            managers, and delivery staff who need remote access.
        </p>
        <a class="btn btn-primary" href="../Default.aspx" style="margin-top:20px;display:inline-block;">Back to home</a>
    </section>
</asp:Content>
