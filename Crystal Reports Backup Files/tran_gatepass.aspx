<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_gatepass" title="Untitled Page" Codebehind="tran_gatepass.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
         
        if(matchArray1 == null){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH1.ClientID %>").focus();
                return false;
         }
         if(matchArray2 == null){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH2.ClientID %>").focus();
                return false;
         }
         if(matchArray3 == null){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH3.ClientID %>").focus();
                return false;
         }
         if(matchArray4 == null){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH4.ClientID %>").focus();
                return false;
         }
         if(matchArray5 == null){
                alert("Your IN seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH5.ClientID %>").focus();
                return false;
         }
         if(matchArray6 == null){
                alert("Your OUT seems incorrect. Please try again.");
                document.getElementById("<%=PUNCH6.ClientID %>").focus();
                return false;
         }
         return true;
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
        numcheck = /^([A-Za-z0-9. ]*)$/;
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
    <strong><span style="text-decoration: underline; text-transform: uppercase;">gate pass form</span></strong>
</center>
<br />
    <center>
        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
            <tr>
                <td >
                    <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                        <tr>
                            <td align="left">Employee Code :</td>
                            <td align="left">
                                <asp:TextBox ID="EMP_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" MaxLength="10" Width="100px"></asp:TextBox>
	                        </td>
                            <td align="right">Punch Date :</td>
                            <td align="left">
                                <eo:DatePicker ID="PUNCHDATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" VisibleDate="2011-07-01" Width="112px">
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
                            <td align="right" style="width:100px;">
                                <asp:Button ID="Search" runat="server" Text="Search" Width="70px" />
	                        </td>                      
                        </tr>
                    </table>     
                </td>
            </tr>
            <tr>
                <td align="left" >
                    <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                        <tr>
                            <td align="center">&nbsp;Employee Name :</td>
                            <td align="left">
                                <asp:TextBox ID="EMP_NAME" runat="server" ReadOnly="True"></asp:TextBox>
	                        </td>
                            <td align="right" style="width:90px;">
                                Dept. :</td>
                            <td align="left">
                                <asp:TextBox ID="DEPTCODE" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                            </td>
                            <td align="right" style="width:90px;">Shift :</td>
                            <td align="left">
                                <asp:TextBox ID="SCHSHIFT" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                            </td>                                                     
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="height: 100px" >
                <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td style="width: 125px; height: 8px" align="center">IN</td>
                        <td style="height: 8px; width: 125px;" align="center">OUT&nbsp;</td>
                        <td style="width: 125px; height: 8px;" align="center">IN&nbsp;</td>
                        <td style="width: 125px; height: 8px;" align="center">OUT&nbsp;</td>
                        <td style="width: 125px; height: 8px;" align="center">IN&nbsp;</td>
                        <td style="width: 125px; height: 8px;" align="center">OUT&nbsp;</td>
                    </tr>
                    <tr>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p1" runat="server" Width="65px" ></asp:Label>
                        </td>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p2" runat="server" Width="65px" ></asp:Label>
                        </td>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p3" runat="server" Width="65px" ></asp:Label>
                        </td>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p4" runat="server" Width="65px" ></asp:Label>
                        </td>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p5" runat="server" Width="65px" ></asp:Label>
                        </td>
                        <td style="height: 13px; width: 125px;" align="center">
                            <asp:Label ID="p6" runat="server" Width="65px" ></asp:Label>
                        </td>
                     </tr>
                    <tr>
                    <td style="height: 13px; width: 125px;" align="center">
                        <asp:TextBox ID="PUNCH1" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox></td>
                    <td style="height: 13px; width: 125px;" align="center">
                        <asp:TextBox ID="PUNCH2" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox></td>
                    <td style="height: 13px; width: 125px;" align="center">
                        <asp:TextBox ID="PUNCH3" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox></td>
                    <td style="width: 125px; height: 13px" align="center">
                        <asp:TextBox ID="PUNCH4" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox>
                    </td>
                    <td style="height: 13px; width: 125px;" align="center">
                        <asp:TextBox ID="PUNCH5" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox>
                    </td>
                    <td style="height: 13px; width: 125px;" align="center">
                        <asp:TextBox ID="PUNCH6" onkeypress="return onlynumeric(event)" runat="server" Width="65px" Enabled="False" MaxLength="5" Visible="False"></asp:TextBox></td>
                    </tr>
                 </table>
                </td>
            </tr>
            <tr>
                <td >
                <table align="center" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td align="center" colspan="3">Auth.</td>
                    </tr>
                    <tr>
                        <td style="height: 13px; width: 76px;" align="center">1<span style="vertical-align: super">st</span> Half</td>
                        <td style="height: 13px; width: 76px;" align="center">
                            <asp:DropDownList ID="HALF1AUTH" runat="server" Width="100px">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem Value="A">OFFICIAL</asp:ListItem>
                                <asp:ListItem Value="S">PERSONAL</asp:ListItem>
                                <asp:ListItem Value="O">BUS LATE</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 13px; width: 76px;" align="center">2<span style="vertical-align: super">nd</span> Half</td>
                        <td style="height: 13px; width: 76px;" align="center">
                            <asp:DropDownList ID="HALF2AUTH" runat="server" Width="100px">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem Value="A">OFFICIAL</asp:ListItem>
                                <asp:ListItem Value="S">PERSONAL</asp:ListItem>
                                <asp:ListItem Value="O">BUS LATE</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                 </table>
                </td>
            </tr>
            <tr>
                <td colspan="6" style="border-bottom-width: thick;" visible="true">
                <center>
                    <table >
                        <tr>
                            <td style="width: 100px;" align="Center">Note : </td>
                            <td align="left" colspan="3" style="width: 620px; height: 26px">
                                <asp:TextBox ID="NOTE" onkeypress="return onlyalphanumeric2(event)" runat="server" Width="580px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="NOTE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                    </table>
                </center>  
                </td>
            </tr>
            <tr>
                <td align="center" >
                    <asp:Button ID="btn_Save" runat="server" Text="Save" Width="90px" />&nbsp;&nbsp;
                    <asp:Button ID="btn_Clear" runat="server" Text="Clear" Width="90px" />&nbsp;&nbsp;
                    <asp:Button ID="btn_Exit" runat="server" Text="Exit" Width="90px" />
                </td>
            </tr>
            <tr>
                <td align="center" >
                    <asp:Label ID="Label1" runat="server" Font-Bold="True"  Width="100%" ForeColor="Red" ></asp:Label>
                </td>
            </tr>
        </table>
    </center>
</asp:Content>