<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="Cafe101Website.About" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">About</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero" style="padding:56px 24px;">
        <h1 style="font-size:32px;">About Caf&eacute;<span>101</span></h1>
        <p>UKZN Westville's own campus caf&eacute;, now online.</p>
    </section>
    <section class="section">
        <div class="grid grid-2">
            <div>
                <h2 style="text-align:left;">Our story</h2>
                <p>Caf&eacute;101 opened its doors on UKZN Westville Campus in September 2024, serving
                   students and staff who needed good food without leaving campus. What started as a
                   walk-in counter has grown into a full ordering platform, letting you skip the queue
                   and order ahead for collection or delivery.</p>
            </div>
            <div>
                <h2 style="text-align:left;">How we're different</h2>
                <p>Every item on our menu is priced and stocked live &mdash; what you see is what's actually
                   available in the kitchen. Order status updates as your food moves from received to
                   preparing to ready, so you always know where things stand.</p>
            </div>
        </div>
    </section>
    <section class="section section-alt">
        <div class="grid grid-3" style="max-width:700px;margin:0 auto;">
            <div class="stat-counter reveal"><b data-count="<%= MenuItemCount %>">0</b><span>Menu items</span></div>
            <div class="stat-counter reveal"><b data-count="<%= CompletedOrders %>">0</b><span>Orders served</span></div>
            <div class="stat-counter reveal"><b data-count="5" data-suffix="min">0</b><span>Avg. wait time</span></div>
        </div>
    </section>
    <section class="section" style="text-align:center;">
        <h2>Find us</h2>
        <p class="lede">UKZN Westville Campus, Durban &middot; Open Monday&ndash;Friday, 07:00&ndash;17:00</p>
        <a class="btn btn-primary" href="Contact.aspx">Get directions</a>
    </section>
    <script>
        // Animated stat counters &mdash; count up once when scrolled into view
        document.addEventListener('DOMContentLoaded', function () {
            var counters = document.querySelectorAll('.stat-counter b[data-count]');
            var obs = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (!entry.isIntersecting) return;
                    var el = entry.target;
                    var target = parseInt(el.getAttribute('data-count'), 10) || 0;
                    var suffix = el.getAttribute('data-suffix') || '+';
                    var start = 0, duration = 1200, startTime = null;
                    function step(ts) {
                        if (!startTime) startTime = ts;
                        var progress = Math.min((ts - startTime) / duration, 1);
                        el.textContent = Math.floor(progress * target) + (progress === 1 ? suffix : '');
                        if (progress < 1) requestAnimationFrame(step);
                    }
                    requestAnimationFrame(step);
                    obs.unobserve(el);
                });
            }, { threshold: 0.4 });
            counters.forEach(function (c) { obs.observe(c); });
        });
    </script>
</asp:Content>
