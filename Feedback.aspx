<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="Cafe101Website.Feedback" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Rate your order</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card">
            <asp:Panel ID="pnlForm" runat="server">
                <h2>Rate order #<asp:Label ID="lblOrderId" runat="server" /></h2>
                <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

                <div class="field">
                    <label>How was your experience?</label>
                    <asp:RadioButtonList ID="rblRating" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                        <asp:ListItem Text="1" Value="1" />
                        <asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" />
                        <asp:ListItem Text="4" Value="4" />
                        <asp:ListItem Text="5" Value="5" Selected="True" />
                    </asp:RadioButtonList>
                    <span style="font-size:12.5px;color:var(--sub);">1 = poor, 5 = excellent</span>
                </div>
                <div class="field">
                    <label>Comments (optional)</label>
                    <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" Rows="3"
                        title="Tell us what went well or what we can improve" MaxLength="500" />
                </div>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit feedback" CssClass="btn btn-primary btn-full" OnClick="btnSubmit_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlThanks" runat="server" Visible="false" CssClass="empty-state">
                <p>Thank you &mdash; your feedback helps us improve Caf&eacute;101.</p>
                <a class="btn btn-primary" href="Account/CustomerDashboard.aspx">Back to my orders</a>
            </asp:Panel>
        </div>
    </section>
</asp:Content>
