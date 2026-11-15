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
        <%= WelcomeBanner %>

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
        <asp:Repeater ID="rptMenu" runat="server">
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
                    <div class="price-rating-row"><div class="price"><%# PriceHtml(Eval("Price")) %></div><a class="item-rating" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>' aria-label="View item rating and reviews"><span class="stars"><%# RatingStars(Eval("AvgRating")) %></span> <span><%# Convert.ToDecimal(Eval("AvgRating")).ToString("0.0") %></span> <small>(<%# Eval("ReviewCount") %>)</small></a></div>
                    <a class="item-details-cta" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") %>'>Details &amp; reviews</a>
                    <%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0
                        ? "<div class='badge badge-available stock-status' style='margin-top:8px;'>Available</div>"
                        : "<div class='badge badge-cancelled stock-status' style='margin-top:8px;'>Currently unavailable</div>" %>
                    <%# (bool)Eval("LowStock") && (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "<div class='badge badge-lowstock' style='margin-top:8px;'>Only a few left</div>" : "" %>
                    <%-- Add / update / remove happens in the page via CartApi.ashx - no reload. --%>
                    <div class="cart-ctl" data-id='<%# Eval("ItemID") %>' data-qty='<%# CartQty(Convert.ToInt32(Eval("ItemID"))) %>'
                         data-stock='<%# Eval("StockQty") %>' data-avail='<%# (bool)Eval("IsAvailable") && (int)Eval("StockQty") > 0 ? "1" : "0" %>'
                         data-name='<%# Server.HtmlEncode(Eval("Name").ToString()) %>'></div>
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
        <div id="menuEmptyState" class="empty-state" style="display:none;">No items match your search.</div>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No items match your search." Visible="false" />
    </section>

    <script>
        // ---- Cart controls: each product card shows "Add to cart"; once the item is in the
        // cart it becomes a quantity box with "Update cart" and "Remove". Saved instantly via
        // CartApi.ashx (no page reload), and the header cart badge updates on every change.
        (function () {
            var badge = document.getElementById('lblCartCount');

            function setBadge(count) {
                if (!badge) return;
                badge.textContent = count;
                badge.style.display = count > 0 ? 'inline-block' : 'none';
            }

            function call(itemId, qty) {
                var body = new URLSearchParams({ action: 'set', itemId: itemId, qty: qty });
                return fetch('CartApi.ashx', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'X-Requested-With': 'XMLHttpRequest', 'Content-Type': 'application/x-www-form-urlencoded' },
                    body: body.toString()
                }).then(function (r) { return r.json(); });
            }

            function el(tag, cls, text) {
                var e = document.createElement(tag);
                if (cls) e.className = cls;
                if (text) e.textContent = text;
                return e;
            }

            function render(box) {
                var stock = parseInt(box.dataset.stock, 10) || 0;
                var qty = parseInt(box.dataset.qty, 10) || 0;
                box.innerHTML = '';

                if (box.dataset.avail !== '1') {
                    var na = el('button', 'btn btn-primary btn-full', 'Unavailable');
                    na.type = 'button'; na.disabled = true;
                    box.appendChild(na);
                    return;
                }
                if (qty === 0) {
                    var add = el('button', 'btn btn-primary btn-full', 'Add to cart');
                    add.type = 'button';
                    add.onclick = function () { send(box, 1, true); };
                    box.appendChild(add);
                    return;
                }

                var label = el('div', 'in-cart-label', '\u2713 In your cart');
                var row = el('div', 'qty-row');
                var minus = el('button', 'qty-btn', '\u2212'); minus.type = 'button'; minus.setAttribute('aria-label', 'Decrease quantity');
                var input = el('input', 'qty-input'); input.type = 'number'; input.min = 1; input.max = Math.max(1, Math.min(99, stock)); input.value = qty;
                input.setAttribute('aria-label', 'Quantity');
                var plus = el('button', 'qty-btn', '+'); plus.type = 'button'; plus.setAttribute('aria-label', 'Increase quantity');
                row.appendChild(minus); row.appendChild(input); row.appendChild(plus);

                var actions = el('div', 'ctl-actions');
                var upd = el('button', 'btn btn-primary', 'Update cart'); upd.type = 'button'; upd.disabled = true;
                var rem = el('button', 'btn btn-remove', 'Remove'); rem.type = 'button';
                actions.appendChild(upd); actions.appendChild(rem);

                function current() {
                    var v = parseInt(input.value, 10);
                    return isNaN(v) ? qty : Math.max(1, Math.min(v, parseInt(input.max, 10)));
                }
                function sync() { upd.disabled = current() === qty; }
                minus.onclick = function () { input.value = Math.max(1, current() - 1); sync(); };
                plus.onclick = function () { input.value = Math.min(parseInt(input.max, 10), current() + 1); sync(); };
                input.oninput = sync;
                upd.onclick = function () { send(box, current(), false); };
                rem.onclick = function () { send(box, 0, false); };

                box.appendChild(label); box.appendChild(row); box.appendChild(actions);
            }

            function send(box, qty, isFirstAdd) {
                box.querySelectorAll('button').forEach(function (b) { b.disabled = true; });
                call(box.dataset.id, qty).then(function (res) {
                    if (res.login) {
                        window.location.href = 'Login.aspx?returnUrl=' + encodeURIComponent(location.pathname + location.search);
                        return;
                    }
                    if (typeof res.count === 'number') setBadge(res.count);
                    if (res.ok) {
                        box.dataset.qty = res.qty;
                        showToast(res.qty === 0 ? '\uD83D\uDDD1\uFE0F' : '\uD83D\uDED2',
                            res.qty === 0 ? 'Removed from cart' : (isFirstAdd ? 'Added to cart' : 'Cart updated'),
                            box.dataset.name);
                        if (res.message && res.message.indexOf('Only') === 0) showToast('\u26A0\uFE0F', 'Stock limit', res.message);
                    } else {
                        if (res.itemId && res.qty === 0) {
                            box.dataset.qty = 0; box.dataset.avail = '0';
                            // Item just sold out: flip the card's status badge too
                            var card = box.closest('.menu-item');
                            var st = card && card.querySelector('.stock-status');
                            if (st) { st.className = 'badge badge-cancelled stock-status'; st.textContent = 'Currently unavailable'; }
                            var low = card && card.querySelector('.badge-lowstock');
                            if (low) low.style.display = 'none';
                        }
                        showToast('\u26A0\uFE0F', 'Cart', res.message || 'Could not update your cart.');
                    }
                    render(box);
                }).catch(function () {
                    showToast('\u26A0\uFE0F', 'Connection problem', 'Please check your connection and try again.');
                    render(box);
                });
            }

            document.querySelectorAll('.cart-ctl').forEach(render);
        })();

        // Client-side category + search filtering &mdash; instant, no postback.
        // (Cart add / update / remove is the block above.)
        (function () {
            var pills = document.querySelectorAll('#catPills .cat-pill');
            var search = document.getElementById('menuSearch');
            var items = document.querySelectorAll('.menu-item');
            var empty = document.getElementById('menuEmptyState');
            var activeCat = '';

            function applyFilter() {
                var term = (search.value || '').toLowerCase();
                var visible = 0;
                items.forEach(function (el) {
                    var matchCat = !activeCat || el.getAttribute('data-cat') === activeCat;
                    var matchTerm = !term || el.getAttribute('data-name').indexOf(term) !== -1;
                    var show = matchCat && matchTerm;
                    el.style.display = show ? '' : 'none';
                    if (show) visible++;
                });
                empty.style.display = visible === 0 ? 'block' : 'none';
            }

            pills.forEach(function (p) {
                p.addEventListener('click', function () {
                    pills.forEach(function (x) { x.classList.remove('active'); });
                    p.classList.add('active');
                    activeCat = p.getAttribute('data-cat');
                    applyFilter();
                });
            });
            search.addEventListener('input', applyFilter);
        })();
    </script>

</asp:Content>
