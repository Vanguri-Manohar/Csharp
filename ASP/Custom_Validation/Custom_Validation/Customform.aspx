<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Customform.aspx.cs" Inherits="Custom_Validation.Customform" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script>
        function ValidateUsername(source, args) {
            var length = args.Value.length;

            if (length === 0) {
                args.IsValid = false;
                alert("Username cannot be empty.");
            } else if (length <= 5) {
                args.IsValid = false;
                alert("Username must be more than 5 characters.");
            } else if (length >= 12) {
                args.IsValid = false;
                alert("Username must be less than 12 characters.");
            } else {
                args.IsValid = true;
            }
        }

        function ValidatePassword(source, args) {
            var length = args.Value.length;

            if (length === 0) {
                args.IsValid = false;
                alert("Password cannot be empty.");
            } else if (length <= 6) {
                args.IsValid = false;
                alert("Password must be more than 6 characters.");
            } else if (length >= 12) {
                args.IsValid = false;
                alert("Password must be less than 12 characters.");
            } else {
                args.IsValid = true;
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            UserName:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="Username" runat="server" Width="180px"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Username Invalid" ClientValidationFunction="ValidateUsername" OnServerValidate="CustomValidator1_ServerValidate" ControlToValidate="Username" ForeColor="Red"></asp:CustomValidator>
            &nbsp;
            <br />
            Password:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="password" runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:CustomValidator ID="CustomValidator2" runat="server" ErrorMessage="Password Invalid" ClientValidationFunction="ValidatePassword" OnServerValidate="CustomValidator2_ServerValidate" ControlToValidate="password" ForeColor="Red"></asp:CustomValidator>
            <br />
        </div>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" CausesValidation="true"  />
        <p>
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </p>
    </form>
</body>
</html>
