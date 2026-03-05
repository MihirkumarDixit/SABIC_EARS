<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_leave" Title="Untitled Page" CodeBehind="mst_leave.aspx.vb" %>

<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        function validate() {
        }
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
            numcheck = /^([A-Za-z0-9 ]*)$/;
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
        function onlyalphanumeric2(e) {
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
            numcheck = /^([A-Za-z0-9 .]*)$/;
            return numcheck.test(keychar);
        }
    </script>

    <center>
        <asp:Label ID="Label9" runat="server" CssClass="head" Text="Leave Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td align="left">
                    <asp:Label ID="Label1" runat="server" CssClass="text" Text="Leave Code :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="LEAVE_CODE" onkeypress="return onlyalphanumeric2(event)" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" Width="100px" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="LEAVE_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td align="left">
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="Leave Name :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="LEAVE_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="LEAVE_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Maximum Apply :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="LEAVE_MAX" onkeypress="return onlynumeric(event)" runat="server" Enabled="False" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" Width="100px" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="LEAVE_MAX" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td align="left">
                    <asp:Label ID="Label4" runat="server" CssClass="text" Text="Minimum Apply :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="LEAVE_MIN" runat="server" Enabled="False" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" Width="100px" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="LEAVE_MIN" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="2">
                    <asp:Label ID="Label5" runat="server" CssClass="text" Text="Leave Without Balance :"></asp:Label>
                    <asp:CheckBox ID="LWB" runat="server" Enabled="False" AutoPostBack="True" CssClass="text"></asp:CheckBox>
                </td>
                <td></td>
                <td></td>
            </tr>

            <tr>
                <td colspan="4">
                    <br />
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                        <tr>
                            <td>
                                <asp:Label ID="Label6" runat="server" CssClass="text" Text="Yearly Leave : "
                                    Visible="False"></asp:Label>
                                <asp:CheckBox ID="YEARLY_LEAVE" runat="server" Enabled="False" CssClass="text"
                                    Visible="False"></asp:CheckBox>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label7" runat="server" CssClass="text" Text="Leave Max. Bal. :"
                                    Visible="False"></asp:Label>
                                <asp:TextBox ID="MAX_BAL" onkeypress="return onlynumeric(event)" runat="server"
                                    Enabled="False"
                                    onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    MaxLength="4" Width="80px" AutoCompleteType="Disabled" Visible="False" CssClass="text"></asp:TextBox>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label8" runat="server" CssClass="text"
                                    Text="Yearly Leave Month :" Visible="False"></asp:Label>
                                <asp:TextBox ID="LV_MONTH" onkeypress="return onlynumeric(event)"
                                    runat="server" Enabled="False"
                                    onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    MaxLength="2" Width="80px" AutoCompleteType="Disabled" Visible="False" CssClass="text">1</asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                        <tr>
                            <td>
                                <asp:RadioButton ID="PR_EQU" runat="server" Text="Treated as Present"
                                    Enabled="False" GroupName="leave" ValidationGroup="leave" AutoPostBack="True"
                                    CssClass="text" />
                            </td>
                            <td>
                                <asp:RadioButton ID="AB_EQU" runat="server" Text="Leave without Pay" Enabled="False" GroupName="leave" ValidationGroup="leave" AutoPostBack="True" CssClass="text" />
                            </td>
                            <td align="center">
                                <asp:RadioButton ID="LV_EQU" runat="server" Text="Lay Off/Power Off" Enabled="False" ValidationGroup="leave" Visible="False" CssClass="text" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <br />
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" width="100%">
                        <tr>
                            <td align="left" style="height: 22px">
                                <asp:RadioButton ID="WO_CLUB" runat="server" Text="Leave on either side will not lapse WO " GroupName="WO_CLUB" Enabled="False" CssClass="text" />
                            </td>
                            <td align="left" style="height: 22px">
                                <asp:RadioButton ID="WO_COVER" runat="server" Text="Leave on both side will lapse WO " GroupName="WO_CLUB" Enabled="False" CssClass="text" />
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <asp:RadioButton ID="PH_CLUB" runat="server" Text="Leave on either side will not lapse PH " GroupName="PH_CLUB" Enabled="False" CssClass="text" />
                            </td>
                            <td align="left">
                                <asp:RadioButton ID="PH_COVER" runat="server" Text="Leave on both side will lapse PH " GroupName="PH_CLUB" Enabled="False" CssClass="text" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <br />
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
                        <tr>
                            <td align="left" colspan="4">
                                <asp:CheckBox ID="CLUB" runat="server" Text="This can be club with other leave" AutoPostBack="True" Width="100%" Enabled="False" CssClass="text" />
                            </td>
                        </tr>
                        <tr>
                            <td rowspan="2">Leave<br />
                                <asp:ListBox ID="ListBox1" runat="server" Width="80px" Height="150px" Enabled="False" CssClass="text"></asp:ListBox>
                            </td>
                            <td rowspan="0">
                                <asp:Button ID="Button1" runat="server" Text=">" Font-Names="Arial Rounded MT Bold" Font-Size="Medium" Width="25px" Enabled="False" />
                            </td>
                            <td rowspan="2">Can't be Club with<br />
                                <asp:ListBox ID="ListBox2" runat="server" Width="80px" Height="150px" Enabled="False" CssClass="text"></asp:ListBox>
                            </td>
                        </tr>
                        <tr>
                            <td rowspan="0">
                                <asp:Button ID="Button3" runat="server" Text="<" Font-Names="Arial Rounded MT Bold" Font-Size="Medium" Width="25px" Enabled="False" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="CLUB_LST" runat="server" Visible="False" CssClass="text"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <center>&nbsp;</center>
        <center>
            <uc1:btnctrl ID="btnctrl" runat="server" />
        </center>
    </center>
</asp:Content>
