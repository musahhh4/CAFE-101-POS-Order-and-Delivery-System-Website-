<%@ Page Title="My account" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Profile.aspx.cs"
    Inherits="Cafe101Website.Account.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<style>
    /* ---- Colours: edit these 8 values to retune the whole page ---- */
    .acct {
        --a-bg:      #1b1613;   /* card background */
        --a-side:    #231c18;   /* sidebar background */
        --a-field:   #120d0b;   /* input background */
        --a-line:    #3a2e27;   /* borders */
        --a-text:    #f3ece4;   /* main text */
        --a-sub:     #a89b8f;   /* labels / muted text */
        --a-gold:    #d9b26b;   /* accent */
        --a-gold-dk: #b88a3e;   /* accent gradient end */
    }
    html[data-theme="light"] .acct {
        --a-bg:#ffffff; --a-side:#f5efe7; --a-field:#fbf8f4; --a-line:#e4d9cb;
        --a-text:#2a211b; --a-sub:#7b6d60;
    }

    .acct-wrap { max-width: 980px; margin: 48px auto; padding: 0 16px; }
    .acct-card {
        display: grid; grid-template-columns: 270px 1fr;
        background: var(--a-bg); border: 1px solid var(--a-line);
        border-radius: 16px; overflow: hidden;
        box-shadow: 0 18px 50px rgba(0,0,0,.35);
        color: var(--a-text); font-family: 'Inter', system-ui, sans-serif;
    }

    /* Sidebar */
    .acct-side { background: var(--a-side); display: flex; flex-direction: column; padding: 32px 0 20px; }
    .acct-avatar {
        width: 96px; height: 96px; border-radius: 50%; margin: 0 auto 14px;
        display: flex; align-items: center; justify-content: center;
        font: 700 32px 'Poppins', sans-serif; color: #1b1208;
        background: linear-gradient(135deg, var(--a-gold), var(--a-gold-dk));
        box-shadow: 0 0 0 4px var(--a-side), 0 0 0 6px var(--a-gold);
    }
    .acct-name { text-align: center; font: 600 17px 'Poppins', sans-serif; padding: 0 16px; }
    .acct-role { text-align: center; color: var(--a-sub); font-size: 13px; margin: 2px 0 26px; }

    .acct-nav { display: flex; flex-direction: column; }
    .acct-nav button {
        display: flex; align-items: center; gap: 12px; width: 100%;
        background: none; border: 0; border-left: 3px solid transparent;
        padding: 13px 24px; text-align: left; cursor: pointer;
        color: var(--a-sub); font: 500 14px 'Inter', sans-serif; transition: .15s;
    }
    .acct-nav button svg { width: 18px; height: 18px; flex: none; }
    .acct-nav button:hover { color: var(--a-text); }
    .acct-nav button.active {
        color: var(--a-gold); border-left-color: var(--a-gold);
        background: rgba(217,178,107,.08);
    }
    .acct-signout { margin-top: auto; padding: 0 24px; }
    .acct-signout .lnk {
        display: flex; align-items: center; gap: 12px; color: var(--a-sub);
        font: 500 14px 'Inter', sans-serif; text-decoration: none; padding: 10px 0;
    }
    .acct-signout .lnk:hover { color: var(--a-gold); }
    .acct-signout svg { width: 18px; height: 18px; }

    /* Main area */
    .acct-main { padding: 40px 48px 36px; }
    .acct-main h2 { margin: 0 0 22px; font: 600 22px 'Poppins', sans-serif; color: var(--a-text); }
    .acct-panel { display: none; }
    .acct-panel.active { display: block; }

    .acct-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 20px 24px; }
    .acct-field.full { grid-column: 1 / -1; }
    .acct-field label { display: block; font-size: 12px; color: var(--a-sub); margin-bottom: 7px; letter-spacing: .02em; }
    .acct-input {
        width: 100%; box-sizing: border-box; padding: 11px 14px;
        background: var(--a-field); color: var(--a-text);
        border: 1px solid var(--a-line); border-radius: 8px;
        font: 400 14px 'Inter', sans-serif; transition: border-color .15s, box-shadow .15s;
    }
    .acct-input:focus { outline: 0; border-color: var(--a-gold); box-shadow: 0 0 0 3px rgba(217,178,107,.18); }
    .acct-input[readonly] { opacity: .65; cursor: not-allowed; }
    select.acct-input { appearance: auto; }
    .acct-err { color: #ff7b72; font-size: 12px; display: block; margin-top: 4px; }

    .acct-actions { display: flex; align-items: center; gap: 22px; margin-top: 30px; }
    .acct-save {
        border: 0; cursor: pointer; padding: 12px 40px; border-radius: 999px;
        font: 600 14px 'Poppins', sans-serif; color: #1b1208;
        background: linear-gradient(135deg, var(--a-gold), var(--a-gold-dk));
        box-shadow: 0 6px 18px rgba(217,178,107,.25); transition: transform .12s, box-shadow .12s;
    }
    .acct-save:hover { transform: translateY(-1px); box-shadow: 0 10px 24px rgba(217,178,107,.35); }
    .acct-cancel {
        background: none; border: 0; cursor: pointer; padding: 0;
        color: var(--a-gold); font: 500 14px 'Inter', sans-serif;
    }
    .acct-cancel:hover { text-decoration: underline; }

    .acct-toast { padding: 11px 14px; border-radius: 8px; margin-bottom: 20px; font-size: 14px; }
    .acct-toast.ok  { background: rgba(60,160,90,.15);  border: 1px solid rgba(60,160,90,.5);  color: #7fd69a; }
    .acct-toast.bad { background: rgba(220,70,60,.12);  border: 1px solid rgba(220,70,60,.5);  color: #ff9a92; }
    .acct-hint { color: var(--a-sub); font-size: 13px; margin: -10px 0 20px; }

    @media (max-width: 760px) {
        .acct-card { grid-template-columns: 1fr; }
        .acct-side { padding-bottom: 8px; }
        .acct-nav { flex-direction: row; overflow-x: auto; }
        .acct-nav button { border-left: 0; border-bottom: 3px solid transparent; white-space: nowrap; padding: 12px 16px; }
        .acct-nav button.active { border-bottom-color: var(--a-gold); }
        .acct-signout { display: none; }
        .acct-main { padding: 28px 20px; }
        .acct-grid { grid-template-columns: 1fr; }
    }
</style>

<div class="acct-wrap acct">
  <div class="acct-card">

    <!-- ===== Sidebar ===== -->
    <aside class="acct-side">
      <div class="acct-avatar"><asp:Label ID="lblAvatar" runat="server" /></div>
      <div class="acct-name"><asp:Label ID="lblSideName" runat="server" /></div>
      <div class="acct-role"><asp:Label ID="lblSideRole" runat="server" /></div>

      <nav class="acct-nav">
        <button type="button" data-tab="account" class="active">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.7 1.7 0 0 0 .3 1.8l.1.1a2 2 0 1 1-2.8 2.8l-.1-.1a1.7 1.7 0 0 0-1.8-.3 1.7 1.7 0 0 0-1 1.5V21a2 2 0 1 1-4 0v-.1a1.7 1.7 0 0 0-1-1.5 1.7 1.7 0 0 0-1.8.3l-.1.1a2 2 0 1 1-2.8-2.8l.1-.1a1.7 1.7 0 0 0 .3-1.8 1.7 1.7 0 0 0-1.5-1H3a2 2 0 1 1 0-4h.1a1.7 1.7 0 0 0 1.5-1 1.7 1.7 0 0 0-.3-1.8l-.1-.1a2 2 0 1 1 2.8-2.8l.1.1a1.7 1.7 0 0 0 1.8.3h0a1.7 1.7 0 0 0 1-1.5V3a2 2 0 1 1 4 0v.1a1.7 1.7 0 0 0 1 1.5h0a1.7 1.7 0 0 0 1.8-.3l.1-.1a2 2 0 1 1 2.8 2.8l-.1.1a1.7 1.7 0 0 0-.3 1.8v0a1.7 1.7 0 0 0 1.5 1H21a2 2 0 1 1 0 4h-.1a1.7 1.7 0 0 0-1.5 1Z"/></svg>
          Account Settings
        </button>
        <button type="button" data-tab="personal">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
          Personal Information
        </button>
        <button type="button" data-tab="privacy">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/></svg>
          Privacy
        </button>
      </nav>

      <div class="acct-signout">
        <asp:LinkButton ID="lnkSignOut" runat="server" CssClass="lnk" CausesValidation="false" OnClick="lnkSignOut_Click">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/></svg>
          Sign Out
        </asp:LinkButton>
      </div>
    </aside>

    <!-- ===== Main ===== -->
    <section class="acct-main">
      <asp:HiddenField ID="hfTab" runat="server" Value="account" />
      <asp:Literal ID="litMessage" runat="server" EnableViewState="false" />

      <!-- Account Settings -->
      <div class="acct-panel active" data-panel="account">
        <h2>Account Settings</h2>
        <div class="acct-grid">
          <div class="acct-field">
            <label for="<%= txtFirstName.ClientID %>">First name</label>
            <asp:TextBox ID="txtFirstName" runat="server" CssClass="acct-input" MaxLength="50" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirstName" ValidationGroup="Profile"
                ErrorMessage="First name is required" CssClass="acct-err" Display="Dynamic" />
          </div>
          <div class="acct-field">
            <label for="<%= txtLastName.ClientID %>">Last name</label>
            <asp:TextBox ID="txtLastName" runat="server" CssClass="acct-input" MaxLength="50" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLastName" ValidationGroup="Profile"
                ErrorMessage="Last name is required" CssClass="acct-err" Display="Dynamic" />
          </div>
          <div class="acct-field">
            <label for="<%= txtEmail.ClientID %>">E-mail</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="acct-input" TextMode="Email" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Profile"
                ErrorMessage="E-mail is required" CssClass="acct-err" Display="Dynamic" />
          </div>
          <div class="acct-field">
            <label for="<%= txtPhone.ClientID %>">Phone number</label>
<asp:TextBox ID="txtPhone" runat="server" CssClass="acct-input" MaxLength="10"
    inputmode="numeric" onkeypress="return phoneKey(event);" oninput="cleanPhone(this);" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" ValidationGroup="Profile"
    ValidationExpression="^0[0-9]{9}$" ErrorMessage="Phone number must be 10 digits and start with 0"
    CssClass="acct-err" Display="Dynamic" />
                      </div>
        </div>
      </div>

      <!-- Personal Information -->
      <div class="acct-panel" data-panel="personal">
        <h2>Personal Information</h2>
        <div class="acct-grid">
          <div class="acct-field">
            <label for="<%= ddlGender.ClientID %>">Gender</label>
            <asp:DropDownList ID="ddlGender" runat="server" CssClass="acct-input">
              <asp:ListItem Text="-- Select --" Value="" />
              <asp:ListItem>Male</asp:ListItem>
              <asp:ListItem>Female</asp:ListItem>
              <asp:ListItem>Prefer not to say</asp:ListItem>
            </asp:DropDownList>
          </div>
          <div class="acct-field">
            <label for="<%= txtDob.ClientID %>">Date of birth</label>
            <asp:TextBox ID="txtDob" runat="server" CssClass="acct-input" TextMode="Date" />
          </div>
          <div class="acct-field full">
            <label for="<%= txtAddress.ClientID %>">Address</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="acct-input" MaxLength="200" />
          </div>
          <div class="acct-field">
            <label for="<%= txtRole.ClientID %>">Role</label>
            <asp:TextBox ID="txtRole" runat="server" CssClass="acct-input" ReadOnly="true" />
          </div>
          <div class="acct-field">
            <label for="<%= txtMember.ClientID %>">Member since</label>
            <asp:TextBox ID="txtMember" runat="server" CssClass="acct-input" ReadOnly="true" />
          </div>
        </div>
      </div>

      <!-- Save row for Account + Personal (hidden on the Privacy tab) -->
      <div class="acct-actions" id="profileActions">
        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="acct-save"
            ValidationGroup="Profile" OnClick="btnSave_Click" />
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="acct-cancel"
            CausesValidation="false" OnClick="btnCancel_Click" />
      </div>

      <!-- Privacy -->
      <div class="acct-panel" data-panel="privacy">
        <h2>Privacy</h2>
        <p class="acct-hint">Change your password. Leave this alone if you don't want to change it.</p>
        <div class="acct-grid">
          <div class="acct-field full">
            <label for="<%= txtCurrentPwd.ClientID %>">Current password</label>
            <asp:TextBox ID="txtCurrentPwd" runat="server" CssClass="acct-input" TextMode="Password" MaxLength="100" autocomplete="current-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCurrentPwd" ValidationGroup="Pwd"
                ErrorMessage="Enter your current password" CssClass="acct-err" Display="Dynamic" />
          </div>
          <div class="acct-field">
            <label for="<%= txtNewPwd.ClientID %>">New password</label>
            <asp:TextBox ID="txtNewPwd" runat="server" CssClass="acct-input" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewPwd" ValidationGroup="Pwd"
                ErrorMessage="Enter a new password" CssClass="acct-err" Display="Dynamic" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtNewPwd" ValidationGroup="Pwd"
    ValidationExpression="^(?=.*[0-9])(?=.*[A-Z])(?=.*[a-z])(?=.*[^A-Za-z0-9]).{8,100}$"
    ErrorMessage="Password does not meet all the requirements"
    CssClass="acct-err" Display="Dynamic" />
<ul class="pwd-rules">
    <li id="ruleLen" class="bad">Must be at least 8 characters</li>
    <li id="ruleNum" class="bad">Must contain at least 1 number</li>
    <li id="ruleUpper" class="bad">Must contain at least 1 capital letter</li>
    <li id="ruleLower" class="bad">Must contain at least 1 small letter</li>
    <li id="ruleSpecial" class="bad">Must contain at least 1 special character</li>
</ul>          </div>
          <div class="acct-field">
            <label for="<%= txtConfirmPwd.ClientID %>">Confirm new password</label>
            <asp:TextBox ID="txtConfirmPwd" runat="server" CssClass="acct-input" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirmPwd" ControlToCompare="txtNewPwd"
                ValidationGroup="Pwd" ErrorMessage="Passwords don't match" CssClass="acct-err" Display="Dynamic" />
              <div id="pwdMatchMsg" class="pwd-match" style="display:none;"></div>
          </div>
        </div>
        <div class="acct-actions">
          <asp:Button ID="btnPwd" runat="server" Text="Update password" CssClass="acct-save"
              ValidationGroup="Pwd" OnClick="btnPwd_Click" />
          <asp:Button ID="btnPwdCancel" runat="server" Text="Cancel" CssClass="acct-cancel"
              CausesValidation="false" OnClick="btnCancel_Click" />
        </div>
      </div>
    </section>

  </div>
</div>

<script>
    (function () {
        var hf = document.getElementById('<%= hfTab.ClientID %>');
        var buttons = document.querySelectorAll('.acct-nav button');
        var panels = document.querySelectorAll('.acct-panel');
        var actions = document.getElementById('profileActions');

        function show(tab) {
            buttons.forEach(function (b) { b.classList.toggle('active', b.getAttribute('data-tab') === tab); });
            panels.forEach(function (p) { p.classList.toggle('active', p.getAttribute('data-panel') === tab); });
            if (actions) actions.style.display = (tab === 'privacy') ? 'none' : 'flex';
            if (hf) hf.value = tab;
        }
        buttons.forEach(function (b) {
            b.addEventListener('click', function () { show(b.getAttribute('data-tab')); });
        });
        show((hf && hf.value) || 'account');
    })();
</script>
    <script>
        function phoneKey(e) {
            var c = e.which || e.keyCode;
            if (c === 8 || c === 9 || c === 13) return true;   // backspace, tab, enter
            if (c < 48 || c > 57) return false;                // digits only
            var box = e.target;
            if (box.selectionStart === 0 && box.selectionEnd === 0 && c !== 48) return false; // first digit must be 0
            if (box.value.length === 0 && c !== 48) return false;
            return true;
        }
        function cleanPhone(box) {
            var v = box.value.replace(/[^0-9]/g, '');
            if (v.length > 0 && v.charAt(0) !== '0') v = '';
            box.value = v.substring(0, 10);
        }
    </script>
    <style>
    .pwd-rules { list-style: none; margin: 8px 0 0; padding: 0; font-size: 13px; }
    .pwd-rules li { padding-left: 22px; position: relative; margin: 3px 0; }
    .pwd-rules li::before { position: absolute; left: 0; font-weight: 700; }
    .pwd-rules li.bad { color: #ff6b6b; }
    .pwd-rules li.bad::before { content: "\2716"; }
    .pwd-rules li.good { color: #4cc38a; }
    .pwd-rules li.good::before { content: "\2714"; }
    .pwd-match { font-size: 13px; margin-top: 6px; }
    .pwd-match.bad { color: #ff6b6b; }
    .pwd-match.good { color: #4cc38a; }
</style>
    <script>
                 (function () {
                     var pwd = document.getElementById('<%= txtNewPwd.ClientID %>');
        var conf = document.getElementById('<%= txtConfirmPwd.ClientID %>');
                     var msg = document.getElementById('pwdMatchMsg');
                     if (!pwd) return;

                     function setRule(id, ok) {
                         var li = document.getElementById(id);
                         li.className = ok ? 'good' : 'bad';
                     }

                     function checkPwd() {
                         var v = pwd.value;
                         setRule('ruleLen', v.length >= 8);
                         setRule('ruleNum', /[0-9]/.test(v));
                         setRule('ruleUpper', /[A-Z]/.test(v));
                         setRule('ruleLower', /[a-z]/.test(v));
                         setRule('ruleSpecial', /[^A-Za-z0-9]/.test(v));
                         checkMatch();
                     }

                     function checkMatch() {
                         if (!conf.value) { msg.style.display = 'none'; return; }
                         msg.style.display = 'block';
                         if (conf.value === pwd.value) {
                             msg.textContent = 'Passwords match';
                             msg.className = 'pwd-match good';
                         } else {
                             msg.textContent = 'Passwords do not match';
                             msg.className = 'pwd-match bad';
                         }
                     }

                     pwd.addEventListener('input', checkPwd);
                     conf.addEventListener('input', checkMatch);
                     checkPwd();
                 })();
    </script>
</asp:Content>
