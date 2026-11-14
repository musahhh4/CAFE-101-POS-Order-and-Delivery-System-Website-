<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="Cafe101Website.Checkout" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Checkout</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card" style="max-width:520px;">
            <h2>Checkout</h2>
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

            <div class="field">
                <label>When do you want it?</label>
                <asp:RadioButtonList ID="rblWhen" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblWhen_Changed"
                    RepeatLayout="Flow" CssClass="when-choice">
                    <asp:ListItem Value="ASAP" Selected="True" Text="As soon as possible" />
                    <asp:ListItem Value="Later" Text="Schedule for later" />
                </asp:RadioButtonList>
            </div>
            <asp:Panel ID="pnlSchedule" runat="server" Visible="false" CssClass="field schedule-box">
                <label>Date</label>
                <asp:TextBox ID="txtScheduleDate" runat="server" TextMode="Date" />
                <label style="margin-top:10px;">Time</label>
                <asp:DropDownList ID="ddlScheduleTime" runat="server" />
                <p style="font-size:12.5px;color:var(--sub);margin-top:8px;">
                    We're open Monday&ndash;Friday, 07:00&ndash;17:00. Choose a time at least 45 minutes from now, up to 7 days ahead.
                </p>
            </asp:Panel>

            <div class="field">
                <label>Full name</label>
                <asp:TextBox ID="txtName" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" CssClass="field-error" Text="Name is required" Display="Dynamic" />
            </div>
            <div class="field">
                <label>Contact number</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="input" MaxLength="10" />
                            <asp:RegularExpressionValidator ID="revCheckoutPhone" runat="server"
    ControlToValidate="txtPhone"
    ValidationExpression="^0\d{9}$"
    ErrorMessage="Phone must be 10 digits and start with 0."
    CssClass="field-error" Display="Dynamic" />
<asp:RequiredFieldValidator runat="server"
    ControlToValidate="txtPhone"
    Text="Contact number is required"
    CssClass="field-error" Display="Dynamic" />
                
            </div>
            <div class="field">
                <label>Fulfilment</label>
                <asp:DropDownList ID="ddlFulfilment" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFulfilment_Changed">
                    <asp:ListItem Text="Collect on campus" Value="Takeaway" />
                    <asp:ListItem Text="Delivery (+R35.00 delivery fee)" Value="Delivery" />
                </asp:DropDownList>
            </div>
            <asp:Panel ID="pnlDelivery" runat="server" Visible="false" CssClass="field">
                <label>Delivery address</label>
                <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" />
            </asp:Panel>
            <div class="field">
                <label>Payment method</label>
                <asp:DropDownList ID="ddlPayment" runat="server">
                    <asp:ListItem Text="Cash on collection" Value="Cash" />
                    <asp:ListItem Text="Card on collection" Value="Card" />
                    <asp:ListItem Text="Pay online now (PayFast)" Value="Online Payment" />
                </asp:DropDownList>
                <p style="display:flex;align-items:center;gap:6px;font-size:12px;color:var(--sub);margin-top:8px;">
                    <svg viewBox="0 0 24 24" width="14" height="14" fill="currentColor"><path d="M12 1 4 4v6c0 5.2 3.4 9.9 8 11 4.6-1.1 8-5.8 8-11V4l-8-3Zm0 11h6c-.5 3.6-2.8 6.8-6 7.9V12H6V5.3l6-2.2v9.9Z"/></svg>
                    We never see or store your card details &mdash; online payments are processed securely by PayFast.
                </p>
            </div>
            <div class="field">
                <label>Special instructions (optional)</label>
                <asp:TextBox ID="txtSpecial" runat="server" TextMode="MultiLine" Rows="2" placeholder="e.g. no onions, extra napkins" MaxLength="500" />
            </div>

            <%= WelcomeBanner %>
            <table style="margin-bottom:16px;">
                <tr><th>Item</th><th>Qty</th><th>Subtotal</th></tr>
                <asp:Repeater ID="rptSummary" runat="server">
                    <ItemTemplate>
                        <tr><td><%# Eval("Name") %></td><td><%# Eval("Quantity") %></td><td>R<%# Eval("Subtotal","{0:0.00}") %></td></tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
            <div style="text-align:right;margin-bottom:16px;">
               <div>Items: R<asp:Label ID="lblItemsTotal" runat="server" /></div>
               <div id="divFee" runat="server">Delivery fee: <asp:Label ID="lblFee" runat="server" /></div>
               <strong>Total: R<asp:Label ID="lblTotal" runat="server" /></strong><br/>
               <span style="font-size:13px;font-weight:600;color:var(--success);"><%= SavingsText %></span><br/>
               <small>All prices include VAT</small>
            </div>

            <asp:Button ID="btnPlaceOrder" runat="server" Text="Place order" CssClass="btn btn-primary btn-full" OnClick="btnPlaceOrder_Click"
                ToolTip="Submit your order for preparation &mdash; you can still cancel from My Orders before we start preparing it"
                OnClientClick="return confirm('Place this order now?');" />
        </div>
    </section><script>
  document.addEventListener('DOMContentLoaded', function () {
    var phone = document.getElementById('<%= txtPhone.ClientID %>');
      if (!phone) return;

      phone.addEventListener('input', function () {
          var v = this.value.replace(/\D/g, '');  // digits only
          v = v.replace(/^[1-9]+/, '');           // first digit must be 0
          this.value = v.slice(0, 10);            // max 10 digits
      });
  });
    </script>
</asp:Content>
