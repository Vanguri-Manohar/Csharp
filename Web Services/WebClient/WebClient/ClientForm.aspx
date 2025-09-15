<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClientForm.aspx.cs" Inherits="WebClient.ClientForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Enter User Name: &nbsp;&nbsp;
            <asp:TextBox ID="txtuname" runat="server"></asp:TextBox>
            <br /><br />
            Enter a float Number:&nbsp;&nbsp;
            <asp:TextBox ID="txtfnum" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button ID="btnHelloWorld" runat="server" Text="Hello World" OnClick="btnHelloWorld_Click" />
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="BtnSayHelo" runat="server" Text="Say Hello" OnClick="BtnSayHelo_Click" />
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="BtnSwuare" runat="server" Text="Get Square" OnClick="BtnSwuare_Click" />
            &nbsp;&nbsp;&nbsp;
            <br />
            <br />
            <asp:Label ID="Lblstatus" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
