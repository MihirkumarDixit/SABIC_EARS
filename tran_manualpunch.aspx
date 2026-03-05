<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_manualpunch" title="Untitled Page" Codebehind="tran_manualpunch.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %> 
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <head id="HEAD1">
        <meta http-equiv="content-type" content="text/html; charset=utf-8" />
        <title>MEHUL CSS FILE</title>
        <meta name="keywords" content="" />
        <meta name="description" content="" />
    </head>
<script language="javascript" type="text/javascript">
    function validate(){
        var timepat = /^([ ]*|(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2}))$/;
        var p1=document.getElementById("<%=PUNCH1.ClientID %>").value;
        var p2=document.getElementById("<%=PUNCH2.ClientID %>").value;
        var p3=document.getElementById("<%=PUNCH3.ClientID %>").value;
        var p4=document.getElementById("<%=PUNCH4.ClientID %>").value;
        var p5=document.getElementById("<%=PUNCH5.ClientID %>").value;
        var p6=document.getElementById("<%=PUNCH6.ClientID %>").value;
        var matchArray1 = p1.match(timepat);
        var matchArray2 = p2.match(timepat);
        var matchArray3 = p3.match(timepat);
        var matchArray4 = p4.match(timepat);
        var matchArray5 = p5.match(timepat);
        var matchArray6 = p6.match(timepat);
         
        if(matchArray1 == null || (p1.length < 5 && p1.length > 0)){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH1.ClientID %>").focus();
                return false;
        }
         if(matchArray2 == null || (p2.length < 5 && p2.length > 0)){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH2.ClientID %>").focus();
                return false;
         }
         if(matchArray3 == null || (p3.length < 5 && p3.length > 0)){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH3.ClientID %>").focus();
                return false;
         }
         if(matchArray4 == null || (p4.length < 5 && p4.length > 0)){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH4.ClientID %>").focus();
                return false;
         }
         if(matchArray5 == null || (p5.length < 5 && p5.length > 0)){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH5.ClientID %>").focus();
                return false;
         }
         if(matchArray6 == null || (p6.length < 5 && p6.length > 0)){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH6.ClientID %>").focus();
                return false;
         }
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
        numcheck = /^([0-9:]*)$/;
        return numcheck.test(keychar);
    }
</script>
<center>
    <strong><span style="text-decoration: underline; text-transform: uppercase;"></span></strong>
</center>
<br />
    <center>
        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;" 
            class="text">
    <tr>
        <td height="30px" align="center" >
    <asp:Label ID="Label2" runat="server" CssClass="head" Text="Manual Punch"></asp:Label>     
        </td>
    </tr>
    <tr>
        <td >
            <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td style="width: 161px; height: 32px;" align="right">
                        <asp:Label ID="Label3" runat="server" CssClass="text" Text="Employee Code :"></asp:Label></td>
                    <td style="width: 198px; height: 32px" align="left">
                        <asp:TextBox ID="EMP_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="10" AutoPostBack="True" CssClass="ctr" ></asp:TextBox>
	                </td>
                    <td style="width: 219px; height: 32px;" align="right">&nbsp;<asp:Label ID="Label4" runat="server" CssClass="text" Text="Employee Name :"></asp:Label></td>
                    <td style="width: 119px; height: 32px;" align="left">
                        <asp:TextBox ID="EMP_NAME" runat="server" ReadOnly="True" CssClass="ctr"></asp:TextBox>
	                </td>
                </tr>
            </table>     
        </td>
    </tr>
    <tr>
        <td align="left" >
            <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                <tr>
                    <td style="width: 106px; height: 41px;" align="right">
                        <asp:Label ID="Label5" runat="server" CssClass="text" Text="Punch Date :"></asp:Label></td>
                    <td style="width: 201px; height: 41px;" align="left">
                        <eo:DatePicker ID="PUNCHDATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy">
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
                    <td style="width: 86px; height: 41px;" align="right">
                        <asp:Label ID="Label6" runat="server" CssClass="text" Text="Shift :"></asp:Label></td>
                    <td style="width: 88px; height: 41px;" align="left">
                        <asp:DropDownList ID="SCHSHIFT" runat="server" Width="70px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" AppendDataBoundItems="True" Enabled="False" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                     </td>
                     <td style="width: 92px; height: 41px;" align="right">
                         <asp:Label ID="Label7" runat="server" CssClass="text" Text="Status :"></asp:Label></td>
                    <td style="width: 151px; height: 41px;">
                        <asp:TextBox ID="SCHSTATUS" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td >
        <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td style="width: 125px; height: 8px" align="center">
                <asp:Label ID="Label8" runat="server" CssClass="text" Text="IN"></asp:Label></td>
            <td style="height: 8px; width: 125px;" align="center">
                <asp:Label ID="Label9" runat="server" CssClass="text" Text="OUT"></asp:Label>&nbsp;</td>
            <td style="width: 125px; height: 8px;" align="center">
                <asp:Label ID="Label10" runat="server" CssClass="text" Text="IN"></asp:Label></td>
            <td style="width: 125px; height: 8px;" align="center">
                <asp:Label ID="Label11" runat="server" CssClass="text" Text="OUT"></asp:Label></td>
            <td style="width: 125px; height: 8px;" align="center">
                <asp:Label ID="Label12" runat="server" CssClass="text" Text="IN"></asp:Label>&nbsp;</td>
            <td style="width: 125px; height: 8px;" align="center">
                <asp:Label ID="Label13" runat="server" CssClass="text" Text="OUT"></asp:Label>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 125px; height: 8px" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH1" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
            <td style="height: 8px; width: 125px;" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH2" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
            <td style="width: 125px; height: 8px;" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH3" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
            <td style="width: 125px; height: 8px;" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH4" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
            <td style="width: 125px; height: 8px;" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH5" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
            <td style="width: 125px; height: 8px;" align="center">
             <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" 
                 ErrorMessage="HH:MM" ControlToValidate="PUNCH6" 
                    ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
             </td>
        </tr>
        <tr>
         <td style="height: 13px; width: 125px;" align="center">
             <asp:TextBox ID="PUNCH1" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox>
              <%--  <asp:RegularExpressionValidator id=RegularExpressionValidator1 runat="server" ErrorMessage="* Please enter in correct format for FROM Time." Display="Dynamic" ControlToValidate="PUNCH1" ValidationExpression="^([1-9]|1[0-2]|0[1-9]){1}(:[0-5][0-9][aApP][mM]){1}$ "></asp:RegularExpressionValidator>
