<%@ Page Language="VB" AutoEventWireup="false" Inherits="VBDESK_WEB.List" CodeBehind="List.aspx.vb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <title>List of Records</title>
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

<body onload="maximizeWindow();clock();" style="background: url(images/img02.gif) repeat-x;">
    <form id="form1" runat="server">
        <div>
            <center>
                <table style="width: 100%; height: 100%">
                    <tr>
                        <td align="center" colspan="5" style="height: 33%">
                            <asp:Label ID="Label1" runat="server" Text="Employee Attendance System" CssClass="top_head"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:LinkButton ID="LinkButton1" runat="server" Font-Bold="true" CssClass="text">Back
                            </asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <center>
                                <div id="G" style="height: auto; width: auto; overflow: auto;">
                                    <%--  <asp:GridView ID="GV" runat="server" ShowFooter="True" Width="780px" Height="100px" PageSize="40" CssClass="text" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" >
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle ForeColor="White"  Font-Bold="True" BackColor="#006699" Height="35px"/>
                        <Columns>
                            <asp:CommandField SelectText="Detail" ShowSelectButton="True"/>
                        </Columns>
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" Height="30px" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>--%>
                                    <asp:GridView ID="GV" runat="server" ShowFooter="True" Width="780px" Height="100px" PageSize="40" CssClass="text">
                                        <HeaderStyle ForeColor="orange" Font-Bold="False" Height="30px" />
                                        <Columns>
                                            <asp:CommandField SelectText="Detail" ShowSelectButton="True" />
                                        </Columns>
                                        <RowStyle Height="30px" />
                                    </asp:GridView>
                                </div>
                            </center>
                        </td>
                    </tr>
                </table>
            </center>
            <center>
                &nbsp;</center>
        </div>
    </form>
</body>
</html>
