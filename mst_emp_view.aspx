<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_emp_view" title="Untitled Page" Codebehind="mst_emp_view.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<center>
    <span style="text-decoration: underline; text-transform: uppercase;"><strong>employee report - List of field to be shown </strong></span>
</center>
<center>&nbsp;</center>
    <center>
        <span style="text-transform: uppercase; text-decoration: underline"><strong></strong></span>
        <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
            <tr>
                <td colspan="10">-: List of Fileds shown in Report :-</td>
            </tr>
            <tr>
                <td align="left">
                    <asp:CheckBox ID="Department" Text="Department"  runat="server"/>
                </td>
                <td align="left" >
                    <asp:CheckBox ID="BirthDate" Text="BirthDate"  runat="server"/>
                </td>
                <td align="left" >
                    <asp:CheckBox ID="Address" Text="Address"  runat="server"/>
                </td>
                <td align="left" >
                    <asp:CheckBox ID="Valid" Text="Valid"  runat="server"/>
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <asp:Button ID="OK" runat="server" Text="OK" Width="100px" />
                </td>
            </tr>
        </table>
    </center>
</asp:Content>

