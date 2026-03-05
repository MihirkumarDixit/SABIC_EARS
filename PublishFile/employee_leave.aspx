<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.employee_leave" title="Untitled Page" Codebehind="employee_leave.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
function validate(){
}
function onlyalphanumeric(e){
    var keynum;
    var keychar;
    var numcheck;
    if(event){
      keynum = e.keyCode;
    }
    else if(e.which){
      keynum = e.which;
    }
    keychar = String.fromCharCode(keynum);
    numcheck = /^([A-Za-z0-9 ]*)$/;
    return numcheck.test(keychar);
}
function onlynumeric(e){
    var keynum;
    var keychar;
    var numcheck;
    if(event){
        keynum = e.keyCode;
    }
    else if(e.which){
        keynum = e.which;
    }
    keychar = String.fromCharCode(keynum);
    numcheck = /^([0-9]*)$/;
    return numcheck.test(keychar);
}
</script>
<center><strong><span style="text-decoration: underline; text-transform: uppercase;">Employee
    leave entry</span></strong></center>
<center>&nbsp;</center>
    <center>
        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
            <tr>
                <td>
                    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                        <tr>
                            <td align="left" >Employee Code :</td>
                            <td align="left">
                                <asp:TextBox ID="EMP_CODE" runat="server" onkeypress="return onlynumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" ReadOnly="True" ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Bold="True" Font-Size="X-Large"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" >&nbsp;Employee Name :</td>
                            <td >
                                <asp:TextBox ID="EMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" ></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
    <tr>
        <td >
            <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td style="height: 26px; width: 105px;" align="left">Form No :</td>
                    <td style="height: 26px;" align="left">
                        <asp:TextBox ID="FRM_NO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ></asp:TextBox>&nbsp;
                    </td>
                    <td align="left" style="height: 26px">Applied Date :</td>
                    <td align="left" style="height: 26px">
                        <asp:TextBox ID="APPL_DATE" runat="server" Enabled="False" Font-Bold="True" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="height: 29px; width: 105px;" align="left">From Date :</td>
                    <td align="left" style="height: 29px;">
                        <eo:DatePicker ID="FROM_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" AutoPostbackOnSelect="True" Enabled="False">
                            <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                            <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                            <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                            <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                            <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                            <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                            <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                            <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                            <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                        </eo:DatePicker>&nbsp;
                    </td>
                    <td align="left" style="height: 29px;">To Date :</td>
                    <td align="left" style="height: 29px">
                        <eo:DatePicker ID="TO_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" AutoPostbackOnSelect="True" Enabled="False">
                            <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                            <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                            <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                            <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                            <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                            <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                            <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                            <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                            <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                        </eo:DatePicker>&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 105px">Leave :</td>
                    <td align="left">
                        <asp:DropDownList ID="LEAVE_CODE" runat="server" Enabled="False" Width="120px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" AutoPostBack="True" ></asp:DropDownList>
                    </td>
                    <td align="left">Half :</td>
                    <td align="left">
	                    <asp:DropDownList ID="HALF" runat="server" Width="100px" Enabled="False" AutoPostBack="True" >
                            <asp:ListItem Value="0" Text="Full Day"></asp:ListItem>
                            <asp:ListItem Value="1" Text="1st Half"></asp:ListItem>
                            <asp:ListItem Value="2" Text="2nd Half"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 105px">Applied :</td>
                    <td align="left">
                        <asp:TextBox ID="APPLIED" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ></asp:TextBox>
                    </td>
                    <td align="left">Posted :</td>
                    <td align="left">
                        <asp:TextBox ID="POSTED" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 105px">Remark :</td>
                    <td align="left" colspan="2">
                        <asp:TextBox ID="REMARK" runat="server" onkeypress="return onlyalphanumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" Width="95%" ></asp:TextBox>
                    </td>
                    <td align="left">
                        <asp:CheckBox ID="SANCTIONED" runat="server" Text="  Sanctioned" Enabled="False" Visible="False" />
                    </td>
                    <td align="right">
                        <asp:LinkButton ID="WO_List" runat="server" Font-Bold="True" Font-Underline="True" Enabled="False" Visible="False">WO List</asp:LinkButton>
                    </td>                    
                </tr>
                <tr>
                    <td align="center" colspan="12">
                        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                            <tr>
                                <td colspan="12">-: Employee Leave Balace :-</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="LB1" runat="server" Text="LB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LB2" runat="server" Text="LB2" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LB3" runat="server" Text="LB3" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LB4" runat="server" Text="LB4" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LB5" runat="server" Text="LB5" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LB6" runat="server" Text="LB6" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB1" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB2" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB3" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB4" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB5" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="LWB6" runat="server" Text="LWB1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="BL1" runat="server" Text="BL1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="BL2" runat="server" Text="BL2" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="BL3" runat="server" Text="BL3" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="BL4" runat="server" Text="BL4" BorderWidth="1px" Width="50px"></asp:Label>
                                    </td>
                                <td>
                                    <asp:Label ID="BL5" runat="server" Text="BL5" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="BL6" runat="server" Text="BL6" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="12">
                        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                            <tr>
                                <td colspan="12">-: Punch Details :-</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label7" runat="server" Text="PunchDate" BorderWidth="1px" Width="100px"></asp:Label>
                                </td>                            
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Punch1" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text="Punch2" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Punch3" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Punch4" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label5" runat="server" Text="Punch5" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label6" runat="server" Text="Punch6" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="O_PunchDate" runat="server" BorderWidth="1px" Width="100px"></asp:Label>
                                </td>                            
                                <td>
                                    <asp:Label ID="O_Punch1" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="O_Punch2" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="O_Punch3" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="O_Punch4" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                    </td>
                                <td>
                                    <asp:Label ID="O_Punch5" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="O_Punch6" runat="server" BorderWidth="1px" Width="50px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="border-bottom-width: thick;" visible="true">
                        <asp:Label ID="lbl_Info2" runat="server" ForeColor="green" Text="Only pending / rejected leave form are shown for view / edit." ></asp:Label>
                    </td>
                </tr>              
                <tr>
                    <td colspan="6" style="border-bottom-width: thick;" visible="true">
                        <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="green" Text="List of Leave Entry can only show last 3-months of data from current month." ></asp:Label>
                        <asp:Label id="Label32" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </td>
                </tr>

            </table>
        </td>
    </tr>
</table>
<br />
<table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
    <tr>
        <td>
            &nbsp;&nbsp;&nbsp;
            <asp:Button id="Add" runat="server" Text="Add" Width="80px"></asp:Button>&nbsp;&nbsp;&nbsp;
            <asp:Button id="Edit" runat="server" Text="Edit" Width="80px"></asp:Button>&nbsp;&nbsp;&nbsp;
            <asp:Button id="Revert" runat="server" Text="Revert" Width="80px"></asp:Button>&nbsp;&nbsp;&nbsp;
            <asp:Button id="Save" runat="server" Text="Save" Width="80px" Enabled="False"></asp:Button>&nbsp;&nbsp;&nbsp;
            <asp:Button id="List1" runat="server" Text="List" Width="80px"></asp:Button>&nbsp;&nbsp;&nbsp;
            <asp:Button id="exit1" runat="server" Text="Exit" Width="80px" CausesValidation="False"></asp:Button>
        </td>
    </tr>
</table>
<%--    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>--%>
</center>
</asp:Content>