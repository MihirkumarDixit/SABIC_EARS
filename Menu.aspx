<%@ Page Language="VB" AutoEventWireup="false" Inherits="VBDESK_WEB.Menu" CodeBehind="Menu.aspx.vb" %>

<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <!-- Mimic Internet Explorer 9 -->
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE9" />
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
        function maximizeWindow() {
            if (window.screen) {
                this.moveTo(0, 0);
                this.resizeTo(screen.availWidth, screen.availHeight)
            }
        }
        function head_title() {
            document.title = "Employee Attendance Recording System"
        }
    </script>
</head>
<body onload="maximizeWindow();head_title();" style="overflow: hidden;">
    <form id="form1" runat="server">
    <div style="text-align: center">
        <table style="width: 100%">
            <tr>
                <td style="height: 50px">
                    <asp:Label ID="Label1" runat="server" CssClass="top_head" Text="Employee Attendance System"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <eo:Menu ID="Menu2" runat="server" ControlSkinID="None" Width="700px" RaisesServerEvent="True"
                        CssFile="" Style="text-align: center">
                        <LookItems>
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
                        <TopGroup ItemSpacing="50" Style-CssText="PADDING-RIGHT: 5px; PADDING-LEFT: 5px; FONT-WEIGHT: normal; FONT-SIZE: 15px; BACKGROUND-IMAGE: url(00000200); PADDING-BOTTOM: 5px; COLOR: white; PADDING-TOP: 5px; FONT-FAMILY: Verdana; TEXT-ALIGN: left">
                            <Items>
                                <eo:MenuItem LeftIcon-Url="00000201" Text-Html="Master">
                                    <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana">
                                        <Items>
                                            <eo:MenuItem Text-Html="Location Master" NavigateUrl="~/mst_location.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Category Master" NavigateUrl="~/mst_category.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Designation Master" NavigateUrl="~/mst_designation.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Department Master" NavigateUrl="~/mst_dept.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Grade Master" NavigateUrl="~/mst_grade.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Area Master" NavigateUrl="~/mst_area.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="SBU Master" NavigateUrl="~/mst_sbu.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Leave Master" NavigateUrl="~/mst_leave.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Shift Master" NavigateUrl="~/mst_shift.aspx" LeftIcon-Url="00103039">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Reader Location Master" NavigateUrl="~/mst_readerloc.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Company Master" NavigateUrl="~/mst_company.aspx" LeftIcon-Url="00030402">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Holiday Master" NavigateUrl="~/mst_holiday.aspx" LeftIcon-Url="00103058">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Shift Pattern Master" NavigateUrl="~/mst_shiftpat.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Employee Master" NavigateUrl="~/mst_emp.aspx" LeftIcon-Url="00103056">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                        </Items>
                                    </SubMenu>
                                </eo:MenuItem>
                                <eo:MenuItem LeftIcon-Url="00000202" Text-Html="Transactions">
                                    <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana">
                                        <Items>
                                            <eo:MenuItem Text-Html="Manual Punch Entry" NavigateUrl="~/tran_manualpunch.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="WO/PH Change" NavigateUrl="~/tran_wo_phchange.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="OT  Authorisation" NavigateUrl="~/tran_ot_authrization.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Schedule Edit" NavigateUrl="~/tran_scheduledit.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Shift Change" NavigateUrl="~/tran_shiftchange.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Shift Pattern Change" NavigateUrl="~/tran_shiftpat_change.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Shift Upload" NavigateUrl="~/tran_shift_upload.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Emp Rdr Allocation" NavigateUrl="~/tran_emp_reader.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Employee Information Updation" NavigateUrl="~/tran_emp_updt.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Leave Credit" NavigateUrl="~/tran_leave_credit.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Leave Debit" NavigateUrl="~/tran_leave_debit.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Leave Entry" NavigateUrl="~/tran_leave.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Leave Sanction" NavigateUrl="~/tran_leave_sanction.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem IsSeparator="True">
                                            </eo:MenuItem>
                                        </Items>
                                    </SubMenu>
                                </eo:MenuItem>
                                <eo:MenuItem LeftIcon-Url="00101005" Text-Html="Reports">
                                    <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana">
                                        <Items>
                                            <eo:MenuItem Text-Html="Machine Status" Value="Machine Status">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Master" NavigateUrl="~/mstrpt.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Transaction" Value="Transaction">
                                                <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana">
                                                    <Items>
                                                        <eo:MenuItem Text-Html="Daily Attendance Report" Value="Daily Attendance Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Punch Data Report" Value="Punch Data Report">
                                                        </eo:MenuItem>
                                                        <%--<eo:MenuItem Text-Html="All Punch Report" Value="All Punch Report"></eo:MenuItem>--%>
                                                        <eo:MenuItem Text-Html="Overtime Report" Value="Daily Overtime Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Late Come Report" Value="Late Come Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Early Going Report" Value="Early Going Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Absent Report" Value="Absent Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Leave Wise Report" Value="Leave Wise Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Absenteeism Report" Value="Absenteeism Report">
                                                        </eo:MenuItem>
                                                        <eo:MenuItem Text-Html="Schedule Not Found" Value="Schedule Not Found">
                                                        </eo:MenuItem>
                                                         <eo:MenuItem Text-Html="Global format Employee Attendance" Value="Global format Employee Attendance">
                                                        </eo:MenuItem>
                                                    </Items>
                                                </SubMenu>
                                            </eo:MenuItem>
                                        </Items>
                                    </SubMenu>
                                </eo:MenuItem>
                                <eo:MenuItem LeftIcon-Url="00000203" Text-Html="Administration">
                                    <SubMenu Style-CssText="FONT-SIZE: small; FONT-FAMILY: Verdana">
                                        <Items>
                                            <eo:MenuItem Text-Html="Schedule Generate" NavigateUrl="~/Schedule_Generate.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Ars Process" NavigateUrl="~/Ars_Process.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Change Password" NavigateUrl="~/change_password.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="User Admin" NavigateUrl="~/user_admin.aspx">
                                            </eo:MenuItem>
                                            <eo:MenuItem Text-Html="Logout" Value="Logout" LeftIcon-Url="00030505" NavigateUrl="~/LogOut.aspx">
                                            </eo:MenuItem>
                                        </Items>
                                    </SubMenu>
                                </eo:MenuItem>
                            </Items>
                        </TopGroup>
                    </eo:Menu>
                </td>
            </tr>
            <tr>
                <td style="height: 250px">
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Image ID="Image1" runat="server" Height="250px" ImageUrl="~/images/sabic_1.png"
                        Width="100%" />
                </td>
            </tr>
            <tr>
                <td class="text">
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
