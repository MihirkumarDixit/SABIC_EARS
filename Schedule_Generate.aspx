<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeBehind="Schedule_Generate.aspx.vb" Inherits="VBDESK_WEB.Schedule_Generate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table style="border: thin solid #000000; width: 60%">
        <tr>
            <td align="center" colspan="3" height="30">
                <asp:Label ID="Label11" runat="server" CssClass="head" Text="Schedule Generate"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="3" height="30">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="Label12" runat="server" CssClass="text" Text="Month"></asp:Label>
                <asp:DropDownList ID="ddl_month" runat="server">
                </asp:DropDownList>
            </td>
            <td align="center">
                <asp:Label ID="Label13" runat="server" CssClass="text" Text="Year"></asp:Label>
                <asp:DropDownList ID="ddl_year" runat="server">
                </asp:DropDownList>
            </td>
            <td align="center">
                <asp:CheckBox ID="chk_ow" runat="server" CssClass="text" Text="OverWrite" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Label ID="lbl_msg" runat="server" CssClass="text"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Button ID="btn_gen" runat="server" CssClass="button1" Text="Generate" />
                &nbsp;
                <asp:Button ID="btn_exit" runat="server" CssClass="button1" Text="Exit" />
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Label ID="lbl_error" runat="server" CssClass="text"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                &nbsp;</td>
        </tr>
    </table>
</asp:Content>
