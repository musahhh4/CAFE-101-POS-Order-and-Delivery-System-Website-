<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Cafe101Website.Default" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Home</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <%= WelcomeBanner %>

    <section class="hero hero-split">
        <div class="hero-content">
            <span class="hero-eyebrow"><span class="dot"></span> Now taking orders on UKZN Westville</span>
            <h1>Where technology<br/>meets <span>taste</span>.</h1>
            <p>Fresh food. Easy ordering. Less waiting. Browse a live menu, check out in under
               a minute, and track your food from kitchen to counter.</p>
            <div class="hero-ctas">
                <a class="btn btn-primary btn-pulse" href="Menu.aspx">Order now &rarr;</a>
                <a class="btn btn-outline" href="Menu.aspx">View menu</a>
                <a class="btn btn-schedule" href="Menu.aspx">&#9200; Order for later</a>
                <a id="lnkOrderHistory" runat="server" class="btn btn-outline" href="~/OrderHistory.aspx" visible="false">&#128220; My order history</a>
            </div>
            <div class="hero-stats">
                <div class="stat"><b>07:00&ndash;17:00</b><span>Mon&ndash;Fri</span></div>
                <div class="stat"><b>&lt; 5 min</b><span>Avg. wait</span></div>
                <div class="stat"><b>Live</b><span>Menu &amp; stock</span></div>
            </div>
        </div>
        <div class="hero-photo">
            <video class="hero-video"
                   autoplay
                   muted
                   loop
                   playsinline
                   preload="auto"
                   poster="https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=700&q=70">
                <source src="<%= ResolveUrl("~/Content/Videos/hero.mp4") %>" type="video/mp4" />
                <source src="<%= ResolveUrl("~/Content/Videos/hero.mov") %>" type="video/quicktime" />
                Your browser does not support the video tag.
            </video>
        </div>
    </section>

    <section class="section" style="padding-bottom:0;">
        <div class="plan-banner">
            <span class="plan-icon">&#9200;</span>
            <div>
                <strong>Order ahead &mdash; skip the queue</strong><br />
                <span class="plan-sub">Choose your food now and schedule it for collection or delivery at the time that suits you &mdash; tomorrow or any weekday this week.</span>
            </div>
            <a class="btn btn-schedule" href="Menu.aspx">Schedule an order &rarr;</a>
        </div>
    </section>

    <section class="section">
        <span class="section-tag">On the menu</span>
        <h2>Featured this week</h2>
        <p class="lede">Popular picks, priced and stocked live</p>
        <div class="grid grid-4">
            <asp:Repeater ID="rptFeatured" runat="server">
                <ItemTemplate>
                    <div class="card reveal">
                        <div class="card-photo">
                            <img loading="lazy" src='<%# Cafe101Website.Code.DatabaseHelper.ResolveItemPhoto(Eval("Name").ToString(), Eval("ImagePath").ToString()) ?? ("Content/Images/menu/" + Eval("ImagePath")) %>'
                                 alt='<%# Eval("Name") %>' onerror="this.onerror=null;this.src='Content/Images/menu/placeholder.svg';" />
                            <span class="pop-tag">Popular</span>
                        </div>
                        <span class="cat-tag"><%# Eval("Category") %></span>
                        <h3><%# Eval("Name") %></h3>
                        <p class="desc"><%# Eval("Description") %></p>
                        <div class="price">R<%# Eval("Price", "{0:0.00}") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <section class="section section-alt">
        <span class="section-tag">Simple by design</span>
        <h2>How ordering works</h2>
        <div class="grid grid-4">
            <div class="card reveal"><div class="card-icon">1</div><h3>Browse</h3><p class="desc">Explore the menu by category &mdash; see live prices and availability.</p></div>
            <div class="card reveal"><div class="card-icon">2</div><h3>Order ahead</h3><p class="desc">Add items and check out for collection or delivery.</p></div>
            <div class="card reveal"><div class="card-icon">3</div><h3>We prepare</h3><p class="desc">Our kitchen gets started as soon as your order comes in.</p></div>
            <div class="card reveal"><div class="card-icon">4</div><h3>Track &amp; collect</h3><p class="desc">Watch your order status update, then collect or receive it.</p></div>
        </div>
    </section>

    <section class="section">
        <span class="section-tag">Why us</span>
        <h2>Why Caf&eacute;101</h2>
        <div class="grid grid-3">
            <div class="card reveal"><div class="card-icon">&#128205;</div><h3>Campus convenience</h3><p class="desc">Right on UKZN Westville campus &mdash; order from your next lecture and skip the queue.</p></div>
            <div class="card reveal"><div class="card-icon">&#129534;</div><h3>Real menu, real prices</h3><p class="desc">What you see is what's in stock, priced in Rand, updated live.</p></div>
            <div class="card reveal"><div class="card-icon">&#128230;</div><h3>Order tracking</h3><p class="desc">Know exactly where your order is &mdash; from received to ready.</p></div>
        </div>
    </section>

    <section class="section">
        <span class="section-tag">Social proof</span>
        <h2>What customers are saying</h2>
        <asp:Label ID="lblRatingSummary" runat="server" CssClass="lede" />
        <asp:Panel ID="pnlTestimonials" runat="server">
            <div class="grid grid-3">
                <asp:Repeater ID="rptTestimonials" runat="server">
                    <ItemTemplate>
                        <div class="card reveal">
                            <div class="card-icon">&#11088;</div>
                            <p class="desc" style="font-style:italic;">&ldquo;<%# Eval("Comment") %>&rdquo;</p>
                            <p style="font-weight:700;margin:12px 0 0;font-size:13.5px;">
                                <%# Eval("ReviewerName") %> &middot; <%# Eval("Rating") %>/5
                            </p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </asp:Panel>
        <asp:Label ID="lblNoTestimonials" runat="server" CssClass="empty-state" Text="Be the first to leave a review after your order!" Visible="false" />
    </section>
</asp:Content>

<%-- Rendered inside the video zone in Site.Master, so the footer video also plays behind this section --%>
<asp:Content ContentPlaceHolderID="BottomContent" runat="server">
    <section class="section section-alt">
        <span class="section-tag">Don't miss out</span>
        <h2>Specials worth ordering for</h2>
        <p class="lede">A taste of what's usually on offer &mdash; check the Menu page for what's live today</p>
        <div class="grid grid-3">
            <div class="card reveal">
                <div class="card-icon">&#129508;</div>
                <h3>Combo deals</h3>
                <p class="desc">Pair a main with a drink and save versus ordering separately.</p>
            </div>
            <div class="card reveal">
                <div class="card-icon">&#127891;</div>
                <h3>Student specials</h3>
                <p class="desc">Everyday campus-friendly pricing on our most popular items.</p>
            </div>
            <div class="card reveal">
                <div class="card-icon">&#9728;</div>
                <h3>Daily feature</h3>
                <p class="desc">A rotating menu highlight &mdash; ask what's featured when you order.</p>
            </div>
        </div>
    </section>

</asp:Content>
