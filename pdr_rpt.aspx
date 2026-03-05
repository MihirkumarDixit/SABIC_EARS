<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.pdr_rpt" title="Untitled Page" Codebehind="pdr_rpt.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
        <table style="width: 100%">
            <tr>
                <td style="height: 30px" align="center">
                    <asp:Label ID="Label1" runat="server" CssClass="head"></asp:Label></td>
            </tr>
            <tr>
                <td align="center">
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
        <tr>
            <td align="left" style="height: 24px">Company</td>
            <td align="left" colspan="2">
                <asp:DropDownList ID="CMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" DataTextField="COMP_NAME" DataValueField="COMP_NAME" Width="100%" CssClass="ctr">
                </asp:DropDownList>
            </td>
            <td colspan="4" align="right">
                <asp:Button ID="btn_SelectAll" runat="server" Text="Select All" CssClass="button1"/>&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
         </tr>
        <tr>
            <td style="height: 24px" align="left">Location</td>
            <td>From</td>
            <td style="width: 255px;">
                <asp:DropDownList ID="LOC_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="LOC_NAME" DataValueField="LOC_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
                </asp:DropDownList>
            </td>
            <td colspan="2">To</td>
            <td>
                <asp:DropDownList ID="LOC_TO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="LOC_NAME" DataValueField="LOC_NAME" Width="250px" CssClass="ctr">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="left" style="height: 24px">Department&nbsp;</td>
            <td>From</td>
            <td style="width: 255px">
                <asp:DropDownList ID="DEPT_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="DEPT_NAME" DataValueField="DEPT_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
                </asp:DropDownList>
            </td>
            <td colspan="2">To</td>
            <td>
                <asp:DropDownList ID="DEPT_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"   DataTextField="DEPT_NAME" DataValueField="DEPT_NAME" Width="250px" CssClass="ctr">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="left" style="height: 24px">Designation&nbsp;</td>
            <td>From</td>
            <td style="width: 255px">
                <asp:DropDownList ID="DSG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="DSG_NAME" DataValueField="DSG_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
                </asp:DropDownList>
            </td>
            <td colspan="2">To</td>
            <td>
                <asp:DropDownList ID="DSG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="DSG_NAME" DataValueField="DSG_NAME" Width="250px" CssClass="ctr">
                </asp:DropDownList>
            </td>
        </tr>
    <tr>
        <td align="left" style="height: 24px">Grade</td>
        <td >From</td>
        <td style="width: 255px;">
            <asp:DropDownList ID="GRD_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="GRD_NAME" DataValueField="GRD_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
            </asp:DropDownList>
        </td>
        <td colspan="2" style="height: 24px">To</td>
        <td style="height: 24px">
            <asp:DropDownList ID="GRD_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="GRD_NAME" DataValueField="GRD_NAME" Width="250px" CssClass="ctr">
            </asp:DropDownList>    
        </td>
    </tr>
        <tr>
            <td align="left" style="height: 24px">
                Area</td>
            <td>
                From</td>
            <td style="width: 255px">
                <asp:DropDownList ID="AREA_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="AREA_NAME" DataValueField="AREA_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
                </asp:DropDownList></td>
            <td colspan="2" style="height: 24px">
                To</td>
            <td style="height: 24px">
                <asp:DropDownList ID="AREA_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="AREA_NAME" DataValueField="AREA_NAME" Width="250px" CssClass="ctr">
                </asp:DropDownList></td>
        </tr>
        <tr>
            <td align="left" style="height: 24px">
                SBU</td>
            <td>
                From</td>
            <td style="width: 255px">
                <asp:DropDownList ID="SBU_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="SBU_NAME" DataValueField="SBU_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
                </asp:DropDownList></td>
            <td colspan="2" style="height: 24px">
                To</td>
            <td style="height: 24px">
                <asp:DropDownList ID="SBU_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="SBU_NAME" DataValueField="SBU_NAME" Width="250px" CssClass="ctr">
                </asp:DropDownList></td>
        </tr>
    <tr>
        <td align="left" style="height: 24px">Category</td>
        <td style="height: 24px">From</td>
        <td style="height: 24px; width: 255px;">
            <asp:DropDownList ID="CTG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px" AutoPostBack="True" CssClass="ctr">
            </asp:DropDownList>
        </td>
        <td colspan="2" style="height: 24px">To</td>
        <td style="height: 24px">
            <asp:DropDownList ID="CTG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px" CssClass="ctr">
            </asp:DropDownList>    
        </td>
    </tr>
