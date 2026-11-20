<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Cafe101Website.Login" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Login</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card" style="max-width:480px;">
            <div class="auth-tabs">
                <button type="button" class="auth-tab active" id="tabLogin" onclick="showAuthTab('login')">Login</button>
                <button type="button" class="auth-tab" id="tabSignup" onclick="showAuthTab('signup')">Sign Up</button>
            </div>

            <!-- LOGIN PANEL -->
            <div id="panelLogin">
                <h2>Welcome back</h2>
                <p class="lede" style="margin-bottom:20px;">Sign in to continue your Caf&eacute;101 journey</p>
                <asp:Label ID="lblLoginError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />
                <asp:Label ID="lblRegisteredSuccess" runat="server" CssClass="alert alert-success" Visible="false" style="display:block;"
                    Text="Your account has been created! Sign in to see your welcome discount on everything - it lasts 2 days." />
                <div class="field">
                    <label>Email address</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="Enter your email" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Text="Email is required" Display="Dynamic" ValidationGroup="Login" />
                </div>
                <div class="field">
                    <label>Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter your password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" CssClass="field-error" Text="Password is required" Display="Dynamic" ValidationGroup="Login" />
                </div>
                <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn btn-primary btn-full" OnClick="btnLogin_Click" ValidationGroup="Login" />
                <p style="text-align:center;margin-top:14px;font-size:13.5px;"><a href="ForgotPassword.aspx">Forgot your password?</a></p>
            </div>

            <!-- SIGN UP PANEL -->
            <div id="panelSignup" style="display:none;">
                <h2>Join Caf&eacute;101</h2>
                <p class="lede" style="margin-bottom:20px;">Create your account and start ordering ahead</p>
                <asp:Label ID="lblRegError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

                <div class="grid grid-2" style="gap:12px;">
                    <div class="field"><label>First name</label>
                        <asp:TextBox ID="txtFirst" runat="server" MaxLength="50" onkeypress="return lettersOnly(event)" oninput="cleanName(this)" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Display="Dynamic" ValidationGroup="Signup"
   ValidationExpression="^[A-Za-zÀ-ÿ]+$" Text="Letters only" />
                    </div>
                    <div class="field"><label>Last name</label>
                        <asp:TextBox ID="txtLast" runat="server" MaxLength="50" onkeypress="return lettersOnly(event)" oninput="cleanName(this)" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" /></div>
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Display="Dynamic" ValidationGroup="Signup"
    ValidationExpression="^[A-Za-zÀ-ÿ]+$" Text="Letters only" />
                    </div>
                <div class="field"><label>Email address</label>
                    <asp:TextBox ID="txtRegEmail" runat="server" TextMode="Email" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRegEmail" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtRegEmail" CssClass="field-error" Display="Dynamic"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" Text="Enter a valid email address" ValidationGroup="Signup" />
                </div>
                <div class="field"><label>Phone number</label>
<asp:TextBox ID="txtPhone" runat="server"
    ClientIDMode="Static"
    TextMode="Phone"
    MaxLength="10"
    placeholder="0831234567"
    title="Enter a 10-digit South African phone number starting with 0" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" CssClass="field-error" Display="Dynamic"
    ValidationExpression="^0[0-9]{9}$" Text="Phone number must be 10 digits and start with 0" ValidationGroup="Signup" /></div>
                <div class="field"><label>Delivery address (optional)</label>
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" /></div>
                <div class="field"><label>Password</label>
                    <asp:TextBox ID="txtRegPassword" runat="server" TextMode="Password" placeholder="Create a strong password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRegPassword" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtRegPassword"
    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$"
    Text="Password does not meet all the requirements" CssClass="field-error"
    Display="Dynamic" ValidationGroup="Signup" />
                    <ul id="pwRules" style="list-style:none; margin:8px 0 0; padding:0; font-size:13px;">
    <li id="ruleLength" style="color:#e57373;">✖ At least 8 characters</li>
    <li id="ruleNumber" style="color:#e57373;">✖ At least 1 number</li>
    <li id="ruleUpper" style="color:#e57373;">✖ At least 1 capital letter</li>
    <li id="ruleLower" style="color:#e57373;">✖ At least 1 small letter</li>
    <li id="ruleSpecial" style="color:#e57373;">✖ At least 1 special character</li>
