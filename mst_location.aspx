<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_location" title="Untitled Page" Debug="true"  Codebehind="mst_location.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
    function validate() {
    }
    function onlyalphanumeric(e) {
        var keynum;
        var keychar;
        var numcheck;
        if (event) {
            keynum = e.keyCode;
        }
        else if (e.which) {
            keynum = e.which;
        }
        keychar = String.fromCharCode(keynum);
        numcheck = /^([A-Za-z0-9 ]*)$/;
        return numcheck.test(keychar);
    }
    function onlynumeric(e) {
        var keynum;
        var keychar;
        var numcheck;
        if (event) {
            keynum = e.keyCode;
        }
        else if (e.which) {
            keynum = e.which;
        }
        keychar = String.fromCharCode(keynum);
        numcheck = /^([0-9]*)$/;
        return numcheck.test(keychar);
    }
</script>
<center>
    <asp:Label CssClass="head" ID="Label1" runat="server" Text="Location Master "></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="Location Code :"></asp:Label></td>
                <td>
                    <asp:TextBox ID="LOC_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="LOC_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Location Name :"></asp:Label></td>
                <td>
                    <asp:TextBox ID="LOC_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="LOC_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <center>&nbsp;</center>
        <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
    </center>
</asp:Content>