--%>

                </td>
         <td style="height: 13px; width: 125px;" align="center">
             <asp:TextBox ID="PUNCH2" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox></td>
         <td style="height: 13px; width: 125px;" align="center">
             <asp:TextBox ID="PUNCH3" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox></td>
         <td style="width: 125px; height: 13px" align="center">
             <asp:TextBox ID="PUNCH4" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox>
         </td>
         <td style="height: 13px; width: 125px;" align="center">
             <asp:TextBox ID="PUNCH5" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox>
         </td>
         <td style="height: 13px; width: 125px;" align="center">
             <asp:TextBox ID="PUNCH6" onkeypress="return onlynumeric(event)" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="5" CssClass="ctr"></asp:TextBox></td>
         </tr>
         <tr>
            <td style="height: 13px; width: 125px;" align="center">
                <asp:TextBox ID="DA1" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox></td>
            <td style="height: 13px; width: 125px;" align="center">
                <asp:TextBox ID="DA2" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox></td>
            <td style="height: 13px; width: 125px;" align="center">
                <asp:TextBox ID="DA3" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox></td>
            <td style="width: 125px; height: 13px" align="center">
                <asp:TextBox ID="DA4" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox>
            </td>
            <td style="height: 13px; width: 125px;" align="center">
                <asp:TextBox ID="DA5" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox>
            </td>
            <td style="height: 13px; width: 125px;" align="center">
                <asp:TextBox ID="DA6" onkeypress="return onlyalphanumeric(event)" runat="server" Width="40px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" MaxLength="1" CssClass="ctr"></asp:TextBox></td>
         </tr>
         </table>
        </td>
    </tr>
    <tr>
        <td >
        <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td style="width: 76px; height: 8px" align="center">&nbsp;</td>
            <td style="height: 8px; width: 76px;" align="center">
                <asp:Label ID="Label16" runat="server" CssClass="text" Text="Auth."></asp:Label></td>
            <td style="width: 80px; height: 8px;" align="center">
                <asp:Label ID="Label17" runat="server" CssClass="text" Text="Daily"></asp:Label></td>
            <td align="center">
                <asp:Label ID="Label18" runat="server" CssClass="text" Text="Monthly"></asp:Label>
                &nbsp;</td>
            <td style="width: 102px; height: 8px;" align="right">
                <asp:Label ID="Label19" runat="server" CssClass="text" Text="Early In"></asp:Label></td>
            <td style="width: 87px; height: 8px;" align="left">
        <asp:TextBox ID="EARLYCOME" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox>
        </td>
            <td style="width: 89px" align="right">
                <asp:Label ID="Label23" runat="server" CssClass="text" Text="Late In"></asp:Label></td>
            <td style="width: 74px" align="left">
            <asp:TextBox ID="LATECOME" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox>
            </td>
         </tr>
         <tr>
         <td style="height: 13px; width: 76px;" align="center">
             <asp:Label ID="Label14" runat="server" CssClass="text" Text="1st Half"></asp:Label></td>
         <td style="height: 13px; width: 76px;" align="center">
             <asp:DropDownList ID="HALF1AUTH" runat="server" Width="100px" Enabled="False" CssClass="ctr">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem Value="A">OFFICIAL</asp:ListItem>
                 <asp:ListItem Value="S">PERSONAL</asp:ListItem>
                 <asp:ListItem Value="O">BUS LATE</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 13px; width: 80px;" align="center">
             <asp:TextBox ID="HALF1" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox></td>
         <td style="width: 74px; height: 13px" align="center">
             <asp:TextBox ID="MUSTHALF1" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox>
         </td>
         <td style="height: 13px; width: 102px;" align="right">
             <asp:Label ID="Label20" runat="server" CssClass="text" Text="Early Out"></asp:Label></td>
         <td style="height: 13px; width: 87px;" align="left">
             <asp:TextBox ID="EARLYOUT" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox></td>
             <td style="width: 89px" align="right">
                 <asp:Label ID="Label24" runat="server" CssClass="text" Text="Over Stay"></asp:Label></td>
            <td style="width: 74px" align="left">
            <asp:TextBox ID="OVERSTAY" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox>
            </td>
         </tr>
         <tr>
            <td style="height: 13px; width: 76px;" align="center">
                <asp:Label ID="Label15" runat="server" CssClass="text" Text="2nd Half"></asp:Label></td>
            <td style="height: 13px; width: 76px;" align="center">
                <asp:DropDownList ID="HALF2AUTH" runat="server" Width="100px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr">
                    <asp:ListItem></asp:ListItem>
                    <asp:ListItem Value="A">OFFICIAL</asp:ListItem>
                    <asp:ListItem Value="S">PERSONAL</asp:ListItem>
                    <asp:ListItem Value="O">BUS LATE</asp:ListItem>
                </asp:DropDownList>
            </td>
         <td style="height: 13px; width: 80px;" align="center">
             <asp:TextBox ID="HALF2" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox></td>
         <td style="width: 74px; height: 13px" align="center">
             <asp:TextBox ID="MUSTHALF2" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox>
         </td>
         <td style="height: 13px; width: 102px;" align="right">
             <asp:Label ID="Label21" runat="server" CssClass="text" Text="Hrs Worked"></asp:Label></td>
         <td style="height: 13px; width: 87px;" align="left">
             <asp:TextBox ID="HRSWORKED" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox></td>
             <td style="width: 89px" align="right">
                 <asp:Label ID="Label25" runat="server" CssClass="text" Text="Over Time"></asp:Label></td>
            <td style="width: 74px" align="left">
            <asp:TextBox ID="OVERTIME" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" ReadOnly="True" CssClass="ctr"></asp:TextBox>
            </td>
         </tr>
         <tr>
         <td style="height: 26px;" align="center" colspan="4">
         </td>
         <td style="height: 26px; width: 102px;" align="right">
             <asp:Label ID="Label22" runat="server" CssClass="text" Text="Man Absent"></asp:Label></td>
         <td style="height: 26px; width: 87px;" align="left">
             <asp:TextBox ID="PUNCHABS" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" TabIndex="29" Enabled="False" CssClass="ctr"></asp:TextBox></td>
             <td style="width: 89px; height: 26px;" align="right">
                 <asp:Label ID="Label26" runat="server" CssClass="text" Text="Error Code"></asp:Label></td>
            <td style="height: 26px; width: 74px;" align="left">
            <asp:TextBox ID="ERRORCODE" runat="server" Width="65px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox>
            </td>
         </tr>
         </table>
        </td>
    </tr>
    <tr style="height: 13px">
        <td style="border-bottom-width: thick; height: 13px;" visible="true">
        <center>
            <table >
                <tr>
                    <td style="width: 100px; height: 24px;" align="Center">
                        <asp:Label ID="Label27" runat="server" CssClass="text" Text="Remark : "></asp:Label></td>
                    <td align="left" colspan="3" style="width: 620px; height: 26px">
                        <asp:TextBox ID="REMARK" runat="server" Width="600px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </center>  
        </td>
    </tr>
    <tr>
        <td align="center" >
            <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="List of Employee can only show last 3-months of data from current month." CssClass="text" ></asp:Label>
            <asp:Label ID="Label1" runat="server" Font-Bold="True"  Width="100%" ForeColor="Red" CssClass="text" ></asp:Label>
        </td>
    </tr>
</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>