</ul></div>
                <div class="field-checkbox">
                    <asp:CheckBox ID="chkTerms" runat="server" />
                    <label for="<%= chkTerms.ClientID %>">
                        I agree to the <a href="Terms.aspx" target="_blank">Terms &amp; Conditions</a> and Privacy Policy
                    </label>
                </div>
                <asp:CustomValidator ID="cvTerms" runat="server" CssClass="field-error" Display="Dynamic"
                    ErrorMessage="You must accept the Terms &amp; Conditions to create an account."
                    OnServerValidate="cvTerms_ServerValidate" ClientValidationFunction="validateTermsChecked" ValidationGroup="Signup" />

                <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn btn-primary btn-full" OnClick="btnRegister_Click" ValidationGroup="Signup" />
            </div>
        </div>
    </section>

    <script>
        function showAuthTab(tab) {
            var isLogin = tab === 'login';
            document.getElementById('panelLogin').style.display = isLogin ? 'block' : 'none';
            document.getElementById('panelSignup').style.display = isLogin ? 'none' : 'block';
            document.getElementById('tabLogin').classList.toggle('active', isLogin);
            document.getElementById('tabSignup').classList.toggle('active', !isLogin);
        }
        // Deep-link support: Login.aspx?tab=signup opens straight to Sign Up
        (function () {
            var params = new URLSearchParams(location.search);
            if (params.get('tab') === 'signup') showAuthTab('signup');
        })();

        function validateTermsChecked(sender, args) {
            var box = document.getElementById('<%= chkTerms.ClientID %>');
            args.IsValid = !!(box && box.checked);
        }
    </script><script>
                 (function () {
                     var phone = document.getElementById('txtPhone');
                     if (!phone) return;

                     phone.addEventListener('input', function () {
                         var v = phone.value.replace(/\D/g, '');  // keep digits only
                         v = v.replace(/^[1-9]+/, '');            // first digit must be 0
                         phone.value = v.slice(0, 10);            // max 10 digits
                     });
                 })();
                 // Password checklist: turns each rule green when met
                 (function () {
                     var pw = document.getElementById('<%= txtRegPassword.ClientID %>');
    if (!pw) return;

    function setRule(id, ok, text) {
        var li = document.getElementById(id);
        li.style.color = ok ? '#81c784' : '#e57373';
        li.textContent = (ok ? '✔ ' : '✖ ') + text;
    }

    pw.addEventListener('input', function () {
        var v = pw.value;
        setRule('ruleLength', v.length >= 8, 'At least 8 characters');
        setRule('ruleNumber', /\d/.test(v), 'At least 1 number');
        setRule('ruleUpper', /[A-Z]/.test(v), 'At least 1 capital letter');
        setRule('ruleLower', /[a-z]/.test(v), 'At least 1 small letter');
        setRule('ruleSpecial', /[^A-Za-z0-9]/.test(v), 'At least 1 special character');
    });
})();
                 // Phone: digits only, must start with 0, max 10
                 (function () {
                     var phone = document.getElementById('txtPhone');
                     if (!phone) return;

                     phone.addEventListener('input', function () {
                         var v = phone.value.replace(/\D/g, '');  // digits only
                         v = v.replace(/^[1-9]+/, '');            // first digit must be 0
                         phone.value = v.slice(0, 10);            // max 10 digits
                     });
                 })();
   
                
    </script><script>
                 function lettersOnly(e) {
                     var c = e.which || e.keyCode;
                     if (c < 32) return true;   // allow Backspace, Enter, etc.
                     return /[A-Za-zÀ-ÿ]/.test(String.fromCharCode(c));
                 }
                 function cleanName(box) {
                     box.value = box.value.replace(/[^A-Za-zÀ-ÿ]/g, '');
                 }
    </script>
</asp:Content>
