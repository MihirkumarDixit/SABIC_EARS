<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_holiday" title="Untitled Page" Codebehind="mst_holiday.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %> 
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var dtpat = /^((((0?[1-9]|[12]\d|3[01])[\.\-\/](0?[13578]|1[02])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|[12]\d|30)[\.\-\/](0?[13456789]|1[012])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|1\d|2[0-8])[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|(29[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))|(((0[1-9]|[12]\d|3[01])(0[13578]|1[02])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|[12]\d|30)(0[13456789]|1[012])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|1\d|2[0-8])02((1[6-9]|[2-9]\d)?\d{2}))|(2902((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00))))$/;
    var name=document.getElementById("<%=HOLI_NAME.ClientID %>").value;
    var date=document.getElementById("<%=HOLI_DATE.ClientID %>").value;
    var matchArray1 = name.match(namepat);
    if(matchArray1 == null){
        alert("Your Holiday Name seems incorrect. Please try again.");
        document.getElementById("<%=HOLI_NAME.ClientID %>").focus();
        return false;
    }
    if (document.getElementById("<%=HOLI_NAME.ClientID%>").value=="" || document.getElementById("<%=HOLI_DATE.ClientID%>").value=="" || document.getElementById("<%=COMP_CODE.ClientID%>").value=="" || document.getElementById("<%=CTG_CODE.ClientID%>").value==""){     
        if(document.getElementById("<%=HOLI_DATE.ClientID%>").value==""){
            document.getElementById("<%=HOLI_DATE.ClientID%>").focus();
            alert("Holiday Date Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=HOLI_NAME.ClientID%>").value==""){
            document.getElementById("<%=HOLI_NAME.ClientID%>").focus();
            alert("Holiday Name Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=COMP_CODE.ClientID%>").value==""){
            document.getElementById("<%=COMP_CODE.ClientID%>").focus();
            alert("Company Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=CTG_CODE.ClientID%>").value==""){
            document.getElementById("<%=CTG_CODE.ClientID%>").focus();
            alert("Category Code Must Not Be Blank");
            return false;
        }
        return true;
    }   
}
function onlyalphanumeric(e){
    var keynum;
    var keychar;
    var numcheck;
    if(event) // IE
      {
      keynum = e.keyCode;
      }
    else if(e.which) // Netscape/Firefox/Opera
      {
      keynum = e.which;
      }
    keychar = String.fromCharCode(keynum);
    numcheck = /^([A-Za-z0-9 ]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>

<asp:Label ID="Label5" runat="server" CssClass="head" Text="Holiday Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    
    
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td align="left" >
            <asp:Label ID="Label1" runat="server" CssClass="text" Text="Holiday Date :"></asp:Label></td>
        <td >
            <eo:DatePicker ID="HOLI_DATE" runat="server" ControlSkinID="None" DayCellHeight="16"
                DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy"
                PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201"
                SelectedDates=""
                TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207"
                TitleRightArrowImageUrl="00040206" VisibleDate="2011-06-01" Width="120px" Height="14px" TitleFormat="">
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
            <%--&nbsp;
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" style="z-index: 102; left: 568px; position: absolute; top: 112px" Font-Bold="True" Font-Size="Larger" ControlToValidate="HOLI_DATE"></asp:RequiredFieldValidator>--%>
            </td>
        <td align="left">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Holiday Name :"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="HOLI_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>&nbsp;
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="HOLI_NAME" Font-Bold="True" Font-Size="Larger"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td align="left">
            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Company Code :"></asp:Label></td>
        <td align="left">
            <asp:DropDownList ID="COMP_CODE" runat="server"  Enabled="False" Width="110px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
             <asp:ListItem></asp:ListItem>
            </asp:DropDownList>&nbsp;
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="COMP_CODE" Font-Bold="True" Font-Size="Larger"></asp:RequiredFieldValidator>
        </td>
        <td align="left">
            <asp:Label ID="Label4" runat="server" CssClass="text" Text="Category Code :"></asp:Label></td>
        <td align="left">
            <asp:DropDownList ID="CTG_CODE" runat="server"  Enabled="False" Width="110px" 
                AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
            <asp:ListItem></asp:ListItem>
            </asp:DropDownList>&nbsp;
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="CTG_CODE" Font-Bold="True" Font-Size="Larger"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td align="center" >
            <asp:CheckBox ID="RH" runat="server" Text=" R.H." Enabled="False" CssClass="text" />
        </td>
    </tr>
</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl1" runat="server" /></center>
    </center>
</asp:Content>

