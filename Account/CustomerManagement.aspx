<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerManagement.aspx.cs" Inherits="Cafe101Website.Account.CustomerManagement" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Manage customers</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section" style="padding-bottom:0;">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:12px;max-width:1160px;margin:0 auto;">
            <h2 style="margin:0;">Customers</h2>
            <a class="btn btn-outline" href="ManagerDashboard.aspx">Back to dashboard</a>
        </div>
<asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false" EnableViewState="false" style="display:block;max-width:1160px;margin:16px auto 0;" />
    </section>

    <section class="section section-alt">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">
            <asp:Label ID="lblFormTitle" runat="server" Text="Add a new customer" />
        </h3>
        <div class="grid grid-4" style="max-width:1160px;margin:0 auto 16px;align-items:end;">
            <div class="field"><label>First name</label>
                <asp:TextBox ID="txtFirst" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirst" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="CustForm" /></div>
            <div class="field"><label>Last name</label>
                <asp:TextBox ID="txtLast" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLast" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="CustForm" /></div>
            <div class="field"><label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="CustForm" /></div>
            <div class="field"><label>Phone</label>
                <asp:TextBox ID="txtPhone" runat="server"
    title="10-digit phone number"
    MaxLength="10"
    TextMode="SingleLine" />

            </div>
                        <div class="field">
                <label>Date of birth</label>
                <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" CssClass="input" />
                <asp:RequiredFieldValidator ID="rfvDOB" runat="server" ControlToValidate="txtDOB"
                    CssClass="field-error" Text="Required" Display="Dynamic" ValidationGroup="CustForm" />
            </div>
        </div>
        <div style="max-width:1160px;margin:0 auto;display:flex;gap:24px;align-items:center;">
            <asp:Button ID="btnSave" runat="server" Text="Add customer" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="CustForm" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel edit" CssClass="btn btn-outline" OnClick="btnCancelEdit_Click" Visible="false" CausesValidation="false" />
                    <div class="field">
            <label>Password</label>
            <div class="muted">A 10-character temporary password will be generated and emailed to the customer.</div>
        </div>
        </div>
    </section>

    <section class="section">
        <h3 style="text-align:left;max-width:1160px;margin:0 auto 16px;">Customers (<asp:Label ID="lblCount" runat="server" />)</h3>
                <asp:Panel runat="server" DefaultButton="btnSearch" style="max-width:1160px;margin:0 auto 16px;display:flex;gap:12px;flex-wrap:wrap;align-items:center;">
            <div class="field" style="flex:1;min-width:240px;margin:0;">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name, email or phone" />
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClearSearch_Click" CausesValidation="false" />
        </asp:Panel>
        <table style="max-width:1160px;margin:0 auto;">
            <tr><th>Name</th><th>Email</th><th>Phone</th><th>Status</th><th colspan="2"></th></tr>
            <asp:Repeater ID="rptCustomers" runat="server" OnItemCommand="rptCustomers_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Phone") %></td>
                        <td><span class='badge <%# (bool)Eval("IsActive") ? "badge-ready" : "badge-cancelled" %>'>
                            <%# (bool)Eval("IsActive") ? "Active" : "Inactive" %></span></td>
                        <td><asp:LinkButton runat="server" CommandName="Edit" CommandArgument='<%# Eval("CustomerID") %>' Text="Edit" CausesValidation="false" /></td>
                        <td><asp:LinkButton runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("CustomerID") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Reactivate" %>'
                                style='<%# (bool)Eval("IsActive") ? "color:var(--danger);" : "color:var(--success);" %>'
                                CausesValidation="false"
                                OnClientClick='<%# (bool)Eval("IsActive") ? "return confirm(\"Deactivate this customer?\");" : "" %>' /></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Label ID="lblEmpty" runat="server" CssClass="empty-state" Text="No customers yet." Visible="false" />
    
    </section>

    <!-- Paste your phone validation script here -->
    <script>
    document.addEventListener("DOMContentLoaded", function () {
        var phone = document.getElementById("<%= txtPhone.ClientID %>");

        if (!phone) return;

        phone.setAttribute("maxlength", "10");
        phone.setAttribute("inputmode", "numeric");

        phone.addEventListener("beforeinput", function (e) {
            if (!e.inputType.startsWith("insert")) return;
            if (e.data === null) return;

            var start = phone.selectionStart;
            var end = phone.selectionEnd;

            var nextValue =
                phone.value.substring(0, start) +
                e.data +
                phone.value.substring(end);

            if (!/^\d*$/.test(e.data) ||
                (nextValue.length > 0 && nextValue[0] !== "0") ||
                nextValue.length > 10) {
                e.preventDefault();
            }
        });

        phone.addEventListener("input", function () {
            var value = phone.value.replace(/\D/g, "");

            if (value.length > 0 && value[0] !== "0") {
                value = "";
            }

            phone.value = value.substring(0, 10);
        });
    });
    </script>

<asp:HiddenField ID="hfUserId" runat="server" />


<asp:Button ID="btnSaveDOB" runat="server" Text="Save DOB"
    OnClick="btnSaveDOB_Click" ValidationGroup="DOB" />
<asp:Label ID="lblDOBMessage" runat="server" /></asp:Content>
