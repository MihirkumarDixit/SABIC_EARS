<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="MachineStatus.aspx.vb"
    Inherits="VBDESK_WEB.MachineStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Machine Info</title>
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <link href="default.css" rel="stylesheet" type="text/css" />
    <link href="style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function clock() {
            var date = new Date()
            var year = date.getYear()
            var month = date.getMonth()
            var day = date.getDate()
            var hour = date.getHours()
            var minute = date.getMinutes()
            var second = date.getSeconds()
            var months = new Array("January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December")
            var monthname = months[month]
            if (hour > 12) {
                hour = hour - 12
            }
            if (minute < 10) {
                minute = "0" + minute
            }
            if (second < 10) {
                second = "0" + second
            }
            document.title = "      " + monthname + " - " + day + ", " + year + " - " + hour + ":" + minute + ":" + second
            setTimeout("clock()", 1000)
        }
        function maximizeWindow() {
            if (window.screen) {
                this.moveTo(0, 0);
                this.resizeTo(screen.availWidth, screen.availHeight)
            }
        }
    </script>
</head>
<body onload="maximizeWindow();clock();">
    <form id="form1" runat="server">
        <div>
            <center>
                <table style="top: 0px;">
                    <tr>
                        <td align="center" colspan="5" style="height: 50px;">
                            <asp:Label ID="Label1" runat="server" Text="Attendance Recording System" CssClass="head"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table align="right">
                    <tr>
                        <td>
                            <asp:LinkButton ID="LinkButton1" runat="server" Font-Bold="True" ForeColor="#255068">Back</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </center>
            <center>
                <asp:Menu ID="Menu1" Width="80%" runat="server" Orientation="Horizontal" StaticEnableDefaultPopOutImage="False"
                    OnMenuItemClick="Menu1_MenuItemClick" Font-Bold="True" Font-Size="Medium" BackColor="#FFFBD6"
                    DynamicHorizontalOffset="2" Font-Names="Verdana" ForeColor="#255068" StaticSubMenuIndent="10px"
                    Font-Overline="False" Font-Underline="True" CssClass="text">
                    <Items>
                        <asp:MenuItem Text="Connected" Value="0"></asp:MenuItem>
                        <asp:MenuItem Text="Disconnected" Value="1"></asp:MenuItem>
                    </Items>
                    <StaticMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
                    <DynamicHoverStyle BackColor="#990000" />
                    <DynamicMenuStyle BackColor="#FFFBD6" />
                    <StaticSelectedStyle BackColor="#FFCC66" ForeColor="Black" />
                    <DynamicSelectedStyle BackColor="#FFCC66" ForeColor="Yellow" />
                    <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
                    <StaticHoverStyle BackColor="#990000" ForeColor="White" />
                </asp:Menu>
            </center>
            <center>
                <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                    <asp:View ID="View" runat="server">
                        <table class="text">
                            <tr align="center" style="font-size: larger; color: Green;">
                                <td>Connected Readers
                                </td>
                            </tr>
                        </table>
                        <div id="G" style="overflow: hidden;">
                            <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" Width="100%"
                                Style="text-align: center" DataMember="DefaultView" ShowFooter="True" GridLines="None"
                                AutoGenerateColumns="False" CssClass="text">
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#EFF3FB" />
                                <EditRowStyle BackColor="#2461BF" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField DataField="SRNO" HeaderText="Sr No." SortExpression="SRNO" />
                                   <%-- <asp:BoundField DataField="IPADDRESS" HeaderText="IP Address" SortExpression="IPADDRESS" />--%>
                                    <asp:BoundField DataField="LOCATION" HeaderText="Description" SortExpression="LOCATION" />
                                    <asp:BoundField DataField="Type" HeaderText="Type" SortExpression="Type" />
                                    <asp:BoundField DataField="C_STATUS" HeaderText="Connection Status" SortExpression="C_STATUS">
                                        <ItemStyle Font-Bold="True" ForeColor="Green" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="L_STATUS" HeaderText="Recorder Status" SortExpression="L_STATUS" />
                                    <asp:BoundField DataField="R_STATUS" HeaderText="Data Status" SortExpression="R_STATUS" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:View>
                    <asp:View ID="View1" runat="server">
                        <table class="text">
                            <tr align="center" style="font-size: larger; color: Green; width: 400px;">
                                <td>Disconnected Readers
                                </td>
                            </tr>
                        </table>
                        <div id="G2" style="overflow: hidden;">
                            <asp:GridView ID="GridView2" runat="server" CellPadding="4" ForeColor="#333333" Width="100%"
                                Style="text-align: center" DataMember="DefaultView" ShowFooter="True" GridLines="None"
                                AutoGenerateColumns="False" CssClass="text">
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#EFF3FB" />
                                <EditRowStyle BackColor="#2461BF" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField DataField="SRNO" HeaderText="Sr No." SortExpression="SRNO" />
                                   <%-- <asp:BoundField DataField="IPADDRESS" HeaderText="IP Address" SortExpression="IPADDRESS" />--%>
                                    <asp:BoundField DataField="LOCATION" HeaderText="Description" SortExpression="LOCATION" />
                                    <asp:BoundField DataField="Type" HeaderText="Type" SortExpression="Type" />
                                    <asp:BoundField DataField="C_STATUS" HeaderText="Connection Status" SortExpression="C_STATUS">
                                        <ItemStyle Font-Bold="True" ForeColor="Red" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="L_STATUS" HeaderText="Recorder Status" SortExpression="L_STATUS" />
                                    <asp:BoundField DataField="R_STATUS" HeaderText="Data Status" SortExpression="R_STATUS" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:View>
                    <%--<asp:View ID="View2" runat="server"  > 
                    <table ><tr align="center" style="font-size :larger ; color:Green; width:400px; "><td>ALL Readers</td></tr></table>
                    <div id="Div1" style="overflow:hidden;" >
                        <asp:GridView ID="GridView3" runat="server" CellPadding="4" ForeColor="#333333" Width="100%" style="text-align:center" DataMember="DefaultView" ShowFooter="True" GridLines="None" AutoGenerateColumns="False" DataSourceID="SqlDataSource3">
                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <RowStyle BackColor="#EFF3FB" />
                            <EditRowStyle BackColor="#2461BF" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField DataField="SRNO" HeaderText="Sr No." SortExpression="SRNO" />
                                <asp:BoundField DataField="IPADDRESS" HeaderText="IP Address" SortExpression="IPADDRESS" />
                                <asp:BoundField DataField="LOCATION" HeaderText="Description" SortExpression="LOCATION" />
                                <asp:BoundField DataField="C_STATUS" HeaderText="Connection Status" SortExpression="C_STATUS" />
                                <asp:BoundField DataField="L_STATUS" HeaderText="Recorder Status" SortExpression="L_STATUS" />
                                <asp:BoundField DataField="R_STATUS" HeaderText="Data Status" SortExpression="R_STATUS" />
                                <asp:BoundField DataField="RDRLOC_CODE" HeaderText="ReaderLoc Code" SortExpression="RDRLOC_CODE" />
                                <asp:BoundField DataField="LOC_CODE" HeaderText="Block Code" SortExpression="LOC_CODE" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <asp:SqlDataSource id="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionStringBHEL %>" ProviderName="System.Data.OracleClient" >
                    </asp:SqlDataSource>
                </asp:View>--%>
                </asp:MultiView>
            </center>
        </div>
    </form>
</body>
</html>
