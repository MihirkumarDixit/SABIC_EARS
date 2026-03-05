<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mstrpt" title="Untitled Page" Codebehind="mstrpt.aspx.vb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
    <center>
        &nbsp;</center>
    <div style="text-align: center">
        <table style="width: 100%">
            <tr>
                <td align="center">
        <asp:Label ID="Label1" runat="server" CssClass="head" Text="Master Report"></asp:Label></td>
            </tr>
            <tr>
                <td align="center">
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr >
            <td align="left" colspan="4">
                <asp:Label ID="Label2" runat="server" CssClass="text" Text="Select Option for Master : "></asp:Label>
                <asp:DropDownList ID="sel_mst" runat="server" AutoPostBack="True" Width="140px">
                    <asp:ListItem></asp:ListItem>
                    <asp:ListItem Enabled="False">Section</asp:ListItem>
                    <asp:ListItem>Designation</asp:ListItem>
                    <asp:ListItem>Department</asp:ListItem>
                    <asp:ListItem>Location</asp:ListItem>
                    <asp:ListItem>Grade</asp:ListItem>
                    <asp:ListItem>Shift</asp:ListItem>
                    <asp:ListItem>Shift Pattern</asp:ListItem>
                    <asp:ListItem>Leave</asp:ListItem>
                    <asp:ListItem>Category</asp:ListItem>
                    <asp:ListItem>Holiday</asp:ListItem>
                    <asp:ListItem>Company</asp:ListItem>
                    <asp:ListItem>Employee</asp:ListItem>
                    <asp:ListItem>Reader Location</asp:ListItem>
                    <asp:ListItem>Area</asp:ListItem>
                    <asp:ListItem>SBU</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="right">
                <asp:Label ID="Label3" runat="server" CssClass="text" Text="From :"></asp:Label>&nbsp;</td>
            <td align="left">
                <asp:DropDownList ID="frm_ddl" runat="server" AppendDataBoundItems="True" DataTextField="DEPT_NAME" DataValueField="DEPT_NAME" AutoPostBack="True" Width="150px">
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td align="right">
                <asp:Label ID="Label4" runat="server" CssClass="text" Text="To :"></asp:Label>&nbsp;</td>
            <td>
                <asp:DropDownList ID="to_ddl" runat="server" AppendDataBoundItems="True" Width="150px">
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                <asp:Button ID="gen" runat="server" Text="GENERATE" CssClass="button1" />
                <asp:Button ID="exit1" runat="server" Text="EXIT" CssClass="button1" /></td>
            </tr>
        </table>
    </div>
    <br />
    <br />
    <br />    
    <center>&nbsp;</center>
    <br />
    <center>&nbsp;</center>

</asp:Content>


