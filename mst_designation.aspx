<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.master_desicnation" title="Untitled Page" Codebehind="mst_designation.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=DSG_CODE.ClientID %>").value;
    var name=document.getElementById("<%=DSG_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){
        alert("Your Designation Code seems incorrect. Please try again.");
        document.getElementById("<%=DSG_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Designation Name seems incorrect. Please try again.");
         document.getElementById("<%=DSG_NAME.ClientID %>").focus();
         return false;
    }
    if (document.getElementById("<%=DSG_CODE.ClientID%>").value=="" || document.getElementById("<%=DSG_NAME.ClientID%>").value==""){     
        if(document.getElementById("<%=DSG_CODE.ClientID%>").value==""){
            document.getElementById("<%=DSG_CODE.ClientID%>").focus();   
            alert("Designation Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=DSG_NAME.ClientID%>").value==""){
            document.getElementById("<%=DSG_NAME.ClientID%>").focus();
            alert("Designation Name Must Not Be Blank");
            return false;
        }
        return false;
    }   
}
function onlyalphanumeric(e){
    var keynum;
    var keychar;
    var numcheck;
    if(event) // IE
      {
      keynum = e.keyCode;
      }
    else if(e.which) // Netscape/Firefox/Opera
      {
      keynum = e.which;
      }
    keychar = String.fromCharCode(keynum);
    numcheck = /^([A-Za-z0-9 ]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>
    <span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span><asp:Label CssClass="head" ID="Label1" runat="server" Text="Designation  Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <span style="text-transform: uppercase; text-decoration: underline"></span>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td style="height: 26px">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Designation Code :"></asp:Label></td>
        <td style="height: 26px; width: 200px;" align="left">
            <asp:TextBox ID="DSG_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="DSG_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td style="height: 26px"><asp:Label CssClass="text" ID="Label4" runat="server" Text="Designation Name :"></asp:Label></td>
        <td style="height: 26px; width: 200px;">
            <asp:TextBox ID="DSG_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="DSG_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td><asp:Label ID="Label3" runat="server" CssClass="text" Text="Designation Abbr. :" /></td>
        <td align="left" style="width: 200px">
            <asp:TextBox ID="DSG_DESC" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="100" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
        </td>
    </tr>
</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>

