<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="Cafe101Website.Account.Reports" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Reports</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Business reports</h2>
            <div style="display:flex;gap:10px;flex-wrap:wrap;">
                <asp:Button ID="btnPending" runat="server" Text="Pending orders" CssClass="btn btn-primary" OnClick="btnPending_Click" CausesValidation="false" />
                <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
            </div>
        </div>

        <div style="display:flex;gap:12px;align-items:end;flex-wrap:wrap;max-width:1160px;margin:16px auto 4px;">
            <div class="field" style="margin:0;"><label>Time period</label>
                <asp:DropDownList ID="ddlPeriod" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Period_Changed">
                    <asp:ListItem Text="Today" Value="today" />
                    <asp:ListItem Text="Last 7 days" Value="7d" Selected="True" />
                    <asp:ListItem Text="Last 30 days" Value="30d" />
                    <asp:ListItem Text="Custom range" Value="custom" />
                </asp:DropDownList></div>
            <asp:Panel ID="pnlCustomRange" runat="server" Visible="false" style="display:flex;gap:12px;align-items:end;">
                <div class="field" style="margin:0;"><label>From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></div>
                <div class="field" style="margin:0;"><label>To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></div>
                <asp:Button ID="btnApplyRange" runat="server" Text="Apply" CssClass="btn btn-primary" OnClick="btnApplyRange_Click" />
            </asp:Panel>
        </div>
        <p class="lede" style="text-align:left;max-width:1160px;margin:0 auto 8px;font-size:13px;">
            Showing: <strong><asp:Label ID="lblPeriodNote" runat="server" /></strong>
            &mdash; all cancelled orders are excluded; paid and unpaid orders both count.
        </p>
    </section>

    <asp:Panel ID="pnlPending" runat="server" Visible="false">
        <section class="section" style="padding-top:8px;padding-bottom:0;">
            <div class="card" style="max-width:1160px;margin:0 auto;">
                <h3>Pending orders</h3>
                <p class="lede" style="text-align:left;margin-bottom:12px;">Orders still waiting for the kitchen (Pending or Preparing) &mdash; not limited to the time period above.</p>
                <div style="overflow-x:auto;">
                    <table>
                        <tr><th>Order #</th><th>Customer</th><th>Type</th><th>Channel</th><th>Status</th><th>Payment</th><th>Total</th><th>Placed</th><th>Waiting</th></tr>
                        <asp:Repeater ID="rptPending" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>#<%# Eval("OrderID") %></td>
                                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %></td>
                                    <td><%# Eval("OrderType") %></td>
                                    <td><%# Eval("Channel") %></td>
                                    <td><span style="font-weight:600;color:<%# StatusColor(Eval("Status")) %>;"><%# Eval("Status") %></span></td>
                                    <td><%# Eval("PaymentMethod") %> (<%# Eval("PaymentStatus") %>)</td>
                                    <td>R<%# Eval("TotalAmount","{0:0.00}") %></td>
                                    <td><%# Eval("Placed") %></td>
                                    <td><%# Waiting(Eval("MinutesAgo")) %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </div>
                <asp:Label ID="lblNoPending" runat="server" CssClass="empty-state" Text="No pending orders right now." Visible="false" />
            </div>
        </section>
    </asp:Panel>

    <section class="section" style="padding-top:16px;">
        <div class="grid grid-4">
            <div class="card"><h3>Revenue</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblRevenue" runat="server" /></div></div>
            <div class="card"><h3>Orders</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblOrderCount" runat="server" /></div></div>
            <div class="card"><h3>Average order value</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblAvgOrder" runat="server" /></div></div>
            <div class="card"><h3>Online vs in-person</h3>
                <div class="price" style="font-size:16px;"><asp:Label ID="lblOnlineVsInPerson" runat="server" /></div>
                <div style="font-size:12.5px;color:var(--sub);margin-top:4px;"><asp:Label ID="lblOnlineVsInPersonRevenue" runat="server" /></div>
            </div>
        </div>
    </section>

    <section class="section section-alt">
        <div class="grid grid-2">
            <div class="card">
                <h3>Sales trend</h3>
                <p class="lede" style="text-align:left;margin-bottom:16px;">Online vs in-person revenue over the period (incl. VAT)</p>
                <canvas id="salesTrendChart" height="220" aria-label="Sales trend chart" role="img"></canvas>
                <asp:Label ID="lblNoTrend" runat="server" CssClass="empty-state" Text="No orders in this period yet." Visible="false" />
                <p style="font-size:12.5px;color:var(--sub);margin:12px 0 0;"><asp:Label ID="lblTrendTotal" runat="server" /></p>
            </div>
            <div class="grid" style="grid-template-columns:1fr;gap:24px;">
                <div class="card">
                    <h3>Online vs in-person</h3>
                    <canvas id="channelPieChart" height="130" aria-label="Online versus in-person orders" role="img"></canvas>
                    <asp:Label ID="lblNoChannel" runat="server" CssClass="empty-state" Text="No orders in this period yet." Visible="false" />
                </div>
                <div class="card">
                    <h3>Revenue by category</h3>
                    <p class="lede" style="text-align:left;margin-bottom:8px;font-size:12.5px;">Item sales excluding VAT</p>
                    <canvas id="categoryPieChart" height="130" aria-label="Revenue by menu category" role="img"></canvas>
                    <asp:Label ID="lblNoCategory" runat="server" CssClass="empty-state" Text="No sales in this period yet." Visible="false" />
                </div>
                <div class="card">
                    <h3>Payment methods</h3>
                    <canvas id="paymentPieChart" height="130" aria-label="Payment method distribution" role="img"></canvas>
                    <asp:Label ID="lblNoPayment" runat="server" CssClass="empty-state" Text="No orders in this period yet." Visible="false" />
                </div>
            </div>
        </div>
    </section>

    <section class="section section-alt">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Delivery performance</h3>
        <div class="grid grid-4">
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Total deliveries</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblTotalDeliveries" runat="server" Text="0" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Completed</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblCompletedDeliveries" runat="server" Text="0" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Outstanding</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblOutstandingDeliveries" runat="server" Text="0" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Completion rate</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblDeliveryCompletionRate" runat="server" Text="0" />%</div></div>
        </div>
        <div class="grid grid-2" style="margin-top:16px;">
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Average time: order placed &rarr; delivered</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblAvgDeliveryTotal" runat="server" Text="&mdash;" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Average time on the road</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblAvgDeliveryRoad" runat="server" Text="&mdash;" /></div></div>
        </div>

        <h4 style="text-align:left;max-width:1160px;margin:22px auto 10px;">By delivery person</h4>
        <table style="max-width:1000px;">
            <tr><th>Delivery person</th><th>Delivered</th><th>Avg on the road</th><th>Avg order &rarr; door</th><th>Delivery rating</th></tr>
            <asp:Repeater ID="rptDrivers" runat="server">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("DriverName") %></td>
                        <td><%# Eval("Delivered") %></td>
                        <td><%# Mins(Eval("AvgOnRoadMinutes")) %></td>
                        <td><%# Mins(Eval("AvgTotalMinutes")) %></td>
                        <td><%# Rating(Eval("AvgRating"), Eval("RatingCount")) %></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblNoDrivers" runat="server" CssClass="empty-state" Visible="false"
            Text="No completed deliveries with a recorded delivery person in this period yet." />
        <p class="empty-state" style="font-size:12.5px;margin-top:12px;">
            Times start from the moment each status is recorded by the delivery person. Ratings are the
            customers' delivery ratings (1&ndash;5 stars) on the orders each person delivered.
        </p>
    </section>

    <section class="section">
        <div class="grid grid-2">
            <div>
                <h3 style="text-align:left;">Peak order hours</h3>
                <p class="lede" style="text-align:left;">When orders come in during the day</p>
                <div id="peakHoursChart">
                    <asp:Repeater ID="rptPeakHours" runat="server">
                        <ItemTemplate>
                            <div style="display:flex;align-items:center;gap:10px;margin-bottom:6px;">
                                <span style="width:52px;font-size:12.5px;color:var(--sub);"><%# Eval("HourLabel") %></span>
                                <div style="flex:1;background:var(--cream-dk);border-radius:4px;overflow:hidden;height:16px;">
                                    <div style='background:var(--gold);height:100%;width:<%# Eval("BarPercent") %>%;'></div>
                                </div>
                                <span style="width:28px;font-size:12.5px;text-align:right;"><%# Eval("OrderCount") %></span>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Label ID="lblNoPeakData" runat="server" CssClass="empty-state" Text="No orders in this period yet." Visible="false" />
            </div>
            <div>
                <h3 style="text-align:left;">Top sellers</h3>
                <p class="lede" style="text-align:left;">Best-performing menu items this period (revenue excl. VAT)</p>
                <table>
                    <tr><th>Item</th><th>Units sold</th><th>Revenue</th></tr>
                    <asp:Repeater ID="rptTopSellers" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("ItemName") %></td><td><%# Eval("Qty") %></td><td>R<%# Eval("Revenue","{0:0.00}") %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoTopSellers" runat="server" CssClass="empty-state" Text="No sales in this period yet." Visible="false" />
            </div>
        </div>
    </section>

    <section class="section">
        <div class="grid grid-2">
            <div>
                <h3 id="reviews" style="text-align:left;">Customer reviews</h3>
                <p class="lede" style="text-align:left;">Average rating: <strong><asp:Label ID="lblAvgRating" runat="server" /></strong>
                   from <asp:Label ID="lblReviewCount" runat="server" /> review(s) &mdash; service ratings and item reviews, all-time</p>
                <table>
                    <tr><th>About</th><th>Rating</th><th>Comment</th><th>Date</th></tr>
                    <asp:Repeater ID="rptFeedback" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Server.HtmlEncode(Convert.ToString(Eval("About"))) %></td><td><%# Eval("Rating") %>/5</td><td><%# Server.HtmlEncode(Convert.ToString(Eval("Comment"))) %></td><td><%# Eval("FeedbackDate") %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoFeedback" runat="server" CssClass="empty-state" Text="No customer reviews yet." Visible="false" />
            </div>
            <div>
                <h3 style="text-align:left;">Cancellation / refund report</h3>
                <p class="lede" style="text-align:left;">Total cancelled orders: <strong><asp:Label ID="lblCancelledCount" runat="server" /></strong> &mdash; all-time</p>
                <table>
                    <tr><th>Reason</th><th>Count</th><th>Refund value</th></tr>
                    <asp:Repeater ID="rptCancellations" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("Reason") %></td><td><%# Eval("Count") %></td><td>R<%# Eval("RefundValue","{0:0.00}") %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoCancellations" runat="server" CssClass="empty-state" Text="No cancellations recorded." Visible="false" />
            </div>
        </div>
    </section>

    <%-- Chart data (a complete <script> block) is written here by Reports.aspx.cs --%>
    <asp:Literal ID="litChartData" runat="server" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.4/dist/chart.umd.min.js"></script>
    <script>
        (function () {
            if (typeof Chart === 'undefined') return;

            // Reads the site's gold/cream tokens so the charts match the current theme.
            var styles = getComputedStyle(document.documentElement);
            var gold = styles.getPropertyValue('--gold').trim() || '#C49A52';
            var goldBright = styles.getPropertyValue('--gold-bright').trim() || '#E8C077';
            var brown = '#8A5A3B';
            var textColor = styles.getPropertyValue('--text').trim() || '#F2E9DC';
            var gridColor = styles.getPropertyValue('--border').trim() || '#3A2C20';
            var reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
            var animation = reduceMotion ? false : { duration: 600 };

            Chart.defaults.color = textColor;
            Chart.defaults.font.family = "'Inter','Segoe UI',Arial,sans-serif";

            function rand(v) { return 'R' + Number(v).toFixed(2); }

            if (window.cafe101TrendLabels && window.cafe101TrendLabels.length) {
                new Chart(document.getElementById('salesTrendChart'), {
                    type: 'line',
                    data: {
                        labels: window.cafe101TrendLabels,
                        datasets: [
                            {
                                label: 'Online', data: window.cafe101TrendOnline, borderColor: goldBright,
                                backgroundColor: 'rgba(232,192,119,.15)', fill: true, tension: .3, pointRadius: 3
                            },
                            {
                                label: 'In-person', data: window.cafe101TrendInPerson, borderColor: brown,
                                backgroundColor: 'rgba(138,90,59,.12)', fill: true, tension: .3, pointRadius: 3
                            },
                            {
                                label: 'Total', data: window.cafe101TrendTotal, borderColor: textColor,
                                borderDash: [6, 4], borderWidth: 1.5, fill: false, tension: .3, pointRadius: 0
                            }
                        ]
                    },
                    options: {
                        responsive: true, animation: animation,
                        interaction: { mode: 'index', intersect: false },
                        plugins: {
                            legend: { position: 'bottom' },
                            tooltip: { callbacks: { label: function (c) { return c.dataset.label + ': ' + rand(c.parsed.y); } } }
                        },
                        scales: {
                            y: { beginAtZero: true, ticks: { callback: function (v) { return 'R' + v; } }, grid: { color: gridColor } },
                            x: { grid: { display: false } }
                        }
                    }
                });
            }

            function doughnut(canvasId, labels, values, colors, money) {
                if (!labels || !labels.length) return;
                new Chart(document.getElementById(canvasId), {
                    type: 'doughnut',
                    data: { labels: labels, datasets: [{ data: values, backgroundColor: colors, borderWidth: 0 }] },
                    options: {
                        responsive: true, animation: animation,
                        plugins: {
                            legend: { position: 'bottom' },
                            tooltip: {
                                callbacks: {
                                    label: function (c) {
                                        return c.label + ': ' + (money ? rand(c.parsed) : c.parsed + ' order(s)');
                                    }
                                }
                            }
                        }
                    }
                });
            }

            doughnut('channelPieChart', window.cafe101ChannelLabels, window.cafe101ChannelValues, [goldBright, brown], false);
            doughnut('categoryPieChart', window.cafe101CategoryLabels, window.cafe101CategoryValues,
                [goldBright, gold, brown, '#B6A088', '#704024', '#DCB978'], true);
            doughnut('paymentPieChart', window.cafe101PaymentLabels, window.cafe101PaymentValues,
                [goldBright, gold, brown, '#B6A088'], false);
        })();
    </script>
</asp:Content>