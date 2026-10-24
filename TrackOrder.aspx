<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrackOrder.aspx.cs" Inherits="Cafe101Website.TrackOrder" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Track order</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="text-align:center;">
        <h2>Track your order</h2>
        <p class="lede">Enter your order number to see its current status</p>

        <div style="display:flex;gap:10px;justify-content:center;margin-bottom:24px;">
            <asp:TextBox ID="txtOrderId" runat="server" placeholder="e.g. 1048" style="padding:10px 12px;border-radius:8px;border:1px solid var(--border);max-width:180px;" />
            <asp:Button ID="btnTrack" runat="server" Text="Track" CssClass="btn btn-primary" OnClick="btnTrack_Click" />
        </div>

        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:inline-block;" />

        <asp:Panel ID="pnlResult" runat="server" Visible="false">
            <h3>Order #<asp:Label ID="lblOrderId" runat="server" /> &mdash; <asp:Label ID="lblType" runat="server" /></h3>
            <div class="tracker">
                <asp:Repeater ID="rptSteps" runat="server">
                    <ItemTemplate>
                        <div class='step <%# (bool)Eval("Done") ? "done" : "" %>'>
                            <div class="dot"></div><%# Eval("Label") %>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <p style="color:var(--sub);">Placed <asp:Label ID="lblTime" runat="server" /> &middot; Total R<asp:Label ID="lblTotal" runat="server" /></p>
        </asp:Panel>
    </section>
</asp:Content>
