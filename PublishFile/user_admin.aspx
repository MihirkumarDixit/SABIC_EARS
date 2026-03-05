<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    Inherits="VBDESK_WEB.user_admin" Title="Untitled Page" CodeBehind="user_admin.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        function onlyalphanumeric(e) {
            var keynum;
            var keychar;
            var numcheck;
            if (event) {
                keynum = e.keyCode;
            }
            else if (e.which) {
                keynum = e.which;
            }
            keychar = String.fromCharCode(keynum);
            numcheck = /^([A-Za-z0-9]*)$/;
            return numcheck.test(keychar);
        }
        function onlynumeric(e) {
            var keynum;
            var keychar;
            var numcheck;
            if (event) {
                keynum = e.keyCode;
            }
            else if (e.which) {
                keynum = e.which;
            }
            keychar = String.fromCharCode(keynum);
            numcheck = /^([0-9]*)$/;
            return numcheck.test(keychar);
        }
    </script>
    <!--RSA encryption start-->
    <script src="WrapperLibs/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="WrapperLibs/jsencrypt.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {

            //            var n1 = document.getElementById('#ctl00_ContentPlaceHolder1_txt_EmpCode');
            //            var n2 = document.getElementById('#ctl00_ContentPlaceHolder1_PWD_RESET');
            //            n2.value = n1.value;
            //            alert(n2);
            //            alert(n1);
            $('#ctl00_ContentPlaceHolder1_Save').click(function () {


                //For old password
                var encrypt = new JSEncrypt();
                var password = $('#ctl00_ContentPlaceHolder1_txt_EmpCode').val();
                //alert(password);
                encrypt.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#ctl00_ContentPlaceHolder1_pubkey').val() + '\n-----END PUBLIC KEY-----');
                //alert($('#pubkey').val());
                var encrypted = encrypt.encrypt(password);
                $('#ctl00_ContentPlaceHolder1_PWD_RESET').val(encrypted);
                //alert(encrypted);

            });


            $('#ctl00_ContentPlaceHolder1_btn_Add').click(function () {


                //For old password
                var encrypt = new JSEncrypt();
                var password = $('#ctl00_ContentPlaceHolder1_txt_UserName').val();
                //alert(password);
                encrypt.setPublicKey('-----BEGIN PUBLIC KEY-----\n' + $('#ctl00_ContentPlaceHolder1_pubkey').val() + '\n-----END PUBLIC KEY-----');
                //alert($('#pubkey').val());
                var encrypted = encrypt.encrypt(password);
                $('#ctl00_ContentPlaceHolder1_PWD_ADD').val(encrypted);
                //alert(encrypted);

            });

        });
    </script>
    <!--RSA encryption end-->
    <center>
        &nbsp;</center>
    <center>
        <asp:Label ID="Label4" runat="server" CssClass="head" Text="Reset Password"></asp:Label>&nbsp;</center>
    <center>
        <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
            border-bottom: #000000 thin ridge;" class="text">
            <tr>
                <td align="Right">
                    Employee Code :&nbsp;
                </td>
                <td align="left">
                    <asp:TextBox ID="txt_EmpCode" runat="server" MaxLength="15" onkeypress="return onlyalphanumeric(event)"
                        onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
                    <br />
                    <asp:TextBox ID="PWD_RESET" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:Button ID="Save" runat="server" Text="Save" ForeColor="Black" CssClass="button1" />&nbsp;&nbsp;
                    <asp:Button ID="exit1" runat="server" Text="Exit" ForeColor="Black" CausesValidation="False"
                        CssClass="button1" />
                </td>
            </tr>
        </table>
        <br />
        <br />
        <center>
            <asp:Label ID="Label5" runat="server" Text="User Authentication Rights" CssClass="head"></asp:Label>
            <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
                border-bottom: #000000 thin ridge;" class="text">
                <tr>
                    <td align="Right">
                        User Name :&nbsp;
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txt_User" runat="server" MaxLength="15" onkeypress="return onlynumeric(event)"
                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="Right">
                        Rights :&nbsp;
                    </td>
                    <td align="left">
                        <asp:RadioButtonList ID="rbl_Update" runat="server">
                            <asp:ListItem Value="S">Super User</asp:ListItem>
                            <asp:ListItem Value="E" Selected="True">Employee User</asp:ListItem>
                            <asp:ListItem Value="D">Department User</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Label ID="Label2" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btn_Update" runat="server" Text="Update" ForeColor="Black" CssClass="button1" />&nbsp;&nbsp;
                        <asp:Button ID="exit2" runat="server" Text="Exit" ForeColor="Black" CausesValidation="False"
                            CssClass="button1" />
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <asp:Label ID="Label6" runat="server" Text="Add / Delete User" CssClass="head"></asp:Label>
            <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
                border-bottom: #000000 thin ridge;" class="text">
                <tr>
                    <td align="Right">
                        User Name :&nbsp;
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txt_UserName" runat="server" MaxLength="15" onkeypress="return onlynumeric(event)"
                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                            Height="20px"></asp:TextBox>
                        <asp:TextBox ID="PWD_ADD" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="Right">
                        Rights :&nbsp;
                    </td>
                    <td align="left">
                        <asp:RadioButtonList ID="rbl_AddDelete" runat="server">
                            <asp:ListItem Value="S">Super User</asp:ListItem>
                            <asp:ListItem Value="E" Selected="True">Employee User</asp:ListItem>
                            <asp:ListItem Value="D">Department User</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Label ID="Label3" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btn_Add" runat="server" Text="Add" ForeColor="Black" CssClass="button1" />&nbsp;&nbsp;
                        <asp:Button ID="bnt_Delete" runat="server" Text="Delete" ForeColor="Black" CssClass="button1" />&nbsp;&nbsp;
                        <asp:Button ID="exit3" runat="server" Text="Exit" ForeColor="Black" CausesValidation="False"
                            CssClass="button1" />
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
        </center>
</asp:Content>
