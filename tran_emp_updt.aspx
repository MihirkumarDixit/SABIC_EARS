<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_emp_updt" title="Untitled Page" Codebehind="tran_emp_updt.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center><span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span></center>
    <center>
        <asp:Label ID="Label3" runat="server" CssClass="head" Text="Employee Information Updation"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td align="left" colspan="2">
                <asp:Label ID="Label2" runat="server" CssClass="text" Text="Emp Code :"></asp:Label>&nbsp;
                <asp:TextBox ID="EMP_CODE" runat="server" AutoPostBack="True"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Bold="True"></asp:RequiredFieldValidator>
            </td>
            <td align="left" colspan="2">
                <asp:Label ID="Label4" runat="server" CssClass="text" Text="Employee Name :"></asp:Label>&nbsp;
                <asp:TextBox ID="EMP_NAME" runat="server" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td align ="left">
                <asp:Label ID="Label5" runat="server" CssClass="text" Text="Effective Date :"></asp:Label>&nbsp;</td>
            <td align ="left">
                <eo:DatePicker ID="START_DATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" Width="120px" PickerFormat="dd/MM/yyyy">
                    <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                    <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                    <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                    <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                    <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                    <MonthStyle CssText="background-color:white;cursor:hand;font-family:verdana;font-size:8pt;" />
                    <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                    <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                    <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
                </eo:DatePicker>
            </td>
        </tr>
        <tr>
            <td align="left" colspan="4">
                <asp:Label ID="Label6" runat="server" CssClass="text" Text="Change Value :"></asp:Label>&nbsp;
                <asp:DropDownList ID="KEYVAL" runat="server" Width="130px" AutoPostBack="True"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="KEYVAL" Font-Bold="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="left" colspan="2">
                <asp:Label ID="Label7" runat="server" CssClass="text" Text="Old Value :"></asp:Label>&nbsp;
                <asp:DropDownList ID="OLDVAL" runat="server" Width="160px"></asp:DropDownList>
            </td>
            <td align="left" colspan="2">
                <asp:Label ID="Label8" runat="server" CssClass="text" Text="New Value :"></asp:Label>&nbsp;
                <asp:DropDownList ID="NEWVAL" runat="server" Width="160px"></asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red" CssClass="text"></asp:Label>
            </td>
        </tr>
    </table>
</center> 
<br />
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td>
                <asp:Button ID="Save" runat="server" Text="Save" CssClass="button1"/>&nbsp;
                <asp:Button ID="Revert" runat="server" Text="Clear" CausesValidation="False" CssClass="button1"/>&nbsp;
                <asp:Button ID="btn_Exit" runat="server" Text="Exit" CausesValidation="False" CssClass="button1"/>
            </td>
        </tr>
    </table>
</center>
</asp:Content>

