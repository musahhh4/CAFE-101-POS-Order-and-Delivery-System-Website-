<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManagerDashboard.aspx.cs" Inherits="Cafe101Website.Account.ManagerDashboard" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manager dashboard</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <%-- ===== WELCOME BANNER ===== --%>
    <section class="mgr-welcome">
        <div class="mgr-welcome-inner">
            <span class="mgr-eyebrow"><span class="dot"></span> Manager portal</span>
            <h1><asp:Label ID="lblGreeting" runat="server" /></h1>
            <p class="mgr-date"><asp:Label ID="lblToday" runat="server" /></p>
            <p class="mgr-intro">
                Here&rsquo;s how Caf&eacute;101 is doing right now &mdash; sales, stock, customer reviews and everything
                that needs your attention, all in one place.
            </p>
            <asp:Panel ID="pnlMailAlert" runat="server" Visible="false" CssClass="mgr-alert">
                &#9993; You have <strong><asp:Label ID="lblMailAlertCount" runat="server" /></strong> unread message(s) in your mailbox.
                <a href="Mailbox.aspx">Open mailbox &rarr;</a>
            </asp:Panel>
        </div>
    </section>

    <asp:Panel ID="pnlLocked" runat="server" Visible="false" CssClass="section" style="padding-top:20px;padding-bottom:0;">
        <div class="alert alert-danger" style="max-width:1160px;margin:0 auto;">
            <strong><asp:Label ID="lblLockedCount" runat="server" /></strong> delivery order(s) locked after too many wrong delivery codes.
            <a href="DeliveryCodes.aspx" style="font-weight:700;text-decoration:underline;">Review and unlock</a>
        </div>
    </asp:Panel>

    <%-- ===== TODAY AT A GLANCE ===== --%>
    <section class="section" style="padding-bottom:0;">
        <h2 style="text-align:left;">Today at a glance</h2>
        <div class="grid grid-4">
            <div class="card reveal"><h3>Sales today</h3><div class="price" style="font-size:22px;">R<asp:Label ID="lblSales" runat="server" /></div></div>
            <div class="card reveal"><h3>Orders today</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblOrders" runat="server" /></div></div>
            <div class="card reveal"><h3>Active orders</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblActive" runat="server" /></div></div>
            <div class="card reveal"><h3>Low-stock items</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblLowStockCount" runat="server" /></div></div>
        </div>
    </section>

    <%-- ===== QUICK ACTIONS ===== --%>
    <section class="section" style="padding-bottom:0;">
        <h2 style="text-align:left;">Where would you like to go?</h2>
        <div class="grid grid-3">
            <a class="card mgr-tile" href="Reports.aspx">
                <div class="card-icon">&#128202;</div>
                <h3>Reports</h3>
                <p class="desc">Sales trends, peak hours, online vs in-person, deliveries and cancellations.</p>
            </a>
            <a class="card mgr-tile" href="Reports.aspx#reviews">
                <div class="card-icon">&#11088;</div>
                <h3>Customer reviews</h3>
                <p class="desc">Service ratings and item reviews left by your customers.</p>
            </a>
            <a class="card mgr-tile" href="MenuManagement.aspx">
                <div class="card-icon">&#127869;</div>
                <h3>Menu items</h3>
                <p class="desc">Add, edit or remove menu items, prices and stock.</p>
            </a>
            <a class="card mgr-tile" href="CustomerManagement.aspx">
                <div class="card-icon">&#128101;</div>
                <h3>Customers</h3>
                <p class="desc">Deactivate or reactivate customer accounts.</p>
            </a>
            <a class="card mgr-tile" href="EmployeeManagement.aspx">
                <div class="card-icon">&#129489;</div>
                <h3>Employees</h3>
                <p class="desc">Manage your staff accounts.</p>
            </a>
            <a class="card mgr-tile" href="Mailbox.aspx">
                <div class="card-icon">&#9993;</div>
                <h3>Mailbox <asp:Label ID="lblMailBadge" runat="server" Visible="false" CssClass="mgr-badge" /></h3>
                <p class="desc">Customer messages, scheduled orders and new reviews.</p>
            </a>
            <a class="card mgr-tile" href="DeliveryCodes.aspx">
                <div class="card-icon">&#128274;</div>
                <h3>Locked deliveries <asp:Label ID="lblLockedBadge" runat="server" Visible="false" CssClass="mgr-badge" /></h3>
                <p class="desc">Delivery orders locked after wrong delivery codes.</p>
            </a>
        </div>
    </section>

    <%-- ===== LATEST REVIEWS ===== --%>
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:baseline;flex-wrap:wrap;gap:8px;">
            <h2 style="text-align:left;margin-bottom:0;">Latest customer reviews</h2>
            <a href="Reports.aspx#reviews">See all reviews &rarr;</a>
        </div>
        <table style="margin-top:14px;">
            <tr><th>About</th><th>Rating</th><th>Comment</th><th>Date</th></tr>
            <asp:Repeater ID="rptRecentReviews" runat="server">
                <ItemTemplate>
                    <tr>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("About"))) %></td>
                        <td style="white-space:nowrap;color:var(--gold-bright);"><%# Stars(Eval("Rating")) %></td>
                        <td><%# Server.HtmlEncode(Convert.ToString(Eval("Comment"))) %></td>
                        <td style="white-space:nowrap;"><%# Eval("FeedbackDate") %></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblNoReviews" runat="server" CssClass="empty-state" Text="No customer reviews yet." Visible="false" />
    </section>

    <%-- ===== TOP SELLERS / LOW STOCK ===== --%>
    <section class="section">
        <div class="grid grid-2">
            <div>
                <h2 style="text-align:left;">Top sellers today</h2>
                <table>
                    <tr><th>Item</th><th>Qty sold</th></tr>
                    <asp:Repeater ID="rptTopSellers" runat="server">
                        <ItemTemplate><tr><td><%# Eval("ItemName") %></td><td><%# Eval("Qty") %></td></tr></ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoSales" runat="server" CssClass="empty-state" Text="No sales recorded yet today." Visible="false" />
            </div>
            <div>
                <h2 style="text-align:left;">Attention required</h2>
                <table>
                    <tr><th>Item</th><th>Category</th><th>Stock</th></tr>
                    <asp:Repeater ID="rptLowStock" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("Name") %></td><td><%# Eval("Category") %></td>
                                <td><span class="badge badge-lowstock"><%# Eval("StockQty") %> left</span></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoLowStock" runat="server" CssClass="empty-state" Text="No low-stock alerts." Visible="false" />
            </div>
        </div>
    </section>

    <section class="section" style="padding-top:0;">
        <p class="empty-state" style="font-size:13px;">
            Orders are prepared in the Caf&eacute;101 desktop app (FES): kitchen and counter staff mark them <strong>Ready</strong>,
            customers are notified automatically, and delivery staff take it from there. This portal is for monitoring and management.
        </p>
    </section>

    <style>
        .mgr-welcome{background:linear-gradient(135deg,#1A0F06 0%,#2E1B0C 60%,#3a2412 100%);color:#fff;padding:54px 24px 46px;border-bottom:3px solid var(--gold);}
        .mgr-welcome-inner{max-width:1160px;margin:0 auto;}
        .mgr-eyebrow{display:inline-flex;align-items:center;gap:8px;background:rgba(196,154,82,.14);border:1px solid rgba(196,154,82,.35);color:#E8C077;font-size:12.5px;font-weight:600;letter-spacing:.06em;text-transform:uppercase;padding:7px 16px;border-radius:30px;margin-bottom:18px;}
        .mgr-eyebrow .dot{width:6px;height:6px;border-radius:50%;background:#E8C077;box-shadow:0 0 8px #E8C077;}
        .mgr-welcome h1{font-size:42px;line-height:1.1;margin:0 0 6px;color:#fff;font-weight:600;}
        .mgr-date{margin:0 0 14px;color:#E8C077;font-weight:600;font-size:15px;}
        .mgr-intro{margin:0;max-width:640px;color:#E8DCCA;font-size:16.5px;line-height:1.6;}
        .mgr-alert{display:inline-block;margin-top:22px;padding:10px 16px;border-radius:10px;background:rgba(232,192,119,.15);border:1px solid rgba(232,192,119,.45);color:#fff;font-size:14.5px;}
        .mgr-alert a{color:#E8C077;font-weight:700;margin-left:8px;text-decoration:underline;}
        a.mgr-tile{display:block;color:inherit;text-decoration:none;}
        a.mgr-tile h3{color:var(--text);}
        .mgr-badge{display:inline-block;margin-left:6px;padding:1px 8px;border-radius:10px;background:#c0392b;color:#fff;font-size:12px;font-weight:700;vertical-align:middle;}
        @media(max-width:600px){.mgr-welcome h1{font-size:30px;}}
    </style>
</asp:Content>
