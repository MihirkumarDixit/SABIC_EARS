<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.user_maint2" title="Untitled Page" Codebehind="user_maint2.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
    function onlyalphanumeric(e){
        var keynum;
        var keychar;
        var numcheck;
        if(event){
            keynum = e.keyCode;
        }
        else if(e.which){
            keynum = e.which;
        }
        keychar = String.fromCharCode(keynum);
        numcheck = /^([A-Za-z0-9]*)$/;
        return numcheck.test(keychar);
    }
</script>
<strong><span style="text-decoration: underline">User Create / Delete / ResetPassword</span></strong>
<br /><br />
<center>
<table width="800" >
    <tr>
        <td align="right">
        <asp:LinkButton ID="LinkButton1" runat="server"  Font-Bold="true">Back
        </asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        </td>
    </tr>
</table>
</center>
<center>
    <table width="350px" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td colspan="4" style="color:#972296; font-size:medium; font-weight:bold;">-: Create User :-</td>
        </tr>
        <tr>
            <td>User Name :-&nbsp;</td>
            <td>
                <asp:TextBox ID="USER_CREATE" onkeypress="return onlyalphanumeric(event)" runat="server" BackColor="White" MaxLength="10" Width="120px" onfocus="this.style.backgroundColor='#fffacd'; this.style.color='bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="color:Green;">Password will same as UserName
            </td>
        </tr>          
        <tr>
            <td colspan="4">
                <asp:Label ID="lbl_Create" runat="server" Font-Bold="True" Width="100%" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Button ID="btn_Create" runat="server" Text="Create" Width="100px"/>&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btn_Cclear" runat="server" Text="Clear" Width="100px"/>
            </td>
        </tr>
    </table>
</center>
<br />
<br />
<center>
    <table width="350px" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td colspan="4" style="color:#972296; font-size:medium; font-weight:bold;">-: Reset Password :-</td>
        </tr>
        <tr>
            <td>User Name :-&nbsp;</td>
            <td>
                <asp:TextBox ID="USER_RESET" onkeypress="return onlyalphanumeric(event)" runat="server" BackColor="White" MaxLength="10" Width="120px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="color:Green;">Password will same as UserName
            </td>
        </tr>          
        <tr>
            <td colspan="4">
                <asp:Label ID="lbl_Reset" runat="server" Font-Bold="True" Width="100%" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Button ID="btn_Reset" runat="server" Text="Reset" Width="100px"/>&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btn_Rclear" runat="server" Text="Clear" Width="100px"/>
            </td>
        </tr>
    </table>
</center>
<br />
<br />
<center>
    <table width="350px" style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td colspan="4" style="color:#972296; font-size:medium; font-weight:bold;">-: Delete User :-</td>
        </tr>
        <tr>
            <td>User Name :-&nbsp;</td>
            <td>
                <asp:TextBox ID="USER_DELETE" onkeypress="return onlyalphanumeric(event)" runat="server" BackColor="White" MaxLength="10" Width="120px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label ID="lbl_Delete" runat="server" Font-Bold="True" Width="100%" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Button ID="btn_Delete" runat="server" Text="Delete" Width="100px"/>&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btn_DClear" runat="server" Text="Clear" Width="100px"/>
            </td>
        </tr>
    </table>
</center>
</asp:Content>