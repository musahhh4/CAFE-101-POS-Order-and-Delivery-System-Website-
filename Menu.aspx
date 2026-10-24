<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="Cafe101Website.Menu" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Menu</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <section class="section reveal" style="padding-bottom:0;">
        <h2>Our menu</h2>
        <p class="lede">Prices in South African Rand &middot; updated live from our kitchen</p>

        <div class="plan-banner">
            <span class="plan-icon">&#9200;</span>
            <div>
                <strong>Plan ahead &mdash; order for later</strong><br />
                <span class="plan-sub">Add your food to the cart, then pick a collection or delivery time at checkout &mdash; up to 7 days ahead (Mon&ndash;Fri).</span>
            </div>
        </div>

        <div class="cat-pills" id="catPills">
            <button type="button" class="cat-pill active" data-cat="">All</button>
            <asp:Repeater ID="rptCategoryPills" runat="server">
                <ItemTemplate>
                    <button type="button" class="cat-pill" data-cat='<%# Eval("Name") %>'><%# Eval("Name") %></button>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div style="max-width:420px;margin:0 auto 28px;">
            <input type="text" id="menuSearch" placeholder="Search the menu..."
                   style="width:100%;padding:11px 16px;border-radius:30px;border:1.5px solid var(--border);font-family:var(--font-body);font-size:14px;" />
        </div>

        <asp:Label ID="lblCartMsg" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;max-width:1160px;margin:0 auto 16px;" />
    </section>

    <section class="section" style="padding-top:0;">
        <asp:Repeater ID="rptMenu" runat="server" OnItemCommand="rptMenu_ItemCommand">
            <HeaderTemplate><div class="grid grid-3" id="menuGrid"></HeaderTemplate>
            <ItemTemplate>
                <div class="card reveal menu-item" data-cat='<%# Eval("Category") %>' data-name='<%# Eval("Name").ToString().ToLower() %>'>
                    <a class="item-detail-link" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>' aria-label='<%# "View details and reviews for " + Eval("Name") %>'>
                        <div class="card-photo">
                            <img loading="lazy" src='<%# Cafe101Website.Code.DatabaseHelper.ResolveItemPhoto(Eval("Name").ToString(), Eval("ImagePath").ToString()) ?? ("Content/Images/menu/" + Eval("ImagePath")) %>'
                                 alt='<%# Eval("Name") %>' onerror="this.onerror=null;this.src='Content/Images/menu/placeholder.svg';" />
                            <%# Container.ItemIndex < 3 ? "<span class='pop-tag'>Popular</span>" : "" %>
                        </div>
                    </a>
                    <span class="cat-tag"><%# Eval("Category") %></span>
                    <h3><a class="item-title-link" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>'><%# Eval("Name") %></a></h3>
                    <p class="desc"><%# Eval("Description") %></p>
                    <div class="price-rating-row"><div class="price">R<%# Eval("Price", "{0:0.00}") %></div><a class="item-rating" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>' aria-label="View item rating and reviews"><span class="stars"><%# RatingStars(Eval("AvgRating")) %></span> <span><%# Convert.ToDecimal(Eval("AvgRating")).ToString("0.0") %></span> <small>(<%# Eval("ReviewCount") %>)</small></a></div>
                    <a class="item-details-cta" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>'>Details &amp; reviews</a>
                    <%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "" : "<div class='badge badge-cancelled' style='margin-top:8px;'>Currently unavailable</div>" %>
                    <%# (bool)Eval("LowStock") && (bool)Eval("IsAvailable") ? "<div class='badge badge-lowstock' style='margin-top:8px;'>Only a few left</div>" : "" %>
                    <asp:LinkButton runat="server" CssClass="btn btn-primary btn-full" style="margin-top:12px;"
                        CommandName="AddToCart" CommandArgument='<%# Eval("ItemID") + "|" + Eval("Name") %>'
                        Enabled='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 %>'
                        ToolTip='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "Add one " + Eval("Name") + " to your cart" : "This item is currently out of stock" %>'
                        Text='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "Add to cart" : "Unavailable" %>' />
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
        <div id="menuEmptyState" class="empty-state" style="display:none;">No items match your search.</div>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No items match your search." Visible="false" />
    </section>

    <script>
// Client-side category + search filtering &mdash; instant, no postback.
// Add-to-cart still posts back, since that's a real data write.
(function() {
    var pills = document.querySelectorAll('#catPills .cat-pill');
    var search = document.getElementById('menuSearch');
    var items = document.querySelectorAll('.menu-item');
    var empty = document.getElementById('menuEmptyState');
    var activeCat = '';

    function applyFilter() {
        var term = (search.value || '').toLowerCase();
        var visible = 0;
        items.forEach(function(el) {
            var matchCat = !activeCat || el.getAttribute('data-cat') === activeCat;
            var matchTerm = !term || el.getAttribute('data-name').indexOf(term) !== -1;
            var show = matchCat && matchTerm;
            el.style.display = show ? '' : 'none';
            if (show) visible++;
        });
        empty.style.display = visible === 0 ? 'block' : 'none';
    }

    pills.forEach(function(p) {
        p.addEventListener('click', function() {
            pills.forEach(function(x) { x.classList.remove('active'); });
            p.classList.add('active');
            activeCat = p.getAttribute('data-cat');
            applyFilter();
        });
    });
    search.addEventListener('input', applyFilter);
        })();
    </script>

</asp:Content>
