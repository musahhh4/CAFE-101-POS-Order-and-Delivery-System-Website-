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

            <asp:Panel ID="pnlOtp" runat="server" Visible="false"
                style="max-width:420px;margin:20px auto;padding:18px;border:1px solid var(--border);border-radius:14px;">
                <p style="margin:0 0 6px;font-weight:600;">Your delivery code</p>
                <div style="font-size:36px;letter-spacing:8px;font-weight:800;">
                    <asp:Label ID="lblOtp" runat="server" />
                </div>
                <p style="font-size:13px;color:var(--sub);margin:8px 0 0;">
                    Give this code to the driver <strong>only when your order arrives</strong>.
                    The delivery can't be completed without it. We've also emailed it to you.
                </p>
            </asp:Panel>

            <a class="btn btn-primary" runat="server" ID="lnkTrack">Track this order</a>
            <a class="btn btn-outline" href="Menu.aspx">Back to menu</a>
        </asp:Panel>
        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty-state">
            <p>We couldn't find that order.</p>
            <a class="btn btn-primary" href="Menu.aspx">Back to menu</a>
        </asp:Panel>
    </section>
</asp:Content>
