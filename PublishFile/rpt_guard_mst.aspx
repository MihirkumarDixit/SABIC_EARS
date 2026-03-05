<%@ Page Language="VB" MasterPageFile="~/MasterPage.master"  AutoEventWireup="false" Inherits="VBDESK_WEB.rpt_guard_mst"  Codebehind="rpt_guard_mst.aspx.vb" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
        <table style="position:relative; top:0px;">
            <tr>
                <td>
                    <span style="text-decoration: underline; text-transform: uppercase;">
                        <strong>Guard Gate Report</strong>
                    </span>
                </td>
            </tr>
        </table>        
    <br />
    <table style="position:relative ; top:0px; border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td align="right">Gate&nbsp;</td>
            <td>
                <asp:Label ID="Label1" runat="server" Text="From : "></asp:Label>
            </td>
            <td align="left">
                <asp:DropDownList ID="frm_ddl" runat="server" AppendDataBoundItems="True" Width="150px">
                </asp:DropDownList>
            </td>
            <td align="right"> To :&nbsp;</td>
            <td>
                <asp:DropDownList ID="to_ddl" runat="server" AppendDataBoundItems="True" Width="150px">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="left">
                <asp:Label ID="Label4" runat="server" Text="Date"></asp:Label>
            </td>
            <td >
                <asp:Label ID="Label3" runat="server" Text="From : "></asp:Label>
            </td>
            <td align="left" style="height: 45px; width: 255px;">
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
            </td>
            <td>
                <asp:Label ID="Label2" runat="server" Text="To : "></asp:Label>
            </td>
            <td align="left" >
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
            </td>
        </tr>
        <tr align="center">
            <td align="center" colspan="6">
                <asp:Button ID="gen" runat="server" Text="GENERATE" Width="120px" />&nbsp;&nbsp;
                <asp:Button ID="exit1" runat="server" Text="EXIT" Width="100px" />
            </td>
        </tr>
    </table>
    <center>
        <table style="position:relative; top:0px; border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge; left: 0px;">
            <tr>
                <td>
                    <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" DisplayToolbar="True"
                    HasToggleParameterPanelButton="False" HasPageNavigationButtons="True" HasGotoPageButton="True" HasSearchButton="True"
                    ToolPanelView="None" HasCrystalLogo="False" HasToggleGroupTreeButton="false"
                    ReuseParameterValuesOnRefresh="True" HasExportButton="True" Visible="True"
                    Style="z-index: 19; left: 0px; position: relative; top: 0px"/>&nbsp;
                </td>
            </tr>

        </table>
    </center>
    </center>

</asp:Content>