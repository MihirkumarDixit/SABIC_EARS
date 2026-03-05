<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="VBDESK_WEB.Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Page</title>
    <!-- Mimic Internet Explorer 9 -->
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE9" />
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <link href="default.css" rel="stylesheet" type="text/css" />
    <link href="style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="text-align: center">
            <table style="width: 100%">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Font-Size="X-Large" Text="Welcome to ‘Employee Attendance System’ – Baroda Plant"
                            ForeColor="Orange" Font-Bold="True" Font-Names="Verdana"></asp:Label>
                    </td>
                    <td>
                        <asp:Image ID="Image2" runat="server" ImageUrl="~/images/logo.png" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Login ID="Login1" runat="server" BackColor="#F7F6F3" BorderColor="Black" BorderPadding="4"
                            BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" ForeColor="Blue" DisplayRememberMe="False"
                            Height="200px" Width="350px" CssClass="text" Font-Bold="True" Font-Size="12pt">
                            <TitleTextStyle BackColor="RoyalBlue" Font-Bold="True" ForeColor="White" />
                            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
                            <LoginButtonStyle BackColor="#FFFBFF" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px"
                                Font-Names="Verdana" Font-Size="0.8em" ForeColor="RoyalBlue" Font-Bold="True"
                                Font-Strikeout="False" Font-Underline="True" />
                            <LabelStyle HorizontalAlign="Right" />
                            <TextBoxStyle Width="140px" Font-Overline="False" Font-Size="0.8em" />
                        </asp:Login>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Image ID="Image1" runat="server" Height="250px" ImageUrl="~/images/sabic_1.png"
                            Width="100%" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>