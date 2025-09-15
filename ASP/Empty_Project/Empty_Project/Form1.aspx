<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Form1.aspx.cs" Inherits="Empty_Project.Form1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        #Button1 {
            margin-top: 0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txt1" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnclick" Text="click" runat="server" OnClick="btnclick_Click" />
            <br /><br /><br />
          
        </div>
    </form>
    <p style="height: 199px">
        &nbsp;</p>
</body>
</html>
