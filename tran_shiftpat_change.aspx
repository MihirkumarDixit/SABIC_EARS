<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_shiftpat_change" title="Untitled Page" Codebehind="tran_shiftpat_change.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">

// <!CDATA[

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

function TABLE1_onclick() {

}

// ]]>
</script>

    <asp:Label ID="Label3" runat="server" CssClass="head" Text="Shift Pattern Change "></asp:Label><br />
    <br />
    <center>
<table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" id="TABLE1" onclick="return TABLE1_onclick()">
    <tr>
        <td align="left" >
            <asp:Label ID="Label4" runat="server" CssClass="text" Text="Employee Code : "></asp:Label></td>
        <td align="left" >
            <asp:TextBox ID="EMP_CODE" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="120px"></asp:TextBox>
            &nbsp;
        </td>
        <td align="left" >
            <asp:Label ID="Label5" runat="server" Text="Employee Name :" CssClass="text"></asp:Label>&nbsp;</td>
        <td align="left" >
            <asp:TextBox ID="EMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" Width="200px"></asp:TextBox>&nbsp;
        </td>
    </tr>
    <tr>
        <td align="left" >
            <asp:Label ID="Label6" runat="server" CssClass="text" Text="Old Shift Pattern :"></asp:Label>&nbsp;</td>
        <td align="left" >
            <asp:TextBox ID="OLD_SHIFT_PAT_CODE" runat="server" Width="80px" Enabled="False"></asp:TextBox>
        </td>
        <td align="left" >
            <asp:Label ID="Label7" runat="server" CssClass="text" Text="New Shift Pattern :"></asp:Label>&nbsp;</td>
        <td align="left" >
            <asp:DropDownList ID="SHIFT_PAT_CODE" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="80px" AppendDataBoundItems="True">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td align="right" >
            <asp:Label ID="Label8" runat="server" CssClass="text" Text="Effect From Date :"></asp:Label>&nbsp;&nbsp;</td>
        <td align="left">
            <eo:DatePicker ID="EFFECT_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="128px">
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
        <td align="left" >
            <asp:Label ID="Label9" runat="server" CssClass="text" Text="Rem Shift Count :"></asp:Label>&nbsp;</td>
        <td align="left" >
            <asp:TextBox ID="REM_SHIFT_CNT" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="80px" onkeypress="return onlynumeric(event)" MaxLength="2"></asp:TextBox>
        </td>
        <td align="left" >
            <asp:Label ID="Label10" runat="server" CssClass="text" Text="Rem Day :"></asp:Label></td>
        <td align="left" >
            <asp:TextBox ID="REM_DAY" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="80px" onkeypress="return onlynumeric(event)" MaxLength="1"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td colspan="6" style="border-bottom-width: thick;" visible="true">
            <asp:Label id="Label2" runat="server" ForeColor="Green" Text="In Display Grid, 1st Row Schedule will be Old Schedule" CssClass="text"></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="6" style="border-bottom-width: thick;" visible="true">
            <asp:Label id="Label1" runat="server" ForeColor="Green" Text="In Display Grid, 2nd Row Schedule will be effected" CssClass="text"></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="6" style="border-bottom-width: thick;" visible="true">
            <asp:Label id="Label32" runat="server" Font-Bold="True" ForeColor="Red" CssClass="text"></asp:Label>
        </td>
    </tr>
</table>
</center>
<center>&nbsp;</center>
<center>
    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td>
                <asp:Button id="Find1" runat="server" Text="Find" CausesValidation="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="Save1" runat="server" Text="Save" CausesValidation="False" 
                    CssClass="button1"></asp:Button>&nbsp;<asp:Button 
                    ID="Button1" runat="server" Text="Save New" CssClass="button1" />
        &nbsp;<asp:Button id="exit1" runat="server" Text="Exit" CssClass="button1"></asp:Button>
            </td>
        </tr>
    </table>
</center>
<center>&nbsp;</center>
<center>
    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td>
                <asp:GridView ID="GridView1" runat="server" CssClass="text" >
                </asp:GridView>
            </td>
        </tr>
    </table>
</center>  
</asp:Content>

