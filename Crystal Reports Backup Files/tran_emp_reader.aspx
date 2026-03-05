<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_emp_reader" title="Untitled Page" Codebehind="tran_emp_reader.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<center><strong><span style="text-decoration: underline; text-transform: uppercase;"></span></strong>
    <asp:Label ID="Label4" runat="server" CssClass="head" Text="Employee Reader Location Allowed / Disallowed"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td align="right">
                <asp:Label ID="Label5" runat="server" CssClass="text" Text="Employee Code :-"></asp:Label>&nbsp;</td>
            <td align="center">
                <asp:TextBox ID="txt_Staffno" runat="server" Font-Bold="True" Font-Names="Verdana" MaxLength="10" Width="120px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
            <td align="center">
                <asp:Button ID="btn_Generate" runat="server" Text="Generate" CssClass="button1" />
            </td>
        </tr>
    </table>
</center>
<center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
        <tr>
            <td colspan="10" align ="center" ><strong>
                <asp:Label ID="Label6" runat="server" CssClass="text" Text="-: List of Readers :-"></asp:Label></strong></td>
        </tr>
        <tr>
            <td rowspan="10" align="right">
                <asp:Label ID="Label2" runat="server" Text="Not Allowed :- " ForeColor="Blue" Font-Bold="True" Font-Names="Arial" CssClass="text"></asp:Label>
            </td>
            <td rowspan="10" align="right" style="height:80%;">
                <asp:ListBox ID="ListBox1" runat="server" TabIndex="10" Width="200px" Height="400px" Font-Names="Verdana" CssClass="text"></asp:ListBox>
            </td>
            <td align="center">
                <asp:Button ID="Button1" runat="server" Text=">" TabIndex="12" Font-Bold="False" Font-Names="Rod" Font-Size="Large" EnableTheming="True" CssClass="button1" />
            </td>
            <td rowspan="10" align="left"  style="height:80%;">
                <asp:ListBox ID="ListBox2" runat="server" TabIndex="11" Width="200px" Height="400px" Font-Names="Verdana" CssClass="text"></asp:ListBox>
            </td>
            <td rowspan="10" align="left">
                <asp:Label ID="Label3" runat="server" Text=" -: Allowed" ForeColor="Green" Font-Bold="True" Font-Names="Arial" CssClass="text"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="Button2" runat="server" Text=">>" Visible="False" TabIndex="13" Font-Bold="False" Font-Names="Rod" Font-Size="Large" Enabled="False" CssClass="button1" />
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="Button3" runat="server" Text="<" TabIndex="14" Font-Bold="False" Font-Names="Rod" Font-Size="Large" CssClass="button1" />
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="Button4" runat="server" Text="<<" Visible="False" TabIndex="15" Font-Bold="False" Font-Names="Rod" Font-Size="Large" Enabled="False" CssClass="button1" />
            </td>
        </tr>
    </table>
</center>
<br />
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
        <tr>
            <td align="center" colspan="8">
                <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td >
                <asp:Button ID="btn_Save" runat="server" Text="Save" Width="100px" />
            </td>
            <td>&nbsp;</td>
            <td>
                <asp:Button ID="exit1" runat="server" Text="Exit" Width="100px" />
            </td>
        </tr>
    </table>
</center>
</asp:Content>

