<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_labour" title="Untitled Page" Codebehind="mst_labour.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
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
function onlyalphanumeric2(e){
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
    numcheck = /^([A-Za-z0-9 .]*)$/;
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
    numcheck = /^([0-9 ]*)$/;
    return numcheck.test(keychar);
}
function onlynumeric3(e){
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
    numcheck = /^([0-9.]*)$/;
    return numcheck.test(keychar);
}
function checkDec(el){
 var ex = /^[0-9]+\.?[0-9]*$/;
 if(ex.test(el.value)==false){
    alert('Incorrect Number Value');
  }
}
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=LOC_CODE.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){
        alert("Your Location Code seems incorrect. Please try again.");
        document.getElementById("<%=LOC_CODE.ClientID %>").focus();
        return false;
    }
    if (document.getElementById("<%=LOC_CODE.ClientID%>").value==""){     
        if(document.getElementById("<%=LOC_CODE.ClientID%>").value==""){
            document.getElementById("<%=LOC_CODE.ClientID%>").focus();   
            alert("Location Code Must Not Be Blank");
            return false;
        }
        return false;
    }   
}
</script>
<div id="my_div"></div>
    <center>
        <strong><span style="text-decoration: underline; text-transform: uppercase;">Labour&nbsp;Master</span></strong>
    </center>
    <center>&nbsp;</center>
      <asp:Menu ID="Menu1" runat="server" BackColor="White" DynamicHorizontalOffset="2" Font-Names="Verdana" Font-Size="Medium" ForeColor="Purple" StaticSubMenuIndent="10px" Orientation="Horizontal" BorderColor="HotTrack" BorderStyle="Inset" EnableTheming="True" BorderWidth="1px" Font-Overline="False" Font-Bold="True">
        <StaticMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" ItemSpacing="10px" />
        <DynamicHoverStyle BackColor="MediumTurquoise" ForeColor="White" BorderColor="Transparent" BorderStyle="Solid" BorderWidth="1px" />
        <DynamicMenuStyle BackColor="DarkOrange" />
        <StaticSelectedStyle BackColor="CornflowerBlue" BorderColor="Black" BorderStyle="Outset" BorderWidth="1px" Font-Bold="True" ForeColor="Black" />
        <DynamicSelectedStyle BackColor="Brown" ForeColor="Black" />
        <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" BackColor="ForestGreen" BorderColor="White" />
        <StaticHoverStyle BackColor="Transparent" ForeColor="Maroon" BorderColor="Gray" BorderStyle="Groove" BorderWidth="1px" />
            <Items>
                <asp:MenuItem Text="Normal Info" Value="0" ToolTip="Normal Information"></asp:MenuItem>
                <asp:MenuItem Text="Extra Info" Value="1" ToolTip="Extra Information"></asp:MenuItem>
            </Items>
        <StaticMenuStyle Width="600px" />
    </asp:Menu>
    <br />
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="View1" runat="server" >
            <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td >
                        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                            <tr>
                                <td align="left">Employee Code :</td>
                                <td align="left">
                                    <asp:TextBox ID="EMP_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="8" Width="90px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                </td>
                                <td align="left">Employee Name :</td>
                                <td align="left">
                                <asp:TextBox ID="EMP_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" Width="225px"></asp:TextBox>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="EMP_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
                                <td align="left">Short Name :</td>
                                <td align="left">
                                <asp:TextBox ID="SHORT_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" Width="188px"></asp:TextBox>&nbsp;&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" >
                        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                            <tr>
                                <td align="left">Company :</td>
                                <td align="left">
                                    <asp:DropDownList ID="COMP_CODE" runat="server" Enabled="False" Width="215px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left">Department :</td>
                                <td align="left">
                                    <asp:DropDownList ID="DEPT_CODE" runat="server" Enabled="False" Width="205px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left">Section :</td>
                                <td align="left">
                                    <asp:DropDownList ID="SEC_CODE" runat="server" Enabled="False" Width="195px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">Category :</td>
                                <td align="left">
                                    <asp:DropDownList ID="CTG_CODE" runat="server" Enabled="False" Width="213px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left">Grade :</td>
                                <td align="left">
                                    <asp:DropDownList ID="GRD_CODE" runat="server" Enabled="False" Width="203px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left">Designation :</td>
                                <td align="left">
                                    <asp:DropDownList ID="DSG_CODE" runat="server" Enabled="False" Width="198px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="left">Location :</td>
                                <td align="left">
                                    <asp:DropDownList ID="LOC_CODE" runat="server" Enabled="False" Width="213px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td >
                     <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                     <tr>
                         <td align="left" style="height:20px">Birth Date :</td>
                         <td align="left" style="height:20px">
                             <eo:DatePicker ID="BIRTH_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" Enabled="False">
                                 <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                                 <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                                 <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                                 <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;color:black;" />
                                 <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                                 <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                                 <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                                 <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                                 <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                             </eo:DatePicker>
                        </td>
                        <td align="left" style="height:20px">&nbsp;Join Date :</td>
                        <td align="left" style="height:20px">
                            <eo:DatePicker ID="JOIN_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" Enabled="False">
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
                        <td align="left" style="height:20px">Separation Date:</td>
                        <td align="left" style="height:20px">
                            <eo:DatePicker ID="LEAVE_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" Enabled="False">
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
                         <td align="left">Shift Pattern :</td>
                         <td align="left">
                            <asp:DropDownList ID="SHIFT_PAT_CODE" runat="server" Width="130px" Enabled="False" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>
                         </td>
                         <td align="left">&nbsp;Employee Type:</td>
                         <td align="left">
                             <asp:DropDownList ID="EMP_TYPE" runat="server" Enabled="False" DataTextField="DSG_NAME" DataValueField="DSG_NAME" Width="150px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                 <asp:ListItem></asp:ListItem>
                                 <asp:ListItem>NORMAL</asp:ListItem>
                                 <asp:ListItem>EXECUTIVE</asp:ListItem>
                                 <asp:ListItem>WORKER</asp:ListItem>
                             </asp:DropDownList>&nbsp;
                         </td>
                         <td align="left">Gender :</td>
                         <td align="left"><asp:DropDownList ID="GENDER" runat="server" Width="88px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                            <asp:ListItem></asp:ListItem>
                            <asp:ListItem Value="M">Male</asp:ListItem>
                            <asp:ListItem Value="F">Female</asp:ListItem>              
                            </asp:DropDownList>&nbsp;
                         </td>
                     </tr>
                     <tr>
                        <td align="left">Blood Group :</td>
                        <td align="left">
                            <asp:DropDownList ID="BLD_GROUP" runat="server" Width="55px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem>A+</asp:ListItem>
                                <asp:ListItem>A-</asp:ListItem>
                                <asp:ListItem>B+</asp:ListItem>
                                <asp:ListItem>B-</asp:ListItem>
                                <asp:ListItem>O-</asp:ListItem>
                                <asp:ListItem>O+</asp:ListItem>
                                <asp:ListItem>AB+</asp:ListItem>
                                <asp:ListItem >AB-</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left">&nbsp;Week Off 1:</td>
                        <td align="left">
                            <asp:DropDownList ID="OFF1" runat="server" Enabled="False" DataTextField="OFF1" DataValueField="OFF1" Width="130px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem>SUN</asp:ListItem>
                                <asp:ListItem>MON</asp:ListItem>
                                <asp:ListItem>TUE</asp:ListItem>
                                <asp:ListItem>WED</asp:ListItem>
                                <asp:ListItem>THU</asp:ListItem>
                                <asp:ListItem>FRI</asp:ListItem>
                                <asp:ListItem>SAT</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" >Week Off 2:</td>
                        <td align="left" >
                            <asp:DropDownList ID="OFF2" runat="server" DataTextField="OFF2" DataValueField="OFF2" Width="130px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem>SUN</asp:ListItem>
                                <asp:ListItem>MON</asp:ListItem>
                                <asp:ListItem>TUE</asp:ListItem>
                                <asp:ListItem>WED</asp:ListItem>
                                <asp:ListItem>THU</asp:ListItem>
                                <asp:ListItem>FRI</asp:ListItem>
                                <asp:ListItem>SAT</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                     </tr>
                     <tr>
                         <td>
                            <asp:CheckBox ID="VALID" Text="Valid" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"/>
                         </td>
                         <td>
                             <asp:CheckBox ID="AUTO_OVERTIME" runat="server" Enabled="False" Text="Overtime Auth." /></td>
                         <td>
                            <asp:CheckBox ID="PHY_HAND" Text="Phy. Hand." runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"/>
                         </td>
                     </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 76px">
                <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td style="width: 156px"><asp:Label ID="lbl_BL1" runat="server" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL2" runat="server" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL3" runat="server" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL4" runat="server" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL5" runat="server" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL6" runat="server" ></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL1" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td >
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL2" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL3" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL4" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td>
                        <td style="width: 156px;">
                            <asp:TextBox ID="BL5" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL6" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5"></asp:TextBox>
                        </td>
                    </tr>
                </table>   
            </td>
        </tr>
        </table>
    </asp:View>
    
    <asp:View ID="View2" runat="server">            
        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
            <tr>
                <td align ="left">Spouse Name :</td>
                <td align="left" >
                    <asp:TextBox ID="SPOUSE_NAME" runat="server" Enabled="false" Width="136px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                </td>
                <td align="left">Address :</td>
                <td align="left" >
                    <asp:TextBox ID="ADDRESS" Enabled="false" runat="server" TextMode ="MultiLine" Height="48px" Width="232px" onkeypress="return onlyalphanumeric2(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
                </td>
                <td align ="left">Phone No :</td>
                <td align ="left" >  
                    <asp:TextBox ID="PHONE_NO" Enabled="false" runat="server" Width="150px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="10"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align ="left"> Number of Child :</td>
                <td align ="left" >
                    <asp:TextBox ID="NO_OF_CHILD" runat="server" Enabled="false" Width="136px" onkeypress="return onlynumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2"></asp:TextBox>
                </td>       
                <td colspan="4" align ="left">
                    <asp:Label ID="child_nm" runat="server" Text="Child Name :"></asp:Label>
                    <asp:TextBox ID="CHILD1_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                    <asp:TextBox ID="CHILD2_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                    <asp:TextBox ID="CHILD3_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                    <asp:TextBox ID="CHILD4_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                    <asp:TextBox ID="CHILD5_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25"></asp:TextBox>
                </td>
            </tr>
        </table>
    </asp:View>
    
</asp:MultiView>
<center>&nbsp;</center>
<center><uc1:btnctrl ID="btnctrl" runat="server" /></center> 
</asp:Content>