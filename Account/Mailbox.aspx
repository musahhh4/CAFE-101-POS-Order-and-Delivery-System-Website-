<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Mailbox.aspx.cs" Inherits="Cafe101Website.Account.Mailbox" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Mailbox</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:900px;margin:0 auto;">
            <div>
                <h2 style="margin:0;">Mailbox</h2>
                <span class="mail-time"><asp:Label ID="lblUnread" runat="server" /></span>
            </div>
            <div style="display:flex;gap:10px;flex-wrap:wrap;align-items:center;">
                <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_Changed">
                    <asp:ListItem Text="All messages" Value="" />
                    <asp:ListItem Text="Scheduled orders" Value="Scheduled order" />
                    <asp:ListItem Text="Customer messages" Value="Contact" />
                    <asp:ListItem Text="Reviews" Value="Review" />
                </asp:DropDownList>
                <asp:Button ID="btnMarkAll" runat="server" Text="Mark all as read" CssClass="btn btn-outline" OnClick="btnMarkAll_Click" />
            </div>
        </div>
    </section>

    <section class="section" style="padding-top:20px;">
        <div style="max-width:900px;margin:0 auto;">
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />
            <asp:Repeater ID="rptMail" runat="server" OnItemCommand="rptMail_ItemCommand">
                <ItemTemplate>
                    <div class='mail-item<%# (bool)Eval("IsRead") ? "" : " unread" %>'>
                        <div class="mail-head">
                            <div>
                                <span class="mail-tag"><%# Eval("Category") %></span>
                                <span class="mail-subject"><%# Server.HtmlEncode(Eval("Subject").ToString()) %></span>
                            </div>
                            <span class="mail-time"><%# Eval("CreatedText") %></span>
                        </div>
                        <div class="mail-body"><%# Server.HtmlEncode(Eval("Body").ToString()) %></div>
                        <div class="mail-actions">
                            <asp:HyperLink runat="server" NavigateUrl='<%# (Eval("RelatedUrl") is DBNull) ? "" : Eval("RelatedUrl").ToString() %>'
                                Visible='<%# !(Eval("RelatedUrl") is DBNull) %>'>Open</asp:HyperLink>
                            <asp:LinkButton runat="server" CommandName="Read" CommandArgument='<%# Eval("MessageID") %>'
                                Visible='<%# !(bool)Eval("IsRead") %>'>Mark as read</asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-state">
                <p>Your mailbox is empty. Customer messages, scheduled orders and reviews will appear here.</p>
            </asp:Panel>
        </div>
    </section>
</asp:Content>
