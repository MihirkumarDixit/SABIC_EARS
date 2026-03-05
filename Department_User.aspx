<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Department_User.aspx.vb" Inherits="VBDESK_WEB.Department_User" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <title>Attendance System</title>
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
        function maximizeWindow(){
            if (window.screen) {
                this.moveTo(0, 0);
                this.resizeTo(screen.availWidth,screen.availHeight)
            }
        }
        function head_title() {
            document.title = "Employee Attendance Recording System"
        }
    </script>
</head>
<body onload="maximizeWindow();head_title();" style="overflow:hidden;">
    <form id="Shift_User" runat="server" >
        <div style="text-align: center">
            <table style="width: 100%">
                <tr>
                    <td align="center" style="height: 50px">
                        <asp:Label ID="Label1" runat="server" CssClass="top_head" Text="Employee Attendance System"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center">
                        <eo:Menu ID="Menu2" runat="server" ControlSkinID="None" Width="600px" RaisesServerEvent="True" CssFile=""><LookItems>
                            <eo:MenuItem HoverStyle-CssText="border-bottom-color:#255068;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#255068;border-left-style:solid;border-left-width:1px;border-right-color:#255068;border-right-style:solid;border-right-width:1px;border-top-color:#255068;border-top-style:solid;border-top-width:1px;padding-bottom:3px;padding-left:4px;padding-right:4px;padding-top:3px;"
                                Image-HoverUrl="00000210" Image-Mode="ItemBackground" Image-Url="Blank" ItemID="_TopLevelItem"
                                NormalStyle-CssText="padding-bottom:4px;padding-left:5px;padding-right:5px;padding-top:4px;">
                                <SubMenu ItemSpacing="2" LeftIconCellWidth="28" SideImage="00000209" Style-CssText="background-color:#f1f1f1;border-bottom-color:#979797;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#979797;border-left-style:solid;border-left-width:1px;border-right-color:#979797;border-right-style:solid;border-right-width:1px;border-top-color:#979797;border-top-style:solid;border-top-width:1px;cursor:hand;font-family:Verdana;font-size:8pt;padding-bottom:2px;padding-left:2px;padding-right:2px;padding-top:2px;">
                                </SubMenu>
                            </eo:MenuItem>
                            <eo:MenuItem IsSeparator="True" ItemID="_Separator" NormalStyle-CssText="margin-left: 28px; width: 1px; height: 1px; background-color: #e0e0e0;">
                            </eo:MenuItem>
                            <eo:MenuItem Height="24" HoverStyle-CssText="border-right: #a8d8eb 1px solid; padding-right: 4px; border-top: #a8d8eb 1px solid; padding-left: 1px; padding-bottom: 1px; border-left: #a8d8eb 1px solid; padding-top: 1px; border-bottom: #a8d8eb 1px solid"
                                Image-HoverUrl="00000204" Image-Mode="ItemBackground" Image-Url="Blank" ItemID="_Default"
                                NormalStyle-CssText="padding-right: 5px; padding-left: 2px; padding-bottom: 2px; padding-top: 2px;"
                                Text-Padding-Right="30">
                                <SubMenu ItemSpacing="2" LeftIconCellWidth="28" SideImage="00000209" Style-CssText="background-color:#f1f1f1;border-bottom-color:#979797;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#979797;border-left-style:solid;border-left-width:1px;border-right-color:#979797;border-right-style:solid;border-right-width:1px;border-top-color:#979797;border-top-style:solid;border-top-width:1px;cursor:hand;font-family:Verdana;font-size:8pt;padding-bottom:2px;padding-left:2px;padding-right:2px;padding-top:2px;">
                                </SubMenu>
                            </eo:MenuItem>
                        </LookItems>
                        
                        <TopGroup ItemSpacing="50" Style-CssText="PADDING-RIGHT: 5px; PADDING-LEFT: 5px; FONT-WEIGHT: normal; FONT-SIZE: 15px; BACKGROUND-IMAGE: url(00000200); PADDING-BOTTOM: 5px; COLOR: white; PADDING-TOP: 5px; FONT-FAMILY: Verdana; TEXT-ALIGN: left"><Items>
                        <eo:MenuItem LeftIcon-Url="00000202" Text-Html="Transactions">
                            <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana"><Items>
                                <eo:MenuItem Text-Html="Manual Punch Entry"  NavigateUrl="~/tran_manualpunch.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="WO/PH Change"  NavigateUrl="~/tran_wo_phchange.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="OT  Authorisation"  NavigateUrl="~/tran_ot_authrization.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="Shift Change"  NavigateUrl="~/tran_shiftchange.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="Shift Request Approval"  NavigateUrl="~/tran_Shift_Approval.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="Punch Regularization"  NavigateUrl="~/tran_miss_punch_approval.aspx"></eo:MenuItem>
                               
                            </Items>
                            </SubMenu>
                        </eo:MenuItem>
                        
                        <eo:MenuItem LeftIcon-Url="00101005" Text-Html="Reports">
                        <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana"><Items>
                            <eo:MenuItem Text-Html="Daily Attendance Report" Value="Daily Attendance Report"></eo:MenuItem>
                            <eo:MenuItem Text-Html="Punch Data Report" Value="Punch Data Report"></eo:MenuItem>
                            <eo:MenuItem Text-Html="Daily Overtime Report" Value="Daily Overtime Report"></eo:MenuItem>
                            <eo:MenuItem Text-Html="Late Come Report" Value="Late Come Report"></eo:MenuItem>
                            <eo:MenuItem Text-Html="Absent Report" Value="Absent Report"></eo:MenuItem>
                            </Items>
                        </SubMenu>
                        </eo:MenuItem>
                        <eo:MenuItem LeftIcon-Url="00000203" Text-Html="Administration">
                            <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana"><Items>
                                <eo:MenuItem Text-Html="Change Password" NavigateUrl="~/change_password.aspx"></eo:MenuItem>
                                <eo:MenuItem Text-Html="Logout" Value="Logout" LeftIcon-Url="00030505" NavigateUrl="~/LogOut.aspx"></eo:MenuItem>
                            </Items>
                            </SubMenu>
                        </eo:MenuItem>
                        </Items>
                        </TopGroup>
                        </eo:Menu>
                    </td>
                </tr>
                <tr>
                    <td align="center" style="height: 250px">
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Image ID="Image1" runat="server" Height="200px" ImageUrl="~/images/sabic_1.png"
                            Width="100%" /></td>
                </tr>
            </table>
        </div>
</form>
</body>
</html>
