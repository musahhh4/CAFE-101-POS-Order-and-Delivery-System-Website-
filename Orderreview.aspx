<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderReview.aspx.cs" Inherits="Cafe101Website.OrderReview" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Review your order</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="max-width:1000px;margin:0 auto;">
        <a href="Account/CustomerDashboard.aspx" class="back-link">&larr; Back to my orders</a>
        <h1>Review items from order #<asp:Label ID="lblOrderId" runat="server" /></h1>
        <p class="lede">Choose an item to rate it and read comments from other customers.</p>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger" Visible="false" />
        <asp:Repeater ID="rptItems" runat="server">
            <HeaderTemplate><div class="grid grid-3"></HeaderTemplate>
            <ItemTemplate>
                <article class="card reviewable-item-card">
                    <div class="card-photo"><img loading="lazy" src='<%# Cafe101Website.Code.DatabaseHelper.ResolveItemPhoto(Convert.ToString(Eval("Name")), Convert.ToString(Eval("ImagePath"))) ?? ("Content/Images/menu/" + Eval("ImagePath")) %>' alt='<%# Eval("Name") %>' onerror="this.onerror=null;this.src='Content/Images/menu/placeholder.svg';" /></div>
                    <h3><%# Eval("Name") %></h3>
                    <p class="desc"><%# Eval("Description") %></p>
                    <a class="btn btn-primary btn-full" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") + "&order=" + Request.QueryString["id"] + "#reviews" %>'>Rate and review</a>
                </article>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
        <asp:Panel ID="pnlNoItems" runat="server" CssClass="empty-state" Visible="false">There are no items left to review for this order.</asp:Panel>
    </section>
</asp:Content>
