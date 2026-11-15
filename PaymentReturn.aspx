<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentReturn.aspx.cs" Inherits="Cafe101Website.PaymentReturn" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Order placed</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pr-overlay{position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(0,0,0,.75);display:flex;align-items:center;justify-content:center;z-index:9999;padding:16px;}
        .pr-box{background:#1a1109;color:#fff;border:1px solid #c9a064;border-radius:18px;max-width:420px;width:100%;padding:32px 26px;text-align:center;box-shadow:0 20px 60px rgba(0,0,0,.6);}
        .pr-tick{width:84px;height:84px;border-radius:50%;background:#8bc34a;margin:0 auto 18px;display:flex;align-items:center;justify-content:center;font-size:48px;color:#fff;}
        .pr-box h2{margin:0 0 10px;font-size:24px;}
        .pr-box p{margin:8px 0;color:#d8cbb8;}
        .pr-order{font-size:20px;font-weight:700;color:#fff !important;}
        .pr-pin{margin:16px 0 6px;padding:12px;border:1px dashed #c9a064;border-radius:12px;}
        .pr-pin strong{display:block;font-size:30px;letter-spacing:6px;color:#f0c27b;}
        .pr-ok{margin-top:18px;width:100%;border:0;border-radius:999px;padding:14px;font-size:16px;font-weight:700;background:#f0c27b;color:#1a1109;cursor:pointer;}
    </style>
    <div class="pr-overlay">
        <div class="pr-box">
            <div class="pr-tick">&#10003;</div>
            <h2>Order Successfully Placed</h2>
            <p class="pr-order">Your order number is <asp:Literal ID="litOrderNo" runat="server" /></p>
            <p><asp:Label ID="lblMessage" runat="server" /></p>
            <asp:Panel ID="pnlPin" runat="server" Visible="false" CssClass="pr-pin">
                <span>Your delivery PIN &ndash; give it to the driver when your order arrives</span>
                <strong><asp:Literal ID="litPin" runat="server" /></strong>
            </asp:Panel>
            <button type="button" class="pr-ok" onclick="window.location.href='<%= TrackUrl %>';">OK</button>
        </div>
    </div>
</asp:Content>
