<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_shiftchange" title="Untitled Page" Codebehind="tran_shiftchange.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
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
    numcheck = /^([A-Za-z0-9]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>
    <span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span>
    <asp:Label ID="Label20" runat="server" CssClass="head" Text="Shift Change"></asp:Label></center>
    <center>
        &nbsp;</center>
<center>
 <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
    <tr>
        <td align="center" >
            <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td align="left">
                        <asp:Label ID="Label21" runat="server" CssClass="text" Text="From Date:"></asp:Label></td>
                    <td >
                        <eo:DatePicker ID="FRMDATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" Height="14px">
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
                    <td align="left">
                        <asp:Label ID="Label22" runat="server" CssClass="text" Text="To Date:"></asp:Label></td>
                    <td >
                        <eo:DatePicker ID="TODATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" Height="14px">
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
                    <td align="left"><asp:Label ID="lbl_New_Shift" runat="server" Text="New Shift: " CssClass="text"></asp:Label></td>
                    <td align="left">
                        <asp:DropDownList ID="SHIFT_CODE" runat="server" Width="75px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                            <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_CODE" Font-Bold="True" Font-Size="X-Large"></asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="center" >
            <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td align="left">
                        <asp:RadioButton ID="ALL" runat="server" Text=" All" GroupName="Select" AutoPostBack="True" Checked="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="SELRNG" runat="server" Text=" Selected Range" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="SELEMP" runat="server" Text=" Selected Employee" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="Manual" runat="server" Text=" Select Manually" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td>                    
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="center">
            <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td>
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                            <table class="text">
                                <tr>
                                    <td align="left">Company</td>
                                    <td align="right" colspan="2">
                                        <asp:DropDownList ID="CMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                    <td>Location</td>
                                    <td align="right" colspan="2">
                                        <asp:DropDownList ID="LOC_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Department</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="DEPT_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="DEPT_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Designation</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="DSG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="DSG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Category</td>
                                    <td >From</td>
                                    <td >
                                        <asp:DropDownList ID="CTG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2" >To</td>
                                    <td >
                                        <asp:DropDownList ID="CTG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        Area</td>
                                    <td>
                                        From</td>
                                    <td>
                                        <asp:DropDownList ID="AREA_NMFRM" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                        To</td>
                                    <td>
                                        <asp:DropDownList ID="AREA_NMTO" runat="server" DataTextField="AREA_NAME" DataValueField="AREA_NAME"
                                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        SBU</td>
                                    <td>
                                        From</td>
                                    <td>
                                        <asp:DropDownList ID="SBU_NMFRM" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                        To</td>
                                    <td>
                                        <asp:DropDownList ID="SBU_NMTO" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td align="left">Grade</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="GRD_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="GRD_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>    
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="SEC_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True" Enabled="False" Visible="False">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="SEC_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" Enabled="False" Visible="False">
                                        </asp:DropDownList></td>
                                </tr>
                            </table>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                            <center>
                            <table>
                                <tr>
                                    <td >
                                        <asp:GridView ID="GV" runat="server" AutoGenerateColumns="False" DataKeyNames="EMP_CODE" AllowPaging="True" style="border-left-color: darkgray; border-bottom-color: darkgray; border-top-style: solid; border-top-color: darkgray; border-right-style: solid; border-left-style: solid; border-right-color: darkgray; border-bottom-style: solid" Width="600px" PageSize="25" CssClass="text">
                                            <Columns>
                                                <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle BackColor="Gray" />
                                            </asp:TemplateField>
                                                <asp:BoundField DataField="EMP_CODE" HeaderText="Employee Code" ReadOnly="True" SortExpression="EMP_CODE" >
                                                    <HeaderStyle BackColor="Gray" ForeColor="White" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" >
                                                    <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                &nbsp;
                                            </EmptyDataTemplate>
                                            <HeaderStyle Wrap="True" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            </center>
                            </asp:View>
                            <asp:View ID="View3" runat="server">
                            <center>
                            <table>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label2" runat="server" Text="Employee Code 1 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode1" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label3" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode1" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label4" runat="server" Text="Employee Code 2 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode2" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label5" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode2" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr>                                                                
                                <tr>
                                    <td >
                                        <asp:Label ID="Label6" runat="server" Text="Employee Code 3 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode3" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label7" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode3" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label8" runat="server" Text="Employee Code 4 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode4" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label9" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode4" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label10" runat="server" Text="Employee Code 5 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode5" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label11" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode5" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label12" runat="server" Text="Employee Code 6 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode6" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label13" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode6" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label14" runat="server" Text="Employee Code 7 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode7" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label15" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode7" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>                                        
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label16" runat="server" Text="Employee Code 8 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode8" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label17" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode8" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>                                        
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label18" runat="server" Text="Employee Code 9 :- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode9" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="Label19" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode9" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>                                        
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="lbl_Emp_Code" runat="server" Text="Employee Code 10:- "></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode10" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                        <asp:Label ID="lbl_Shift_Code" runat="server" Text="Shift Code :- "></asp:Label>
                                        <asp:TextBox ID="txt_ShiftCode10" runat="server" onkeypress="return onlyalphanumeric(event)" MaxLength="5" Width="80px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="EmployeeCode & Shift_Code is required for Updation." CssClass="text" ></asp:Label>
                                    </td>
                                </tr>                                                                                                                                                                                                                                                               
                            </table>
                            </center>
                            </asp:View>                             
                        </asp:MultiView>
                    </td>
                </tr>
            </table>
            <asp:Label id="Label1" runat="server" ForeColor="#FF8080" Font-Bold="True" BorderStyle="None" CssClass="text"></asp:Label>
        </td>
    </tr>
</table>
    <center>&nbsp;</center>
    <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td>
                <asp:Button id="Change" runat="server" Text="Change" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="exit1" runat="server" Text="Exit" CausesValidation="False" CssClass="button1"></asp:Button>
            </td>
        </tr>
    </table>
</center>
</asp:Content>

