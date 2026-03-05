<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_emp" title="Untitled Page" Codebehind="mst_emp.aspx.vb" %>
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
        <strong><span style="text-decoration: underline; text-transform: uppercase;"></span></strong>&nbsp;<asp:Label id="Label29" runat="server" CssClass="head" Text="Employee Master " Font-Underline="False"></asp:Label></center>
    <center>
        &nbsp;</center>
      <asp:Menu ID="Menu1" runat="server" BackColor="White" DynamicHorizontalOffset="2" Font-Names="Verdana" Font-Size="Medium" StaticSubMenuIndent="10px" Orientation="Horizontal" BorderColor="HotTrack" BorderStyle="Inset" EnableTheming="True" BorderWidth="1px" Font-Overline="False" Font-Bold="True" CssClass="head" Visible="False">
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
            <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 100%;">
                <tr>
                    <td >
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 88%">
                        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 98%;">
                            <tr>
                                <td align="left" style="width: 11%"><asp:Label ID="Label1" runat="server" CssClass="text" Text="Employee Code :" /></td>
                                <td align="left" style="width: 17%">
                                    <asp:TextBox ID="EMP_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="10" Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Size="Medium" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                </td>
                                <td align="left" style="width: 11%"><asp:Label CssClass="text" ID="Label2" runat="server" Text="Employee Name :" /></td>
                                <td align="left" style="width: 18%">
                                <asp:TextBox ID="EMP_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="EMP_NAME" Font-Size="Medium" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
                                <td align="left" style="width: 10%">
                                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Short Name :"></asp:Label></td>
                                <td align="left" style="width: 18%">
                                <asp:TextBox ID="SHORT_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>&nbsp;&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 11%">
                                    <asp:Label ID="Label4" runat="server" CssClass="text" Text="SSOID :"></asp:Label></td>
                                <td align="left" style="width: 17%">
                                    <asp:TextBox ID="SSOID" runat="server" Enabled="False" MaxLength="10" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                        onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onkeypress="return onlyalphanumeric(event)"
                                        Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                                <td align="left" style="width: 11%">
                                    <asp:Label ID="Label6" runat="server" CssClass="text" Text="PAN Number :"></asp:Label></td>
                                <td align="left" style="width: 18%">
                                    <asp:TextBox ID="PAN_NO" runat="server" Enabled="False" MaxLength="10" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                        onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onkeypress="return onlyalphanumeric(event)"
                                        Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                                <td align="left" style="width: 10%">
                                    <asp:Label ID="Label7" runat="server" CssClass="text" Text="PF Number :"></asp:Label></td>
                                <td align="left" style="width: 18%">
                                    <asp:TextBox ID="PF_NO" runat="server" Enabled="False" MaxLength="20" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                        onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onkeypress="return onlyalphanumeric(event)"
                                        Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 11%">
                                    <asp:Label ID="Label5" runat="server" CssClass="text" Text="Emp E-Mail Id:"></asp:Label></td>
                                <td align="left" style="width: 17%">
                                    <asp:TextBox ID="EMAIL_ID" runat="server" Enabled="False" Width="80%" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                                <td align="left" style="width: 11%">
                                </td>
                                <td align="left" style="width: 18%">
                                </td>
                                <td align="left" style="width: 10%">
                                </td>
                                <td align="left" style="width: 18%">
                                </td>
                            </tr>
                        </table>
                                    <br />
                                    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 98%;">
                                        <tr>
                                            <td align="left" style="width: 11%">
                                    <asp:Label ID="Label8" runat="server" CssClass="text" Text="Reporting 1:"></asp:Label></td>
                                            <td align="left" style="width: 17%">
                                    <asp:DropDownList ID="OFFICER1" runat="server" Enabled="False" Width="80%" 
                                                    AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" 
                                                    AutoPostBack="True" CssClass="ctr">
                                    <asp:ListItem></asp:ListItem>
                                </asp:DropDownList></td>
                                            <td align="left" style="width: 11%">
                                                <asp:Label ID="Label28" runat="server" CssClass="text" Text="E-Mail Id:"></asp:Label></td>
                                            <td align="left" style="width: 18%">
                                                <asp:TextBox ID="OFFICER1_EMAIL" runat="server" AutoCompleteType="Disabled" Enabled="False"
                                                    Width="80%" CssClass="ctr"></asp:TextBox></td>
                                            <td align="left" style="width: 10%">
                                                &nbsp;</td>
                                            <td align="left" style="width: 18%">
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td align="left" style="width: 11%">
                                    <asp:Label ID="Label9" runat="server" CssClass="text" Text="Reporting 2:"></asp:Label></td>
                                            <td align="left" style="width: 17%">
                                    <asp:DropDownList ID="OFFICER2" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                    <asp:ListItem></asp:ListItem>
                                </asp:DropDownList></td>
                                            <td align="left" style="width: 11%">
                                                <asp:Label ID="Label30" runat="server" CssClass="text" Text="E-Mail Id:"></asp:Label></td>
                                            <td align="left" style="width: 18%">
                                                <asp:TextBox ID="OFFICER2_EMAIL" runat="server" AutoCompleteType="Disabled" Enabled="False"
                                                    Width="80%" CssClass="ctr"></asp:TextBox></td>
                                            <td align="left" style="width: 10%">
                                            </td>
                                            <td align="left" style="width: 18%">
                                                &nbsp;</td>
                                        </tr>
                        </table>
                                </td>
                                <td style="width: 12%">
                                    <asp:Image ID="EMP_PHOTO" runat="server" Height="150px" Width="98%" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" >
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 88%">
                        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 98%;">
                            <tr>
                                <td align="left" style="width: 10%;">
                                    <asp:Label ID="Label13" runat="server" CssClass="text" Text="Company :"></asp:Label></td>
                                <td align="left" style="width: 23%;">
                                    <asp:DropDownList ID="COMP_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left" style="width: 11%;">
                                    <asp:Label ID="Label16" runat="server" CssClass="text" Text="Department :"></asp:Label></td>
                                <td align="left" style="width: 23%;">
                                    <asp:DropDownList ID="DEPT_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left" style="width: 10%;"><asp:Label CssClass="text" ID="Label18" runat="server" Text="Section :" Visible="False"></asp:Label></td>
                                <td align="left" style="width: 23%;">
                                    <asp:DropDownList ID="SEC_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Visible="False" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 10%"><asp:Label ID="Label14" runat="server" CssClass="text" Text="Category :"></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="CTG_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left" style="width: 11%"><asp:Label CssClass="text" ID="Label17" runat="server" Text="Grade :"></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="GRD_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                                <td align="left" style="width: 10%"><asp:Label CssClass="text" ID="Label19" runat="server" Text="Designation :"></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="DSG_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 10%"><asp:Label CssClass="text" ID="Label15" runat="server" Text="Location :"></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="LOC_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList></td>
                                <td align="left" style="width: 11%">
                                    <asp:Label ID="Label10" runat="server" CssClass="text" Text="Area : "></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="AREA_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList></td>
                                <td align="left" style="width: 10%">
                                    <asp:Label ID="Label11" runat="server" CssClass="text" Text="SBU : "></asp:Label></td>
                                <td align="left" style="width: 23%">
                                    <asp:DropDownList ID="SBU_CODE" runat="server" Enabled="False" Width="80%" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 10%"></td>
                                <td align="left" style="width: 23%">
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                                </td>
                                <td style="width: 12%">
                                    <asp:Image ID="EMP_SIGN" runat="server" Height="70px" Width="98%" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td >
                     <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 95%;">
                     <tr>
                         <td align="left" style="height:20px"><asp:Label CssClass="text" ID="Label12" runat="server" Text="Birth Date :"></asp:Label></td>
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
                        <td align="left" style="height:20px"><asp:Label CssClass="text" ID="Label20" runat="server" Text="Join Date :" /></td>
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
                        <td align="left" style="height:20px"><asp:Label CssClass="text" ID="Label21" runat="server" Text="Leave Date:" />
                            <asp:CheckBox ID="L_Date" runat="server" AutoPostBack="True" /></td>
                        <td align="left" style="height:20px">
                            <eo:DatePicker ID="LEAVE_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy" Enabled="False" Visible="False">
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
                         <td align="left"><asp:Label CssClass="text" ID="Label22" runat="server" Text="Shift Pattern :"></asp:Label></td>
                         <td align="left">
                            <asp:DropDownList ID="SHIFT_PAT_CODE" runat="server" Width="130px" Enabled="False" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>
                         </td>
                         <td align="left"><asp:Label CssClass="text" ID="Label23" runat="server" Text="Employee Type:"></asp:Label></td>
                         <td align="left">
                             <asp:DropDownList ID="EMP_TYPE" runat="server" Enabled="False" DataTextField="DSG_NAME" DataValueField="DSG_NAME" Width="150px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                 <asp:ListItem></asp:ListItem>
                                 <asp:ListItem>NORMAL</asp:ListItem>
                                 <asp:ListItem>EXECUTIVE</asp:ListItem>
                                 <asp:ListItem>WORKER</asp:ListItem>
                             </asp:DropDownList>&nbsp;
                         </td>
                         <td align="left"><asp:Label CssClass="text" ID="Label24" runat="server" Text="Gender :"></asp:Label></td>
                         <td align="left"><asp:DropDownList ID="GENDER" runat="server" Width="88px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                            <asp:ListItem Value="M">Male</asp:ListItem>
                            <asp:ListItem Value="F">Female</asp:ListItem>              
                            </asp:DropDownList>&nbsp;
                         </td>
                     </tr>
                     <tr>
                        <td align="left"><asp:Label CssClass="text" ID="Label25" runat="server" Text="Blood Group :"></asp:Label></td>
                        <td align="left">
                            <asp:DropDownList ID="BLD_GROUP" runat="server" Width="55px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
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
                        <td align="left"><asp:Label CssClass="text" ID="Label26" runat="server" Text=" Week Off 1:"></asp:Label></td>
                        <td align="left">
                            <asp:DropDownList ID="OFF1" runat="server" Enabled="False" DataTextField="OFF1" DataValueField="OFF1" Width="130px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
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
                        <td align="left" ><asp:Label ID="Label27" runat="server" CssClass="text" Text="Week Off 2:"></asp:Label></td>
                        <td align="left" >
                            <asp:DropDownList ID="OFF2" runat="server" DataTextField="OFF2" DataValueField="OFF2" Width="130px" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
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
                         <td align="left">
                            <asp:CheckBox ID="VALID" Text="Valid" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="text"/>
                         </td>
                         <td align="left">
                             <asp:CheckBox ID="AUTO_OVERTIME" runat="server" Enabled="False" Text="Overtime Auth." CssClass="text" /></td>
                         <td align="left">
                            <asp:CheckBox ID="PHY_HAND" Text="Phy. Hand." runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="text"/>
                         </td>
                     </tr>
                </table>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="EMAIL_ID"
                            ErrorMessage="Enter Proper Email-Id" SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" CssClass="text"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td style="height: 76px">
                <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 95%;">
                    <tr>
                        <td style="width: 156px"><asp:Label ID="lbl_BL1" runat="server" CssClass="text" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL2" runat="server" CssClass="text" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL3" runat="server" CssClass="text" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL4" runat="server" CssClass="text" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL5" runat="server" CssClass="text" ></asp:Label></td>
                        <td style="width: 156px"><asp:Label ID="lbl_BL6" runat="server" CssClass="text" ></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL1" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td >
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL2" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL3" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL4" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 156px;">
                            <asp:TextBox ID="BL5" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 156px; ">
                            <asp:TextBox ID="BL6" onkeypress="return onlynumeric3(event)" runat="server" Enabled="False" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText'; checkDec(this);" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                    </tr>
                </table>   
                <br /><table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid; width: 95%;">
                    <tr>
                        <td style="width: 156px">
                            <asp:Label ID="Label31" runat="server" CssClass="text">Spouse Name </asp:Label></td>
                        <td colspan="2">
                            <asp:Label ID="Label32" runat="server" CssClass="text">Address</asp:Label></td>
                        <td style="width: 156px">
                            <asp:Label ID="Label33" runat="server" CssClass="text">Phone No</asp:Label>
                        </td>
                        <td style="width: 156px">
                        </td>
                        <td style="width: 156px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 156px; ">
                            &nbsp;<asp:TextBox ID="SPOUSE_NAME" runat="server" Enabled="false" Width="136px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                        <td colspan="2">
                    <asp:TextBox ID="ADDRESS" Enabled="false" runat="server" TextMode ="MultiLine" Width="232px" onkeypress="return onlyalphanumeric2(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"></asp:TextBox>
                            &nbsp;</td>
                        <td style="width: 156px; ">
                    <asp:TextBox ID="PHONE_NO" Enabled="false" runat="server" Width="150px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="10" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox></td>
                        <td style="width: 156px;">
                            &nbsp;</td>
                        <td style="width: 156px; ">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        </table>
    </asp:View>
    
    <asp:View ID="View2" runat="server">            
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td align ="left">Spouse Name :</td>
                <td align="left" >
                    &nbsp;</td>
                <td align="left">Address :</td>
                <td align="left" >
                    &nbsp;</td>
                <td align ="left">Phone No :</td>
                <td align ="left" >  &nbsp;</td>
            </tr>
            <tr>
                <td align ="left"> </td>
                <td align ="left" >
                    <asp:TextBox ID="NO_OF_CHILD" runat="server" Enabled="false" Width="136px" onkeypress="return onlynumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                </td>       
                <td colspan="4" align ="left">
                    &nbsp;<asp:TextBox ID="CHILD1_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                    <asp:TextBox ID="CHILD2_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                    <asp:TextBox ID="CHILD3_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                    <asp:TextBox ID="CHILD4_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                    <asp:TextBox ID="CHILD5_NAME" Enabled="false" runat="server" Width="96px" onkeypress="return onlyalphanumeric(event)"  onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="25" AutoCompleteType="Disabled" Visible="False"></asp:TextBox>
                </td>
            </tr>
        </table>
    </asp:View>
    
</asp:MultiView>
<center>&nbsp;</center>
<center><uc1:btnctrl ID="btnctrl" runat="server" /></center> 
</asp:Content>