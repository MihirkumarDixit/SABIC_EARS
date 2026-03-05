<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="tran_missing_punch.aspx.vb" Inherits="VBDESK_WEB.tran_missing_punch" 
    title="Missing Punch" %>
    
    <%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table style="width: 80%; border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text" >
        <tr>
            <td align="center">
                <asp:Label ID="Label1" runat="server" CssClass="head" Text="Punch Regularization"></asp:Label></td>
        </tr>
        <tr>
            <td align="center">
                <br />
                <table style="width: 100%">
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label9" runat="server" Text="EmpCode"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="6" style="height: 25px">
                            <asp:Label ID="EMP_CODE" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label10" runat="server" Text="Name"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="6" style="height: 25px">
                            <asp:Label ID="EMP_NAME" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label2" runat="server" CssClass="text" Text="PunchDate"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="2" style="height: 25px">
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
                        <td align="left" colspan="2" style="height: 25px">
                            <asp:Button ID="btn_view" runat="server" CssClass="button1" Text="View" /></td>
                        <td style="height: 25px">
                        </td>
                        <td style="height: 25px">
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="Label6" runat="server" Text="Punch Status"></asp:Label>&nbsp;</td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH1" runat="server" CssClass="text" Text="PUNCH1"></asp:Label></td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH2" runat="server" CssClass="text" Text="PUNCH2"></asp:Label></td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH3" runat="server" CssClass="text" Text="PUNCH3"></asp:Label></td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH4" runat="server" CssClass="text" Text="PUNCH4"></asp:Label></td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH5" runat="server" CssClass="text" Text="PUNCH5"></asp:Label></td>
                        <td align="left" style="border-top: black 1px solid; width: 14%; height: 25px">
                            <asp:Label ID="PUNCH6" runat="server" CssClass="text" Text="PUNCH6"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label3" runat="server" Text="In Time"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="6" style="height: 25px">
                            <asp:TextBox ID="PUNCH_IN" runat="server" Width="100px"></asp:TextBox>
                            <asp:Label ID="Label7" runat="server" Text="[HH:mm]"></asp:Label>
             <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" 
                 ErrorMessage="Enter time in HH:mm Format only" ControlToValidate="PUNCH_IN" 
                                ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label4" runat="server" Text="Out Time"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="6" style="height: 25px">
                            <asp:TextBox ID="PUNCH_OUT" runat="server" Width="100px"></asp:TextBox>
                            <asp:Label ID="Label8" runat="server" Text="[HH:mm]"></asp:Label>
             <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
                 ErrorMessage="Enter time in HH:mm Format only" ControlToValidate="PUNCH_OUT" 
                                ValidationExpression ="^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="height: 25px">
                            <asp:Label ID="Label5" runat="server" Text="Remark"></asp:Label>&nbsp;</td>
                        <td align="left" colspan="6" style="height: 25px">
                            <asp:TextBox ID="REMARK" runat="server" Width="400px"></asp:TextBox></td>
                    </tr>
                </table>
                <br />
                <asp:Label ID="LBL_STATUS" runat="server" Visible="False"></asp:Label><br />
                <asp:Label ID="lbl_mail" runat="server" ForeColor="Red" Text="Label" Visible="False"></asp:Label></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="btn_request" runat="server" CssClass="button1" Text="Request" /><asp:Button
                    ID="btn_exit" runat="server" CssClass="button1" Text="Exit" /></td>
        </tr>
    </table>
    <div style="text-align: center">
        <table style="width: 100%">
            <tr>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
