<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_category" Title="Untitled Page" CodeBehind="mst_category.aspx.vb" %>

<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        function validate() {
            var codepat = /^([A-Za-z0-9 ]*)$/;
            var namepat = /^([A-Za-z0-9 ]*)$/;
            var code = document.getElementById("<%=CTG_CODE.ClientID %>").value;
    var name = document.getElementById("<%=CTG_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if (matchArray1 == null) {
        alert("Your Category Code seems incorrect. Please try again.");
        document.getElementById("<%=CTG_CODE.ClientID %>").style.background = '#F7F6F3';
        document.getElementById("<%=CTG_CODE.ClientID %>").focus();
        return false;
    }
    if (matchArray2 == null) {
        alert("Your Category Name seems incorrect. Please try again.");
        document.getElementById("<%=CTG_NAME.ClientID %>").focus();
        document.getElementById("<%=CTG_CODE.ClientID %>").style.background = '#F7F6F3';
        return false;
    }
    if (document.getElementById("<%=CTG_CODE.ClientID%>").value == "" || document.getElementById("<%=CTG_NAME.ClientID%>").value == "") {
        if (document.getElementById("<%=CTG_CODE.ClientID%>").value == "") {
            document.getElementById("<%=CTG_CODE.ClientID%>").focus();
            alert("Category Code Must Not Be Blank");
            return false;
        }
        if (document.getElementById("<%=CTG_NAME.ClientID%>").value == "") {
            document.getElementById("<%=CTG_NAME.ClientID%>").focus();
                    alert("Category Name Must Not Be Blank");
                    return false;
                }
                return false;
            }
        }
        function onlyalphanumeric(e) {
            var keynum;
            var keychar;
            var numcheck;
            if (event) // IE
            {
                keynum = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                keynum = e.which;
            }
            keychar = String.fromCharCode(keynum);
            numcheck = /^([A-Za-z0-9 ]*)$/;
            return numcheck.test(keychar);
        }
    </script>
    <center>
        <span style="text-decoration: underline; text-transform: uppercase;"><strong></strong></span>
        <asp:Label CssClass="head" ID="Label1" runat="server" Text="Category Master" />&nbsp;</center>
    <center>
        <br />
        <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td align="left">
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="Category Code :"></asp:Label></td>
                <td style="width: 200px" align="left">
                    <asp:TextBox ID="CTG_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" CssClass="text" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="CTG_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>

                <td align="left">
                    <asp:Label CssClass="text" ID="Label4" runat="server" Text="Category Name :"></asp:Label></td>
                <td style="width: 200px">
                    <asp:TextBox ID="CTG_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="CTG_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label CssClass="text" ID="Label3" runat="server" Text="Category Description :"></asp:Label></td>
                <td align="left" style="width: 179px">
                    <asp:TextBox ID="CTG_DESC" runat="server" Enabled="False" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';"
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                </td>
            </tr>
        </table>
        <asp:TextBox ID="STARTDAY" runat="server" Enabled="False" Visible="False">1</asp:TextBox></center>
    <center>&nbsp;</center>
    <center>
        <uc1:btnctrl ID="btnctrl" runat="server" />
    </center>
</asp:Content>


