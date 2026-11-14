<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmailTest.aspx.cs" Inherits="Cafe101Website.EmailTest" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Email test</title>
    <style>
        body{font-family:Segoe UI,Arial,sans-serif;background:#1C1410;color:#F2E9DC;margin:0;padding:40px;}
        .card{max-width:720px;margin:0 auto;background:#2a1d15;border:1px solid #5a4430;border-radius:14px;padding:28px;}
        h1{margin:0 0 6px;color:#E8C077;font-size:22px;} p{color:#c9b79f;line-height:1.6;}
        input[type=text]{width:100%;padding:11px;border-radius:8px;border:1px solid #5a4430;background:#1C1410;color:#F2E9DC;font-size:15px;box-sizing:border-box;}
        .btn{margin-top:14px;padding:12px 28px;border:0;border-radius:30px;background:#C49A52;color:#120B05;font-weight:bold;font-size:15px;cursor:pointer;}
        pre{background:#120B05;border-radius:8px;padding:16px;white-space:pre-wrap;word-break:break-word;color:#f2e9dc;font-size:13.5px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <h1>Email test</h1>
            <p>Sends a test email through each configured provider and shows what happened. This page only opens on your own computer
               (localhost) and needs no database. Delete it before the final submission if you like.</p>
            <asp:TextBox ID="txtTo" runat="server" placeholder="Send the test to this email address" />
            <asp:Button ID="btnSend" runat="server" Text="Send test email" CssClass="btn" OnClick="btnSend_Click" />
            <asp:Literal ID="litResult" runat="server" />
        </div>
    </form>
</body>
</html>
