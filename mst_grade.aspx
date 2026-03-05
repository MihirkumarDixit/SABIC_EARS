<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_grade" title="Untitled Page" Codebehind="mst_grade.aspx.vb" %>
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
     <asp:Label ID="Label5" runat="server" CssClass="head" Font-Bold="False" Font-Underline="False"
            Text="Grade  Master "></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        </center>
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
        <td style="height: 24px; width: 150px;" align="right">
            <asp:Label ID="Label1" runat="server" CssClass="text" Text="Grade Code :"></asp:Label></td>
        <td style="height: 24px" align="left">
            <asp:TextBox ID="GRD_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="GRD_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td style="height: 24px; width: 150px;" align="right">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Grade Name :"></asp:Label></td>
        <td style="height: 24px" align="left">
            <asp:TextBox ID="GRD_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="GRD_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td style="height: 24px; width: 150px;" align="right">
            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Grade Abbr. :"></asp:Label></td>
        <td style="height: 24px; width: 163px;" align="left">
            <asp:TextBox ID="GRD_ABBR" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
        </td>
        
    </tr>
    <tr style="height: 13px">
        <td colspan="6" style="border-bottom-width: thick;" visible="true">
        </td>
    </tr>
<%--    <tr>
        <td colspan="3">
            <asp:CheckBox ID="WOCLUB" runat="server" Text="Absent on either side will not lapse WO " Enabled="False" AutoPostBack="True" />
        </td>
        <td colspan="3">
            <asp:CheckBox ID="WOCOVER" runat="server" Text="Absent on both side will lapse WO " Enabled="False" AutoPostBack="True"/>
        </td>
    </tr>
    <tr>
        <td colspan="3" style="height: 22px">
            <asp:CheckBox ID="PHCLUB" runat="server" Text="Absent on either side will not lapse PH " Enabled="False" AutoPostBack="True"/>
        </td>
        <td colspan="3" style="height: 22px">
            <asp:CheckBox ID="PHCOVER" runat="server" Text="Absent on both side will lapse PH " Enabled="False" AutoPostBack="True"/>
        </td>
    </tr>--%>
</table>
</center>
    <center>
    <center>
        &nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
    </center>
</asp:Content>


