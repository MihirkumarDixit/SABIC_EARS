<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    Inherits="VBDESK_WEB.tran_leave_sanction" Title="Untitled Page" CodeBehind="tran_leave_sanction.aspx.vb" %>

<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 100%">
        <tr>
            <td align="center" height="50px">
                <asp:Label ID="Label2" runat="server" CssClass="head" Text="Leave Sanction "></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" height="50">
                <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    border-bottom: black 1px solid; width: 70%;">
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Sanctioned Yes :-"></asp:Label>
                        </td>
                        <td align="left">
                            <asp:RadioButton ID="Sanctioned_Y" runat="server" Checked="True" GroupName="Sanctioned_Y"
                                CssClass="text" />
                        </td>
                        <td align="right">
                            <asp:Label ID="Label4" runat="server" CssClass="text" Text="Sanctioned No :-"></asp:Label>
                        </td>
                        <td align="left">
                            <asp:RadioButton ID="Sanctioned_N" runat="server" GroupName="Sanctioned_Y" CssClass="text" />
                        </td>
                        <td align="right">
                            <asp:Label ID="Label5" runat="server" CssClass="text" Text="Employee Code :-"></asp:Label>
                            <asp:TextBox ID="EmployeeCode" runat="server" onkeypress="return onlynumeric(event)"
                                Width="100px"></asp:TextBox>
                            <asp:Button ID="Find" runat="server" Text="Find" CssClass="button1" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" height="50">
                <asp:Button ID="Save" runat="server" Text="Save" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button ID="exit1" runat="server" Text="Exit" CssClass="button1"></asp:Button>
            </td>
        </tr>
        <tr>
            <td align="center" height="30">
                <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red" CssClass="text"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:GridView ID="GV" runat="server" CssClass="text" Width="95%">
                    <HeaderStyle ForeColor="Blue" Font-Bold="False" HorizontalAlign="Center" />
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <%-- <asp:CheckBox ID="cbSelectAll" runat="server" 
                                onclick="CheckAll(this,'CheckBox1');"
                                    Width="50px"></asp:CheckBox>--%>
                                <asp:CheckBox ID="CheckBox2" runat="server" onclick="CheckAll(this,'CheckBox1');"
                                    Width="50px"></asp:CheckBox>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" Width="50px"></asp:CheckBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <RowStyle HorizontalAlign="Center" />
                </asp:GridView>
            </td>
        </tr>
    </table>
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
    </script>
    <%--<center>
        &nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
            border-bottom: black 1px solid;">
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                        border-bottom: black 1px solid;">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                        border-bottom: black 1px solid;">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </center>--%>
</asp:Content>