<%--    <tr>
        <td align="left" style="height: 24px">Shift</td>
        <td style="height: 24px">From</td>
        <td style="height: 24px; width: 255px;">
            <asp:DropDownList ID="SHIFT_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px" AutoPostBack="True">
            </asp:DropDownList>
        </td>
        <td colspan="2" style="height: 24px">To</td>
        <td style="height: 24px">
            <asp:DropDownList ID="SHIFT_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px">
            </asp:DropDownList>    
        </td>
    </tr>--%>
    <tr>
        <td align="left" style="height: 26px" >Employee</td>
        <td style="height: 26px">From</td>
        <td style="height: 26px; width: 255px;">
            <asp:TextBox ID="txtDisplay" runat="server" Width="110px" CssClass="ctr"></asp:TextBox>
            <asp:DropDownList ID="EMP_FRM" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="130px" CssClass="ctr" >
            </asp:DropDownList>
        </td>
        <td colspan="2" style="height: 26px">To</td>
        <td style="height: 26px; width: 255px;">
            <asp:TextBox ID="txtDisplay1" runat="server" Width="110px" CssClass="ctr"></asp:TextBox>
            <asp:DropDownList ID="EMP_TO" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="130px" CssClass="ctr">
            </asp:DropDownList>    
        </td>
    </tr>
        <tr>
            <td align="left" style="height: 26px">
            </td>
            <td style="height: 26px">
            </td>
            <td style="width: 255px; height: 26px">
            <asp:DropDownList ID="SEC_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="SEC_NAME" DataValueField="SEC_NAME" Width="250px" AutoPostBack="True" Enabled="False" Visible="False" CssClass="ctr">
            </asp:DropDownList></td>
            <td colspan="2" style="height: 26px">
            </td>
            <td style="width: 255px; height: 26px">
            <asp:DropDownList ID="SEC_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="SEC_NAME" DataValueField="SEC_NAME" Width="250px" Enabled="False" Visible="False" CssClass="ctr">
            </asp:DropDownList></td>
        </tr>
        <tr>
            <td align="left" style="height: 45px">
                <asp:Label ID="Label4" runat="server" Text="Date"></asp:Label>
            </td>
            <td style="height: 45px">
                <asp:Label ID="Label3" runat="server" Text="From"></asp:Label>
                <asp:Label id="Label5" runat="server" Text="Month" Visible="False" ></asp:Label>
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
            <asp:DropDownList ID="cmb_month" runat="server" Visible="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                <asp:ListItem Value="1">January</asp:ListItem>
                <asp:ListItem Value="2">February</asp:ListItem>
                <asp:ListItem Value="3">March</asp:ListItem>
                <asp:ListItem Value="4">April</asp:ListItem>
                <asp:ListItem Value="5">May</asp:ListItem>
                <asp:ListItem Value="6">June</asp:ListItem>
                <asp:ListItem Value="7">July</asp:ListItem>
                <asp:ListItem Value="8">August</asp:ListItem>
                <asp:ListItem Value="9">September</asp:ListItem>
                <asp:ListItem Value="10">October</asp:ListItem>
                <asp:ListItem Value="11">November</asp:ListItem>
                <asp:ListItem Value="12">December</asp:ListItem>
            </asp:DropDownList>
            </td>
            <td colspan="2" style="height: 45px">
                <asp:Label ID="Label2" runat="server" Text="To"></asp:Label>
                <asp:Label id="Label6" runat="server" Text="Year" Visible="False"></asp:Label>
            </td>
            <td align="left" style="height: 45px">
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
            <asp:DropDownList ID="cmb_year" runat="server" Visible="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"></asp:DropDownList></td>
        </tr>            
        <tr>
            <td align="left" style="height: 45px">
            </td>
            <td style="height: 45px">
                <asp:Label ID="lbl_leave" runat="server" Text="Leave" Visible="False"></asp:Label></td>
            <td align="left" style="width: 255px; height: 45px">
                <asp:DropDownList ID="DDL_LEAVE" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px" AutoPostBack="True" Visible="False" CssClass="ctr">
                </asp:DropDownList></td>
            <td colspan="2" style="height: 45px">
            </td>
            <td align="left" style="height: 45px">
            </td>
        </tr>
    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="gen" runat="server" Text="GENERATE" CssClass="button1" />
                    <asp:Button ID="exit1" runat="server" Text="EXIT" CssClass="button1"/></td>
            </tr>
        </table>
    </center>
</asp:Content>

