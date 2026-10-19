<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="Cafe101Website.Account.Reports" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Reports</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Business reports</h2>
            <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
        </div>

        <div style="display:flex;gap:12px;align-items:end;flex-wrap:wrap;max-width:1160px;margin:16px auto;">
            <div class="field" style="margin:0;"><label>Time period</label>
                <asp:DropDownList ID="ddlPeriod" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Period_Changed">
                    <asp:ListItem Text="Today" Value="today" />
                    <asp:ListItem Text="Last 7 days" Value="7d" Selected="True" />
                    <asp:ListItem Text="Last 30 days" Value="30d" />
                    <asp:ListItem Text="Custom range" Value="custom" />
                </asp:DropDownList></div>
            <asp:Panel ID="pnlCustomRange" runat="server" Visible="false" style="display:flex;gap:12px;">
                <div class="field" style="margin:0;"><label>From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></div>
                <div class="field" style="margin:0;"><label>To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></div>
                <asp:Button ID="btnApplyRange" runat="server" Text="Apply" CssClass="btn btn-primary" OnClick="btnApplyRange_Click" />
            </asp:Panel>
        </div>
    </section>

    <section class="section" style="padding-top:0;">
        <div class="grid grid-4">
            <div class="card"><h3>Revenue</h3><div class="price" style="font-size:22px;">R<asp:Label ID="lblRevenue" runat="server" /></div></div>
            <div class="card"><h3>Orders</h3><div class="price" style="font-size:22px;"><asp:Label ID="lblOrderCount" runat="server" /></div></div>
            <div class="card"><h3>Average order value</h3><div class="price" style="font-size:22px;">R<asp:Label ID="lblAvgOrder" runat="server" /></div></div>
            <div class="card"><h3>Online vs in-person</h3><div class="price" style="font-size:16px;"><asp:Label ID="lblOnlineVsInPerson" runat="server" /></div></div>
        </div>
    </section>

    <section class="section section-alt">
        <div class="grid grid-2">
            <div class="card">
                <h3>Sales trend</h3>
                <p class="lede" style="text-align:left;margin-bottom:16px;">Online vs in-person revenue over the period</p>
                <canvas id="salesTrendChart" height="220" aria-label="Sales trend chart" role="img"></canvas>
                <asp:Label ID="lblNoTrend" runat="server" CssClass="empty-state" Text="No orders in this period yet." Visible="false" />
            </div>
            <div class="grid" style="grid-template-columns:1fr;gap:24px;">
                <div class="card">
                    <h3>Online vs in-person</h3>
                    <canvas id="channelPieChart" height="130" aria-label="Online versus in-person orders" role="img"></canvas>
                </div>
                <div class="card">
                    <h3>Revenue by category</h3>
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
                <div class="price" style="font-size:22px;"><asp:Label ID="lblTotalDeliveries" runat="server" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Completed</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblCompletedDeliveries" runat="server" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Outstanding</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblOutstandingDeliveries" runat="server" /></div></div>
            <div class="card"><h4 style="margin:0 0 6px;font-size:13px;color:var(--sub);">Completion rate</h4>
                <div class="price" style="font-size:22px;"><asp:Label ID="lblDeliveryCompletionRate" runat="server" />%</div></div>
        </div>
        <p class="empty-state" style="font-size:12.5px;margin-top:16px;">
            Average delivery time isn't shown here yet &mdash; we currently only store each order's latest
            status, not a full history of every status change, so there's no data to calculate a duration
            from. Logging a timestamp at each status change would let us add this in future.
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
                <p class="lede" style="text-align:left;">Best-performing menu items this period</p>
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
                <h3 style="text-align:left;">Customer feedback report</h3>
                <p class="lede" style="text-align:left;">Average rating: <strong><asp:Label ID="lblAvgRating" runat="server" /></strong>
                   from <asp:Label ID="lblReviewCount" runat="server" /> review(s) &mdash; all-time</p>
                <table>
                    <tr><th>Rating</th><th>Comment</th><th>Date</th></tr>
                    <asp:Repeater ID="rptFeedback" runat="server">
                        <ItemTemplate>
                            <tr><td><%# Eval("Rating") %>/5</td><td><%# Eval("Comment") %></td><td><%# Eval("FeedbackDate") %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
                <asp:Label ID="lblNoFeedback" runat="server" CssClass="empty-state" Text="No customer feedback yet." Visible="false" />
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

    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.4/dist/chart.umd.min.js"></script>
    <script>
        <asp:Literal ID="litChartData" runat="server" />

        (function () {
            // Reads the site's actual gold/cream tokens so the charts match
            // the current theme (dark by default, light if toggled) without
            // hardcoding colours that would clash in one mode or the other.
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

            if (window.cafe101TrendLabels && window.cafe101TrendLabels.length) {
                new Chart(document.getElementById('salesTrendChart'), {
                    type: 'line',
                    data: {
                        labels: window.cafe101TrendLabels,
                        datasets: [
                            { label: 'Online', data: window.cafe101TrendOnline, borderColor: goldBright,
                              backgroundColor: 'rgba(232,192,119,.15)', fill: true, tension: .35, pointRadius: 2 },
                            { label: 'In-person', data: window.cafe101TrendInPerson, borderColor: brown,
                              backgroundColor: 'rgba(138,90,59,.12)', fill: true, tension: .35, pointRadius: 2 }
                        ]
                    },
                    options: {
                        responsive: true, animation: animation,
                        plugins: { legend: { position: 'bottom' } },
                        scales: {
                            y: { beginAtZero: true, ticks: { callback: function (v) { return 'R' + v; } }, grid: { color: gridColor } },
                            x: { grid: { display: false } }
                        }
                    }
                });
            }

            if (window.cafe101ChannelLabels && window.cafe101ChannelLabels.length) {
                new Chart(document.getElementById('channelPieChart'), {
                    type: 'doughnut',
                    data: { labels: window.cafe101ChannelLabels, datasets: [{ data: window.cafe101ChannelValues, backgroundColor: [goldBright, brown] }] },
                    options: { responsive: true, animation: animation, plugins: { legend: { position: 'bottom' } } }
                });
            }

            if (window.cafe101CategoryLabels && window.cafe101CategoryLabels.length) {
                var palette = [goldBright, gold, brown, '#B6A088', '#704024', '#DCB978'];
                new Chart(document.getElementById('categoryPieChart'), {
                    type: 'doughnut',
                    data: { labels: window.cafe101CategoryLabels, datasets: [{ data: window.cafe101CategoryValues, backgroundColor: palette }] },
                    options: { responsive: true, animation: animation, plugins: { legend: { position: 'bottom' } } }
                });
            }

            if (window.cafe101PaymentLabels && window.cafe101PaymentLabels.length) {
                var payPalette = [goldBright, gold, brown, '#B6A088'];
                new Chart(document.getElementById('paymentPieChart'), {
                    type: 'doughnut',
                    data: { labels: window.cafe101PaymentLabels, datasets: [{ data: window.cafe101PaymentValues, backgroundColor: payPalette }] },
                    options: { responsive: true, animation: animation, plugins: { legend: { position: 'bottom' } } }
                });
            }
        })();
    </script>
</asp:Content>
