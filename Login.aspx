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
                        <asp:TextBox ID="txtFirst" runat="server" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" /></div>
                    <div class="field"><label>Last name</label>
                        <asp:TextBox ID="txtLast" runat="server" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" /></div>
                </div>
                <div class="field"><label>Email address</label>
                    <asp:TextBox ID="txtRegEmail" runat="server" TextMode="Email" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRegEmail" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtRegEmail" CssClass="field-error" Display="Dynamic"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" Text="Enter a valid email address" ValidationGroup="Signup" /></div>
                <div class="field"><label>Phone number</label>
                    <asp:TextBox ID="txtPhone" runat="server" placeholder="083 123 4567" title="Enter a 10-digit South African phone number" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" CssClass="field-error" Display="Dynamic"
                        ValidationExpression="^[0-9]{10}$" Text="Phone number must be exactly 10 digits" ValidationGroup="Signup" /></div>
                <div class="field"><label>Delivery address (optional)</label>
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" /></div>
                <div class="field"><label>Password</label>
                    <asp:TextBox ID="txtRegPassword" runat="server" TextMode="Password" placeholder="Create a strong password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRegPassword" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="Signup" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtRegPassword" CssClass="field-error" Display="Dynamic"
                        ValidationExpression=".{8,}" Text="Use at least 8 characters" ValidationGroup="Signup" /></div>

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
    </script>
</asp:Content>
