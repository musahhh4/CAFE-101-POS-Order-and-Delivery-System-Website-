<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reservation.aspx.cs" Inherits="Cafe101Website.Reservation" %>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Reserve a table</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="section">
        <div class="form-card" style="max-width:520px;">
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

            <asp:Panel ID="pnlForm" runat="server">
                <h2>Reserve a table</h2>
                <p class="lede">Monday&ndash;Friday, 07:00&ndash;17:00. Once your table is booked you can pre-order your food.</p>

                <div class="field">
                    <label>Date</label>
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDate" ValidationGroup="Reserve" CssClass="field-error" Text="Please choose a date" Display="Dynamic" />
                </div>
                <div class="field">
                    <label>Time</label>
                    <asp:DropDownList ID="ddlTime" runat="server" />
                </div>
                <div class="field">
                    <label>Number of guests</label>
                    <asp:DropDownList ID="ddlParty" runat="server" />
                </div>
                <div class="field">
                    <label>Special requests (optional)</label>
                    <asp:TextBox ID="txtRequests" runat="server" TextMode="MultiLine" Rows="2" MaxLength="300" placeholder="e.g. high chair, window seat" />
                </div>
                <asp:Button ID="btnReserve" runat="server" Text="Reserve table" CssClass="btn btn-primary btn-full" ValidationGroup="Reserve" OnClick="btnReserve_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlDone" runat="server" Visible="false" CssClass="empty-state">
                <h2>You're booked!</h2>
                <p><asp:Label ID="lblDone" runat="server" /></p>
                <p>Want your food ready when you sit down? Pre-order it now.</p>
                <asp:Button ID="btnPreorderNow" runat="server" Text="Pre-order food now" CssClass="btn btn-primary" CausesValidation="false" OnClick="btnPreorderNow_Click" />
                <asp:Button ID="btnBookAnother" runat="server" Text="Book another table" CssClass="btn btn-outline" CausesValidation="false" OnClick="btnBookAnother_Click" />
            </asp:Panel>
        </div>
    </section>

    <section class="section section-alt">
        <h2 style="text-align:left;">My reservations</h2>
        <table style="max-width:900px;">
            <tr><th>Date</th><th>Time</th><th>Guests</th><th>Status</th><th>Pre-order</th><th></th></tr>
            <asp:Repeater ID="rptReservations" runat="server" OnItemCommand="rptReservations_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ReservationDate", "{0:ddd d MMM yyyy}") %></td>
                        <td><%# Eval("TimeText") %></td>
                        <td><%# Eval("PartySize") %></td>
                        <td><%# Eval("StatusText") %></td>
                        <td>
                            <%# (Eval("OrderID") is DBNull) ? "" : "Order #" + Eval("OrderID") %>
                            <asp:LinkButton runat="server" CommandName="Preorder" CommandArgument='<%# Eval("ReservationID") %>'
                                Visible='<%# (int)Eval("IsUpcoming") == 1 && (Eval("OrderID") is DBNull) %>' CausesValidation="false">Pre-order food</asp:LinkButton>
                        </td>
                        <td>
                            <asp:LinkButton runat="server" CommandName="Cancel" CommandArgument='<%# Eval("ReservationID") %>'
                                Visible='<%# (int)Eval("IsUpcoming") == 1 %>' CausesValidation="false"
                                OnClientClick="return confirm('Cancel this reservation?');">Cancel</asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <asp:Panel ID="pnlNoReservations" runat="server" Visible="false" CssClass="empty-state">
            <p>You have no reservations yet.</p>
        </asp:Panel>
    </section>
</asp:Content>
