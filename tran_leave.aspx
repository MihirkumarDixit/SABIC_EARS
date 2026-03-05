<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    Inherits="VBDESK_WEB.tran_leave" Title="Untitled Page" CodeBehind="tran_leave.aspx.vb" %>

<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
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
    </script>
    <center>
        <asp:Label ID="Label21" runat="server" CssClass="head" Text="Leave Entry"></asp:Label>&nbsp;</center>
    <center>
    </center>
    <center>
        <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
            border-bottom: black 1px solid; width: 80%;" align="center">
            <tr>
                <td align="center">
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                        border-bottom: black 1px solid; width: 100%;">
                        <tr>
                            <td align="right" width="20%">
                                <asp:Label ID="Label8" runat="server" CssClass="text" Text="Employee Code :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="EMP_CODE" runat="server" onkeypress="return onlynumeric(event)"
                                    onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    AutoPostBack="True" CssClass="ctr"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*"
                                    ControlToValidate="EMP_CODE" Font-Bold="True" Font-Size="X-Large"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" width="20%">
                                &nbsp;<asp:Label ID="Label9" runat="server" CssClass="text" Text="Employee Name :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="EMP_NAME" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    Enabled="False" CssClass="ctr"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                        border-bottom: black 1px solid; width: 100%;">
                        <tr>
                            <td align="right" width="15%" height="30">
                                <asp:Label ID="Label10" runat="server" CssClass="text" Text="Form No :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="FRM_NO" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    Enabled="False" CssClass="ctr"></asp:TextBox>&nbsp;
                            </td>
                            <td align="right" width="15%">
                                <asp:Label ID="Label11" runat="server" CssClass="text" Text="Applied Date :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="APPL_DATE" runat="server" Enabled="False" Font-Bold="True" CssClass="ctr"></asp:TextBox>
                            </td>
                            <td align="right" width="10%">
                                <asp:LinkButton ID="LeaveRules" runat="server" Font-Bold="True" Font-Underline="True"
                                    Enabled="False" Visible="False">Leave Rules</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="15%" height="30">
                                <asp:Label ID="Label12" runat="server" CssClass="text" Text="From Date :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <eo:DatePicker ID="FROM_DATE" runat="server" ControlSkinID="None" DayCellHeight="16"
                                    DayCellWidth="24" DisabledDates="" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203"
                                    PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205"
                                    TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206"
                                    Width="120px" PickerFormat="dd/MM/yyyy" AutoPostbackOnSelect="True" Enabled="False">
                                    <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                                    <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                                    <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                                    <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                                    <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                                    <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                                    <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                                    <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                                    <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                                </eo:DatePicker>
                            </td>
                            <td align="right" width="15%">
                                <asp:Label ID="Label13" runat="server" CssClass="text" Text="To Date :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <eo:DatePicker ID="TO_DATE" runat="server" ControlSkinID="None" DayCellHeight="16"
                                    DayCellWidth="24" DisabledDates="" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203"
                                    PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205"
                                    TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206"
                                    Width="120px" PickerFormat="dd/MM/yyyy" AutoPostbackOnSelect="True" Enabled="False">
                                    <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                                    <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                                    <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                                    <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                                    <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                                    <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                                    <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                                    <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                                    <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                                </eo:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="15%" height="30">
                                <asp:Label ID="Label14" runat="server" CssClass="text" Text="Leave :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:DropDownList ID="LEAVE_CODE" runat="server" Enabled="False" Width="120px" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    AutoPostBack="True" CssClass="ctr">
                                </asp:DropDownList>
                                <asp:TextBox ID="AVAILABLE_BALANCE" runat="server" Enabled="False" 
                                    Visible="False"></asp:TextBox>
                            </td>
                            <td align="right" width="15%">
                                <asp:Label ID="Label15" runat="server" CssClass="text" Text="Half :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:DropDownList ID="HALF" runat="server" Width="100px" Enabled="False" AutoPostBack="True" CssClass="ctr">
                                    <asp:ListItem Value="0" Text="Full Day"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="1st Half"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="2nd Half"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="15%" height="30">
                                <asp:Label ID="Label16" runat="server" CssClass="text" Text="Applied :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="APPLIED" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    Enabled="False" CssClass="ctr"></asp:TextBox>
                            </td>
                            <td align="right" width="15%">
                                <asp:Label ID="Label17" runat="server" CssClass="text" Text="Posted :"></asp:Label>
                            </td>
                            <td align="left" width="30%">
                                <asp:TextBox ID="POSTED" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'black';"
                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    Enabled="False" CssClass="ctr"></asp:TextBox>
                            </td>
                            <td align="right" width="10%">
                                &nbsp;<asp:CheckBox ID="SkipRule" runat="server" Visible="False" />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="15%" height="30">
                                <asp:Label ID="Label18" runat="server" CssClass="text" Text="Remark :"></asp:Label>
                            </td>
                            <td align="left" colspan="2">
                                <asp:TextBox ID="REMARK" runat="server" onkeypress="return onlyalphanumeric(event)"
                                    onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                    Enabled="False" Width="95%" CssClass="ctr"></asp:TextBox>
                            </td>
                            <td align="left">
                                <asp:CheckBox ID="SANCTIONED" runat="server" Text="  Sanctioned" Enabled="False"
                                    Visible="False" CssClass="text" />
                            </td>
                            <td align="right" width="10%">
                                <asp:LinkButton ID="WO_List" runat="server" Font-Bold="True" Font-Underline="True"
                                    Visible="False">WO List</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="12">
                                <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                    border-bottom: black 1px solid; width: 50%;">
                                    <tr>
                                        <td align="center">
                                            &nbsp;</td>
                                        <td colspan="6" align="center">
                                            <asp:Label ID="Label19" runat="server" CssClass="text" Text="-: Employee Leave Balace :-"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label33" runat="server" CssClass="text" Text="Leave"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB1" runat="server" Text="LB1" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB2" runat="server" Text="LB2" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB3" runat="server" Text="LB3" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB4" runat="server" Text="LB4" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB5" runat="server" Text="LB5" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="LB6" runat="server" Text="LB6" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label34" runat="server" CssClass="text" Text="Balance"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL1" runat="server" Text="BL1" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL2" runat="server" Text="BL2" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL3" runat="server" Text="BL3" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL4" runat="server" Text="BL4" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL5" runat="server" Text="BL5" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="BL6" runat="server" Text="BL6" Width="50px" CssClass="text"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label35" runat="server" CssClass="text" Text="Pending"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label36" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label37" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label38" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label39" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label40" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label41" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label42" runat="server" CssClass="text" Text="Applicable"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label43" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label44" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label45" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label46" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label47" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label48" runat="server" CssClass="text" Text="--"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="12">
                                <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                    border-bottom: black 1px solid; width: 75%;">
                                    <tr>
                                        <td colspan="12" align="center">
                                            <asp:Label ID="Label20" runat="server" CssClass="text" Text="-: Punch Details :-"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="Label7" runat="server" Text="PunchDate" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label1" runat="server" Text="Punch1" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label2" runat="server" Text="Punch2" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label3" runat="server" Text="Punch3" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label4" runat="server" Text="Punch4" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label5" runat="server" Text="Punch5" CssClass="text"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label6" runat="server" Text="Punch6" CssClass="text"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="O_PunchDate" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch1" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch2" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch3" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch4" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch5" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="O_Punch6" runat="server" CssClass="text">-</asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6" style="border-bottom-width: thick; height: 40px;" visible="true"
                                align="center">
                                <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="Note: List of Leave Entry can only show last 3-months of data from current month."
                                    CssClass="text"></asp:Label>
                                <asp:Label ID="Label32" runat="server" Font-Bold="True" ForeColor="Red" CssClass="text"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;
            border-bottom: #000000 thin ridge;">
            <tr>
                <td>
                    <asp:Button ID="Find1" runat="server" Text="Find" CssClass="button1" 
                        Visible="False"></asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Add" runat="server" Text="Add" CssClass="button1"></asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Edit" runat="server" Text="Edit" CssClass="button1"></asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Revert" runat="server" Text="Revert" CssClass="button1"></asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Save" runat="server" Text="Save" Enabled="False" CssClass="button1">
                    </asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="List1" runat="server" Text="List" CssClass="button1"></asp:Button>&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="exit1" runat="server" Text="Exit" CausesValidation="False" CssClass="button1">
                    </asp:Button>
                </td>
            </tr>
        </table>
        <%--    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>--%>
    </center>
</asp:Content>
