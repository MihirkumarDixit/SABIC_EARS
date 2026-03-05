<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.emp_rpt" title="Untitled Page" Codebehind="emp_rpt.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
        <table style="width: 100%; vertical-align: middle; text-transform: capitalize; text-align: center;" class="text">
            <tr>
                <td align="center">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Font-Underline="True" CssClass="head"></asp:Label></td>
            </tr>
            <tr>
                <td align="center">
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td align="center" colspan="6" style="height: 52px">
                <table style="width:100%; border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                    <tr>
                        <td colspan="6" align="center">
                            <asp:Label ID="Label7" runat="server" CssClass="text" Text="Employee Code"></asp:Label>&nbsp;
                            <asp:Label ID="lbl_EMP_CODE" runat="server" Text="Label" Width="120px" Font-Bold="True" ForeColor="Green" CssClass="text"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Label8" runat="server" CssClass="text" Text="Employee Name"></asp:Label>&nbsp;
                            <asp:Label ID="lbl_EMP_NAME" runat="server" Text="Label" Width="200px" Font-Bold="True" ForeColor="Green" CssClass="text"></asp:Label>
                        </td>
                    </tr>
                </table> 
            </td>
        </tr>
        <tr>
            <td align="left">
                <asp:Label ID="Label4" runat="server" Text="Date" CssClass="text"></asp:Label>
            </td>
            <td>
                <asp:Label ID="Label3" runat="server" Text="From" CssClass="text"></asp:Label>
                <asp:Label id="Label5" runat="server" Text="Month" Visible="False" CssClass="text" ></asp:Label>
                </td>
            <td align="left">
                <eo:DatePicker ID="frm_dt" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" VisibleDate="2011-07-01" Width="120px">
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
                <asp:DropDownList ID="cmb_month" runat="server" Visible="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                    <asp:ListItem>January</asp:ListItem>
                    <asp:ListItem>February</asp:ListItem>
                    <asp:ListItem>March</asp:ListItem>
                    <asp:ListItem>April</asp:ListItem>
                    <asp:ListItem>May</asp:ListItem>
                    <asp:ListItem>June</asp:ListItem>
                    <asp:ListItem>July</asp:ListItem>
                    <asp:ListItem>August</asp:ListItem>
                    <asp:ListItem>September</asp:ListItem>
                    <asp:ListItem>October</asp:ListItem>
                    <asp:ListItem>November</asp:ListItem>
                    <asp:ListItem>December</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td colspan="2">
                <asp:Label ID="Label2" runat="server" Text="To" CssClass="text"></asp:Label>
                <asp:Label id="Label6" runat="server" Text="Year" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td align="left">
                <eo:DatePicker ID="to_dt" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" DisabledDates="" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" SelectedDates="" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" VisibleDate="2011-07-01" Width="120px">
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
            <asp:DropDownList ID="cmb_year" runat="server" Visible="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:DropDownList>
            </td>
        </tr>            
    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="gen" runat="server" Text="GENERATE" CssClass="button1" />
                    <asp:Button ID="exit1" runat="server" Text="EXIT" CssClass="button1"/></td>
            </tr>
        </table>
    </center>
    <center>
        &nbsp;</center>
    <center>&nbsp;</center>
    <center>
        &nbsp;</center>
</asp:Content>

