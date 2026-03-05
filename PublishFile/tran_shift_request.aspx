<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="tran_shift_request.aspx.vb" Inherits="VBDESK_WEB.tran_shift_request" 
    title="Untitled Page" %>
    <%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table style="width: 70%; border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
        <tr>
            <td colspan="4" style="height: 50px; border-bottom: black 1px solid;" 
                align="center">
                <asp:Label ID="Label1" runat="server" CssClass="head" Text="Shift Change Request"></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 20%; height: 25px;" align="right">
                <asp:Label ID="Label2" runat="server" CssClass="text" Text="Emp Code :"></asp:Label></td>
            <td style="width: 30%" align="left">
                <asp:Label ID="lbl_EMP_CODE" runat="server" CssClass="text" Text="Label" Font-Bold="True"></asp:Label></td>
            <td style="width: 20%" align="right">
                <asp:Label ID="Label4" runat="server" CssClass="text" Text="Emp Name :"></asp:Label></td>
            <td style="width: 30%" align="left">
                <asp:Label ID="lbl_EMP_NAME" runat="server" CssClass="text" Text="Label" Font-Bold="True"></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 20%; height: 25px;" align="right">
                <asp:Label ID="Label6" runat="server" CssClass="text" Text="Date :"></asp:Label></td>
            <td style="width: 30%" align="left">
                <eo:DatePicker ID="FRMDATE" runat="server" ControlSkinID="None" DayCellHeight="16"
                    DayCellWidth="24" DisabledDates="" Height="14px" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202"
                    PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205"
                    TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206"
                    Width="120px">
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
            <td style="width: 20%" align="right">
                <asp:Label ID="Label7" runat="server" CssClass="text" Text="Current Shift :"></asp:Label></td>
            <td style="width: 30%" align="left">
                <asp:Label ID="lbl_shift" runat="server" CssClass="text" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 20%; height: 25px;" align="right">
                <asp:Label ID="Label8" runat="server" CssClass="text" Text="New Shift :"></asp:Label></td>
            <td style="width: 30%" align="left">
                <asp:DropDownList ID="SHIFT_CODE" runat="server" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                    onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="75px">
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList></td>
            <td style="width: 20%">
            </td>
            <td style="width: 30%">
            </td>
        </tr>
        <tr>
            <td style="width: 20%; height: 25px;" align="right">
                <asp:Label ID="Label5" runat="server" Text="Remark :"></asp:Label></td>
            <td style="height: 25px;" align="left" colspan="3">
                <asp:TextBox ID="REMARK_EMP" runat="server" AutoCompleteType="Disabled" Width="400px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <asp:Label ID="Label3" runat="server" CssClass="text" ForeColor="Red" Text="Label"
                    Visible="False"></asp:Label><br />
                <asp:Label ID="lbl_mail" runat="server" ForeColor="Red" Text="Label" Visible="False"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="4" style="border-top: black 1px solid; height: 40px" 
                align="center">
                <asp:Button ID="btn_find" runat="server" CssClass="button1" Text="Find" />
                <asp:Button ID="btn_request" runat="server" CssClass="button1" Text="Request" />
                <asp:Button ID="btn_exit" runat="server" CssClass="button1" Text="Exit" />
            </td>
        </tr>
    </table>
</asp:Content>
