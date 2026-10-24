<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ItemDetails.aspx.cs" Inherits="Cafe101Website.ItemDetails" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Menu item details</asp:Content>



<asp:Content ContentPlaceHolderID="MainContent" runat="server">
<script type="text/javascript">
(function () {
  function setupReviewStars() {
    var list = document.querySelector('.star-choice');
    if (!list) return;
    var inputs = Array.prototype.slice.call(list.querySelectorAll('input[type="radio"]'));
    var labels = Array.prototype.slice.call(list.querySelectorAll('label'));
    function ratingForLabel(label) {
      var id = label.htmlFor || label.getAttribute('for');
      var input = id ? document.getElementById(id) : null;
      if (!input) {
        var parent = label.parentNode;
        input = parent && parent.querySelector ? parent.querySelector('input[type="radio"]') : null;
      }
      return input;
    }
    function paint() {
      var selected = 0;
      inputs.forEach(function (input) { if (input.checked) selected = parseInt(input.value, 10) || 0; });
      labels.forEach(function (label) {
        var input = ratingForLabel(label);
        var value = input ? parseInt(input.value, 10) || 0 : 0;
        label.classList.toggle('selected-star', value > 0 && value <= selected);
      });
    }
    inputs.forEach(function (input) { input.addEventListener('change', paint); });
    labels.forEach(function (label) { label.addEventListener('click', function () { window.setTimeout(paint, 0); }); });
    list.addEventListener('click', function () { window.setTimeout(paint, 0); });
    paint();
  }
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', setupReviewStars);
  else setupReviewStars();
})();
</script>


    <section class="section item-detail-section">
        <a href="Menu.aspx" class="back-link">&larr; Back to menu</a>
        <asp:Label ID="lblPageError" runat="server" CssClass="alert alert-danger" Visible="false" />
        <asp:Panel ID="pnlItem" runat="server" Visible="false">
            <div class="item-detail-layout">
                <div class="item-detail-photo"><asp:Image ID="imgItem" runat="server" AlternateText="Menu item" onerror="this.onerror=null;this.src='Content/Images/menu/placeholder.svg';" /></div>
                <div class="item-detail-info">
                    <span class="cat-tag"><asp:Label ID="lblCategory" runat="server" /></span>
                    <h1><asp:Label ID="lblName" runat="server" /></h1>
                    <div class="detail-price-rating"><strong>R<asp:Label ID="lblPrice" runat="server" /></strong><span class="stars"><asp:Literal ID="litStars" runat="server" /></span><span><asp:Label ID="lblAverage" runat="server" /></span><span class="review-count">(<asp:Label ID="lblReviewCount" runat="server" /> reviews)</span></div>
                    <p class="item-detail-description"><asp:Label ID="lblDescription" runat="server" /></p>
                    <asp:Label ID="lblAvailability" runat="server" CssClass="item-availability" />
                    <asp:HyperLink ID="lnkOrder" runat="server" NavigateUrl="~/Menu.aspx" CssClass="btn btn-primary">Order this item</asp:HyperLink> <a class="btn btn-primary" href="#write-review">Write a review</a>
                </div>
            </div>
            <section class="item-reviews-section" id="reviews">
                <div class="reviews-heading"><div><h2>Customer reviews</h2><p class="lede">Ratings and comments from customers who ordered this item.</p></div><span class="stars review-heading-stars"><asp:Literal ID="litReviewStars" runat="server" /></span></div>
                <asp:Repeater ID="rptReviews" runat="server">
                    <HeaderTemplate><div class="review-list"></HeaderTemplate>
                    <ItemTemplate><article class="review-card"><div class="review-card-top"><strong><%# Server.HtmlEncode(Convert.ToString(Eval("ReviewerName"))) %></strong><span class="stars"><%# RatingStars(Eval("Rating")) %></span><time><%# Convert.ToDateTime(Eval("ReviewDate")).ToString("dd MMM yyyy") %></time></div><p><%# Server.HtmlEncode(Convert.ToString(Eval("Comment"))) %></p></article></ItemTemplate>
                    <FooterTemplate></div></FooterTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlNoReviews" runat="server" CssClass="empty-state" Visible="false">No reviews yet. Be the first customer to share your experience after your order is complete.</asp:Panel>
            </section>
            <section class="write-review-card" id="write-review">
                <h2>Rate this item</h2>
                <p class="lede">You can review an item after it has been delivered or collected.</p>
                <asp:Panel ID="pnlReviewForm" runat="server" Visible="false">
                    <asp:Label ID="lblReviewError" runat="server" CssClass="alert alert-danger" Visible="false" />
                    <div class="field"><label for="ddlReviewOrder">Completed order</label><asp:DropDownList ID="ddlReviewOrder" runat="server" /></div>
                    <div class="field"><label>Choose a rating</label><asp:RadioButtonList ID="rblRating" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="star-choice"><asp:ListItem Text="★" Value="1" /><asp:ListItem Text="★" Value="2" /><asp:ListItem Text="★" Value="3" /><asp:ListItem Text="★" Value="4" /><asp:ListItem Text="★" Value="5" /></asp:RadioButtonList><span class="field-hint">1 = poor, 5 = excellent</span></div>
                    <div class="field"><label for="txtReviewComment">Comment (optional)</label><asp:TextBox ID="txtReviewComment" runat="server" TextMode="MultiLine" Rows="4" MaxLength="500" placeholder="What did you think of this item?" /></div>
                    <asp:Button ID="btnSubmitReview" runat="server" Text="Submit review" CssClass="btn btn-primary" OnClick="btnSubmitReview_Click" />
                </asp:Panel>
                <asp:Panel ID="pnlReviewSignIn" runat="server" Visible="false"><p>Please <a href="Login.aspx">log in as a customer</a> to review this item after completing an order.</p></asp:Panel>
                <asp:Panel ID="pnlReviewUnavailable" runat="server" Visible="false"><p class="field-hint">Once you have received or collected this item, you can leave a review here.</p></asp:Panel>
                <asp:Panel ID="pnlReviewThanks" runat="server" Visible="false" CssClass="alert alert-success">Thank you for reviewing this item!</asp:Panel>
            </section>
        </asp:Panel>
    </section>
</asp:Content>
