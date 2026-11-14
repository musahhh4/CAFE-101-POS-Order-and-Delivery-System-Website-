<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Cafe101Website.Contact" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Contact</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <h2>Get in touch</h2>
        <div class="grid grid-2" style="max-width:900px;margin:0 auto;">
            <div class="card">
                <h3>Contact details</h3>
                <p class="desc">Email: cafe101@wst.com<br/>Phone: 031 123 4567<br/>UKZN Westville Campus, Durban</p>
                <h3 style="margin-top:20px;">Hours</h3>
                <p class="desc">Monday&ndash;Friday: 07:00&ndash;17:00<br/>Weekends: Closed</p>
                <div class="map-embed" style="margin-top:18px;">
                    <iframe src="https://www.google.com/maps?q=UKZN+Westville+Campus,+Durban&output=embed" loading="lazy" title="Caf&eacute;101 location map"></iframe>
                </div>
                <a class="btn btn-outline" style="color:var(--text);border-color:var(--border);margin-top:12px;display:inline-block;"
                   href="https://www.google.com/maps/dir/?api=1&destination=UKZN+Westville+Campus,+Durban" target="_blank" rel="noopener">Get directions &rarr;</a>
            </div>
            <div class="card">
                <asp:Label ID="lblSent" runat="server" CssClass="alert alert-success" Visible="false" Text="Thanks &mdash; we've received your message and passed it to our manager. We'll reply by email." style="display:block;" />
                <asp:Label ID="lblFail" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />
                <div class="field"><label>Name</label><asp:TextBox ID="txtName" runat="server" MaxLength="80" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" CssClass="field-error" Text="Required" Display="Dynamic" /></div>
                <div class="field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Text="Required" Display="Dynamic" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Display="Dynamic"
                        ValidationExpression="^[^@\s&lt;&gt;&quot;']+@[^@\s&lt;&gt;&quot;']+\.[^@\s&lt;&gt;&quot;']+$" Text="Please enter a valid email address" /></div>
                <div class="field"><label>Message</label><asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="4" MaxLength="750" placeholder="How can we help? (up to 750 characters)" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMessage" CssClass="field-error" Text="Required" Display="Dynamic" /></div>
                <asp:Button ID="btnSend" runat="server" Text="Send message" CssClass="btn btn-primary btn-full" OnClick="btnSend_Click" />
            </div>
        </div>
    </section>
</asp:Content>
