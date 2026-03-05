<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    Inherits="VBDESK_WEB.change_password" Title="Untitled Page" CodeBehind="change_password.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--RSA encryption start-->
    <script src="WrapperLibs/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="WrapperLibs/jsencrypt.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            
            $('#ctl00_ContentPlaceHolder1_Save').click(function () {

                //For old password
                var encrypt = new JSEncrypt();
                var password = $('#ctl00_ContentPlaceHolder1_oldpass').val();
                //alert(password);
                encrypt.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#ctl00_ContentPlaceHolder1_pubkey').val() + '\n-----END PUBLIC KEY-----');
                //alert($('#pubkey').val());
                var encrypted = encrypt.encrypt(password);
                $('#ctl00_ContentPlaceHolder1_oldpass').val(encrypted);
                //alert(encrypted);


                //For NEW1 password
                var encrypt1 = new JSEncrypt();
                var password1 = $('#ctl00_ContentPlaceHolder1_newpass').val();
                //alert(password);
                encrypt1.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#ctl00_ContentPlaceHolder1_pubkey').val() + '\n-----END PUBLIC KEY-----');
                //alert($('#pubkey').val());
                var encrypted1 = encrypt1.encrypt(password1);
                $('#ctl00_ContentPlaceHolder1_newpass').val(encrypted1);
                //alert(encrypted);


                //For NEW2 password
                var encrypt2 = new JSEncrypt();
                var password2 = $('#ctl00_ContentPlaceHolder1_conpass').val();
                //alert(password);
                encrypt2.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#ctl00_ContentPlaceHolder1_pubkey').val() + '\n-----END PUBLIC KEY-----');
                //alert($('#pubkey').val());
                var encrypted2 = encrypt2.encrypt(password2);
                $('#ctl00_ContentPlaceHolder1_conpass').val(encrypted2);
                //alert(encrypted);
            });
        });
    </script>
    <!--RSA encryption end-->
    <script language="javascript" type="text/javascript">
        function onlyalphanumeric(e) {
            var keynum;
            var keychar;
            var numcheck;
            if (event) // IE
            {
                keynum = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                keynum = e.which;
            }
            keychar = String.fromCharCode(keynum);
            numcheck = /^([A-Za-z0-9]*)$/;
            return numcheck.test(keychar);
        }
    </script>
    <center>
        <span style="text-decoration: underline; text-transform: uppercase;"><strong>Change
            Password</strong></span></center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
            border-bottom: #000000 thin ridge;">
            <tr>
                <td align="Right">
                    Old Password :&nbsp;
                </td>
                <td align="left">
                    <asp:TextBox ID="oldpass" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*"
                        ControlToValidate="oldpass" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="Right">
                    New Password :&nbsp;
                </td>
                <td align="left">
                    <asp:TextBox ID="newpass" onkeypress="return onlyalphanumeric(event)" runat="server"
                        TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*"
                        ControlToValidate="newpass" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="Right">
                    Confirm Password :&nbsp;
                </td>
                <td align="left">
                    <asp:TextBox ID="conpass" onkeypress="return onlyalphanumeric(event)" runat="server"
                        TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*"
                        ControlToValidate="conpass" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                    <%--<asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Retry password"
                        ControlToCompare="newpass" ControlToValidate="conpass"></asp:CompareValidator>--%>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lbl_Warning" runat="server" Text="Only AlphaNumeric Characters are allowed for Password : A-Z,a-z,0-9"
                        ForeColor="Green"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2" style="height: 24px">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
        <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
            border-bottom: #000000 thin ridge;">
            <tr>
                <td>
                    <asp:Button ID="Save" runat="server" Text="Save" ForeColor="Black" Width="100px" />&nbsp;&nbsp;
                    <asp:Button ID="exit1" runat="server" Text="Exit" ForeColor="Black" Width="100px"
                        CausesValidation="False" />
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="pubkey" runat="server" Value="MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAq6lEQ7lwapBnkEiOQRrM
6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6so
pv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcs
WOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz
1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9t
lsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OX
swIDAQAB" />
        <asp:Button ID="save_dta" runat="server" Text="Button" />
    </center>
</asp:Content>
