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
                    <asp:ListItem Text="Delivery (+R35.00 delivery fee, within 5 km of campus)" Value="Delivery" />
                </asp:DropDownList>
                <p class="delivery-range-hint">&#128205; We only deliver to addresses within a <strong>5 km radius of the campus</strong>.</p>
            </div>
            <asp:Panel ID="pnlDelivery" runat="server" Visible="false" CssClass="field">
                <label>Delivery address</label>
                <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" />
                <div class="delivery-range-note">
                    <strong>Delivery area:</strong> we currently deliver only to places within <strong>5 km of the campus</strong>.
                    Addresses further away can&rsquo;t be delivered to at the standard delivery fee &mdash; please choose
                    <em>Collect on campus</em> instead.
                </div>
                <label class="delivery-range-confirm">
                    <asp:CheckBox ID="chkWithinRadius" runat="server" />
                    I confirm my delivery address is within 5 km of the campus.
                </label>
            </asp:Panel>
            <div class="field">
                <label>Payment method</label>
                <div class="pay-fixed">Pay online now (PayFast)</div>
            </div>

            <div class="field card-box" id="cardBox">
                <label>Card details</label>
                <div id="cardErrors" class="field-error" style="display:none;margin-bottom:8px;"></div>

                <label for="cardName" class="sub-label">Name on card</label>
                <input type="text" id="cardName" autocomplete="cc-name" maxlength="60" placeholder="As shown on the card" />

                <label for="cardNumber" class="sub-label">Card number</label>
                <div class="card-number-wrap">
                    <input type="text" id="cardNumber" inputmode="numeric" autocomplete="cc-number" maxlength="23" placeholder="1234 5678 9012 3456" />
                    <span id="cardBrand" class="card-brand"></span>
                </div>

                <div style="display:flex;gap:12px;">
                    <div style="flex:1;">
                        <label for="cardExpiry" class="sub-label">Expiry date</label>
                        <input type="text" id="cardExpiry" inputmode="numeric" autocomplete="cc-exp" maxlength="5" placeholder="MM/YY" />
                    </div>
                    <div style="flex:1;">
                        <label for="cardCvv" class="sub-label">Security code (CVV)</label>
                        <input type="password" id="cardCvv" inputmode="numeric" autocomplete="cc-csc" maxlength="4" placeholder="123" />
                    </div>
                </div>

                <asp:HiddenField ID="hfCardVerified" runat="server" Value="0" />
                <asp:HiddenField ID="hfCardSummary" runat="server" />

                <p style="display:flex;align-items:center;gap:6px;font-size:12px;color:var(--sub);margin-top:8px;">
                    <svg viewBox="0 0 24 24" width="14" height="14" fill="currentColor"><path d="M12 1 4 4v6c0 5.2 3.4 9.9 8 11 4.6-1.1 8-5.8 8-11V4l-8-3Zm0 11h6c-.5 3.6-2.8 6.8-6 7.9V12H6V5.3l6-2.2v9.9Z"/></svg>
                    Your card is checked on this page only. We never send or store the full number, expiry or security code &mdash; the payment itself is completed securely on PayFast.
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
                OnClientClick="return cafeValidateCard() && confirm('Place this order now?');" />
        </div>
    </section>
    <style>
        .delivery-range-hint{font-size:12.5px;color:var(--sub);margin:8px 0 0;}
        .delivery-range-note{margin-top:10px;padding:10px 12px;border-left:3px solid var(--gold,#C49A52);background:var(--surface-hi,#221A15);border-radius:8px;font-size:13px;line-height:1.5;}
        .delivery-range-confirm{display:flex;align-items:flex-start;gap:8px;margin-top:10px;font-size:13.5px;font-weight:500;cursor:pointer;}
        .delivery-range-confirm input{margin-top:3px;}
        .pay-fixed{padding:12px 14px;border:1px solid var(--border,#3a2f26);border-radius:10px;font-weight:600;}
        .card-box .sub-label{display:block;font-size:13px;font-weight:500;margin:10px 0 4px;}
        .card-box input[type=text],.card-box input[type=password]{width:100%;box-sizing:border-box;}
        .card-number-wrap{position:relative;}
        .card-brand{position:absolute;right:12px;top:50%;transform:translateY(-50%);font-size:12px;font-weight:700;opacity:.85;}
        .card-box input.invalid{border-color:#e5484d !important;}
    </style>
    <script>
    (function () {
        function $(id) { return document.getElementById(id); }
        function digits(v) { return (v || '').replace(/\D/g, ''); }

        function brandOf(n) {
            if (/^4/.test(n)) return 'Visa';
            if (/^(5[1-5]|2(2[2-9][1-9]|2[3-9]\d|[3-6]\d\d|7[01]\d|720))/.test(n)) return 'Mastercard';
            if (/^3[47]/.test(n)) return 'Amex';
            if (/^3(0[0-5]|[68])/.test(n)) return 'Diners';
            return '';
        }
        function luhn(n) {
            var sum = 0, alt = false;
            for (var i = n.length - 1; i >= 0; i--) {
                var d = parseInt(n.charAt(i), 10);
                if (alt) { d *= 2; if (d > 9) d -= 9; }
                sum += d; alt = !alt;
            }
            return n.length > 0 && sum % 10 === 0;
        }

        document.addEventListener('DOMContentLoaded', function () {
            var num = $('cardNumber'), exp = $('cardExpiry'), cvv = $('cardCvv');
            if (!num) return;

            num.addEventListener('input', function () {
                var d = digits(this.value), b = brandOf(d);
                var max = b === 'Amex' ? 15 : (b === 'Diners' ? 14 : 16);
                d = d.slice(0, max);
                this.value = b === 'Amex'
                    ? d.replace(/^(\d{0,4})(\d{0,6})(\d{0,5}).*/, function (m, a, c, e) { return [a, c, e].filter(Boolean).join(' '); })
                    : d.replace(/(\d{4})(?=\d)/g, '$1 ');
                $('cardBrand').textContent = b;
                cvv.maxLength = b === 'Amex' ? 4 : 3;
            });
            exp.addEventListener('input', function () {
                var d = digits(this.value).slice(0, 4);
                if (d.length >= 3) d = d.slice(0, 2) + '/' + d.slice(2);
                this.value = d;
            });
            cvv.addEventListener('input', function () { this.value = digits(this.value).slice(0, 4); });
        });

        // Returns true only if every card field is valid. Card values are never posted to the server
        // (these inputs have no name attribute); only a "verified" flag and brand + last 4 digits are.
        window.cafeValidateCard = function () {
            var errs = [], num = $('cardNumber'), name = $('cardName'), exp = $('cardExpiry'), cvv = $('cardCvv');
            [num, name, exp, cvv].forEach(function (el) { el.classList.remove('invalid'); });

            var n = digits(num.value), brand = brandOf(n);
            var len = brand === 'Amex' ? 15 : (brand === 'Diners' ? 14 : 16);

            if (name.value.trim().length < 2) { errs.push('Enter the name on the card.'); name.classList.add('invalid'); }

            if (!brand) { errs.push('Card number must be a Visa, Mastercard, American Express or Diners Club card.'); num.classList.add('invalid'); }
            else if (n.length !== len) { errs.push('Card number must be ' + len + ' digits for ' + brand + '.'); num.classList.add('invalid'); }
            else if (!luhn(n)) { errs.push('Card number is not valid - please check it.'); num.classList.add('invalid'); }

            var m = /^(\d{2})\/(\d{2})$/.exec(exp.value);
            if (!m || +m[1] < 1 || +m[1] > 12) { errs.push('Expiry must be a valid month and year (MM/YY).'); exp.classList.add('invalid'); }
            else {
                var now = new Date(), year = 2000 + +m[2], month = +m[1];
                if (year < now.getFullYear() || (year === now.getFullYear() && month < now.getMonth() + 1)) {
                    errs.push('This card has expired.'); exp.classList.add('invalid');
                } else if (year > now.getFullYear() + 20) {
                    errs.push('Expiry year is too far in the future.'); exp.classList.add('invalid');
                }
            }

            var cvvLen = brand === 'Amex' ? 4 : 3;
            if (!/^\d+$/.test(cvv.value) || cvv.value.length !== cvvLen) {
                errs.push('Security code must be ' + cvvLen + ' digits.'); cvv.classList.add('invalid');
            }

            var box = $('cardErrors'), ok = errs.length === 0;
            box.style.display = ok ? 'none' : 'block';
            box.innerHTML = errs.join('<br/>');
            $('<%= hfCardVerified.ClientID %>').value = ok ? '1' : '0';
            $('<%= hfCardSummary.ClientID %>').value = ok ? brand + ' ending ' + n.slice(-4) : '';
            if (!ok) box.scrollIntoView({ behavior: 'smooth', block: 'center' });
            return ok;
        };
    })();
    </script>
<script>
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
