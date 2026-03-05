<%@ Page Language="VB" AutoEventWireup="false" Inherits="VBDESK_WEB.List_Wo" Codebehind="List_Wo.aspx.vb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head>
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <title>List of Records</title>
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <link href="default.css" rel="stylesheet" type="text/css" />
        <script type="text/javascript">
        function clock(){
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
        function maximizeWindow(){
            if (window.screen){
                this.moveTo(0, 0);
                this.resizeTo(screen.availWidth,screen.availHeight)
            }
        }
    </script>
</head>

<body onload="maximizeWindow();clock();" style="background: url(images/img02.gif) repeat-x;" >
    <form id="form1" runat="server">
        <div>
            <center>
            <table style="width: 100%; height: 100%">
            <tr>
                <td align="center" colspan="5" style="height: 33%">
                    <asp:Label ID="Label1" runat="server" Font-Size="X-Large" Text="Attendance Recording System "></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                <asp:LinkButton ID="LinkButton1" runat="server"  Font-Bold="true">Back
                </asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                <center >
                    <div id="G" style="height: auto; width:auto;overflow: auto;">
                        <asp:GridView ID="GV" runat="server" ShowFooter="True" Width="780px" Height="80px" PageSize="40" >
                        <HeaderStyle ForeColor="#972296" Font-Bold="False"/>
                        <Columns>
                            <asp:CommandField SelectText="Detail" ShowSelectButton="True"/>
                        </Columns>
                        </asp:GridView>
                    </div>
                    </center> 
                </td>
            </tr>
            </table>
            </center>
            <center>
                <table>
                    <tr>
                        <td style="bottom:15px;" align="center" colspan="6">
                            <p id="legal3" style="font-size:smaller;">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/images/Access log.GIF" Height="40px" Width="80px"/>
                            Copyright &copy; ISO 9001:2000 All Rights Reserved. Designed by
                            <a href="http://www.accesscomputech.in/" target="_blank" style="left:0px; bottom: 0px; color:Blue ">AccessComputech.Pvt.Ltd.</a></p>
                        </td>
                    </tr>
                </table>
            </center>
        </div>
    </form>
</body>
</html>