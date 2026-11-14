<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderReview.aspx.cs" Inherits="Cafe101Website.OrderReview" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Review your order</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="max-width:1000px;margin:0 auto;">
        <a href="Account/CustomerDashboard.aspx" class="back-link">&larr; Back to my orders</a>
        <h1>Rate order #<asp:Label ID="lblOrderId" runat="server" /></h1>
        <p class="lede">Tell us how our service was, then review the items you received.</p>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger" Visible="false" />

        <%-- SERVICE RATING: the whole experience, not just the food --%>
        <asp:Panel ID="pnlService" runat="server" Visible="false" CssClass="card service-rating-card">
            <h2>How was our service?</h2>
            <p class="desc">Rate your overall experience &mdash; friendliness, speed, order accuracy<asp:Literal ID="litDeliveryHint" runat="server" />.</p>
            <div class="star-rating" role="radiogroup" aria-label="Service rating out of 5">
                <input type="radio" id="svc5" name="svcRating" value="5" /><label for="svc5" title="Excellent">&#9733;</label>
                <input type="radio" id="svc4" name="svcRating" value="4" /><label for="svc4" title="Good">&#9733;</label>
                <input type="radio" id="svc3" name="svcRating" value="3" /><label for="svc3" title="Okay">&#9733;</label>
                <input type="radio" id="svc2" name="svcRating" value="2" /><label for="svc2" title="Poor">&#9733;</label>
                <input type="radio" id="svc1" name="svcRating" value="1" /><label for="svc1" title="Very poor">&#9733;</label>
            </div>
            <div id="svcHint" style="font-size:12.5px;color:var(--sub);margin:4px 0 12px;">Tap a star: 1 = very poor, 5 = excellent</div>
            <%-- Delivery orders only: rate the delivery itself (punctuality, care, courtesy) --%>
            <asp:Panel ID="pnlDeliveryStars" runat="server" Visible="false" style="margin:6px 0 4px;">
                <h3 style="margin:14px 0 4px;">How was the delivery?</h3>
                <p class="desc">Rate the delivery itself &mdash; was it on time, and was your order handled with care?</p>
                <div class="star-rating" id="dlvGroup" role="radiogroup" aria-label="Delivery rating out of 5">
                    <input type="radio" id="dlv5" name="dlvRating" value="5" /><label for="dlv5" title="Excellent">&#9733;</label>
                    <input type="radio" id="dlv4" name="dlvRating" value="4" /><label for="dlv4" title="Good">&#9733;</label>
                    <input type="radio" id="dlv3" name="dlvRating" value="3" /><label for="dlv3" title="Okay">&#9733;</label>
                    <input type="radio" id="dlv2" name="dlvRating" value="2" /><label for="dlv2" title="Poor">&#9733;</label>
                    <input type="radio" id="dlv1" name="dlvRating" value="1" /><label for="dlv1" title="Very poor">&#9733;</label>
                </div>
                <div id="dlvHint" style="font-size:12.5px;color:var(--sub);margin:4px 0 12px;">Tap a star: 1 = very poor, 5 = excellent</div>
            </asp:Panel>
            <asp:TextBox ID="txtServiceComment" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500"
                placeholder="Anything to add about the service? (optional)" style="width:100%;margin-bottom:12px;" />
            <asp:Button ID="btnServiceRating" runat="server" Text="Submit my rating" CssClass="btn btn-primary"
                OnClick="btnServiceRating_Click"
                OnClientClick="var ok = true; if (!document.querySelector('input[name=svcRating]:checked')) { var h=document.getElementById('svcHint'); h.textContent='Please choose a star rating for our service.'; h.style.color='var(--danger)'; ok = false; } if (document.getElementById('dlvGroup') && !document.querySelector('input[name=dlvRating]:checked')) { var d=document.getElementById('dlvHint'); d.textContent='Please choose a star rating for the delivery.'; d.style.color='var(--danger)'; ok = false; } return ok;" />
        </asp:Panel>
        <asp:Panel ID="pnlServiceDone" runat="server" Visible="false" CssClass="alert alert-success" style="display:block;margin-bottom:22px;">
            &#10003; Thank you for your rating! <asp:Literal ID="litServiceStars" runat="server" />
        </asp:Panel>

        <h2 style="margin:26px 0 6px;">Rate the items</h2>
        <p class="lede" style="margin-bottom:14px;">Choose an item to rate it and read comments from other customers.</p>
        <asp:Repeater ID="rptItems" runat="server">
            <HeaderTemplate><div class="grid grid-3"></HeaderTemplate>
            <ItemTemplate>
                <article class="card reviewable-item-card">
                    <div class="card-photo"><img loading="lazy" src='<%# Cafe101Website.Code.DatabaseHelper.ResolveItemPhoto(Convert.ToString(Eval("Name")), Convert.ToString(Eval("ImagePath"))) ?? ("Content/Images/menu/" + Eval("ImagePath")) %>' alt='<%# Eval("Name") %>' onerror="this.onerror=null;this.src='Content/Images/menu/placeholder.svg';" /></div>
                    <h3><%# Eval("Name") %></h3>
                    <p class="desc"><%# Eval("Description") %></p>
                    <a class="btn btn-primary btn-full" href='<%# "ItemDetails.aspx?id=" + Eval("ItemID") + "&order=" + Request.QueryString["id"] + "#reviews" %>'>Rate and review</a>
                </article>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
        <asp:Panel ID="pnlNoItems" runat="server" CssClass="empty-state" Visible="false">You've reviewed all the items in this order &mdash; thank you!</asp:Panel>
    </section>
</asp:Content>
