<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login_old.aspx.vb" Inherits="VBDESK_WEB.LoginForm" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <!-- Mimic Internet Explorer 9 -->
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE9" />
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <title>Login Page</title>
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <link href="default.css" rel="stylesheet" type="text/css" />
    <link href="style.css" rel="stylesheet" type="text/css" />
    <!--RSA encryption start-->
    <%--below 2 line will use while publish --%>
    <%--<script src="WrapperLibs/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="WrapperLibs/jsencrypt.min.js" type="text/javascript"></script>--%>

    <%--below 2 line will use while debug--%>
    <script src="http://localhost/SABIC_EARS/WrapperLibs/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="http://localhost/SABIC_EARS/WrapperLibs/jsencrypt.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('#Login1_LoginButton').click(function () {

                var encrypt = new JSEncrypt();
                var password = $('#Login1_Password').val();
                encrypt.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#pubkey').val() + '\n-----END PUBLIC KEY-----');
                var encrypted = encrypt.encrypt(password);
                $('#Login1_Password').val('');
                $('#Login1_Password').val(encrypted);
            });
        });
    </script>
    <!--RSA encryption end-->
    <script type="text/javascript">
        function clock() {
            var date = new Date();
            var year = date.getYear();
            var month = date.getMonth();
            var day = date.getDate();
            var hour = date.getHours();
            var minute = date.getMinutes();
            var second = date.getSeconds();
            var months = new Array("January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December");
            var monthname = months[month];
            if (hour > 12) {
                hour = hour - 12;
            }
            if (minute < 10) {
                minute = "0" + minute;
            }
            if (second < 10) {
                second = "0" + second;
            }
            document.title = "      " + monthname + " - " + day + ", " + year + " - " + hour + ":" + minute + ":" + second;
            setTimeout("clock()", 1000);
        }
        function maximizeWindow() {
            if (window.screen) {
                this.moveTo(0, 0);
                this.resizeTo(screen.availWidth, screen.availHeight);
            }

        }

        function head_title() {
            document.title = "Employee Attendance Recording System"
        }

        function RSAencrypt() {
            var encrypt = new JSEncrypt();
            var password = $('#Login1_Password').val();
            encrypt.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#pubkey').val() + '\n-----END PUBLIC KEY-----');
            var encrypted = encrypt.encrypt(password);
            $('#Login1_Password').val('');
            $('#Login1_Password').val(encrypted);
        }

    </script>
</head>
<body onload="maximizeWindow();head_title()">
    <form id="LoginForm" runat="server">
    <div>
        <center>
            &nbsp;</center>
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
                            Height="200px" Width="350px" CssClass="text" Font-Bold="True">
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
        <br />
        <br />
        <center>
            &nbsp;</center>
        <asp:HiddenField ID="pubkey" runat="server" Value="MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAq6lEQ7lwapBnkEiOQRrM
6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6so
pv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcs
WOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz
1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9t
lsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OX
swIDAQAB" />
    </div>
    </form>
</body>
</html>
