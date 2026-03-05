<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_dept" title="Untitled Page" Codebehind="mst_dept.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;

    var code=document.getElementById("<%=DEPT_CODE.ClientID %>").value;
    var name=document.getElementById("<%=DEPT_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
     
    if(matchArray1 == null){
        alert("Your Department Code seems incorrect. Please try again.");
        document.getElementById("<%=DEPT_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Department Name seems incorrect. Please try again.");
         document.getElementById("<%=DEPT_NAME.ClientID %>").focus();
         return false;
    }
    if (document.getElementById("<%=DEPT_CODE.ClientID%>").value=="" || document.getElementById("<%=DEPT_NAME.ClientID%>").value=="" ){     
        if(document.getElementById("<%=DEPT_CODE.ClientID%>").value==""){
            document.getElementById("<%=DEPT_CODE.ClientID%>").focus();   
            alert("Department Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=DEPT_NAME.ClientID%>").value==""){
            document.getElementById("<%=DEPT_NAME.ClientID%>").focus();
            alert("Department Name Must Not Be Blank");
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
    <span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span>
    <asp:Label CssClass="head" ID="Label6" runat="server" Text="Department  Master "></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <span style="text-transform: uppercase; text-decoration: underline"><strong></strong>
        </span>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td align="left" style="width: 208px">
            <asp:Label ID="Label1" runat="server" CssClass="text" Text="Department Code :"></asp:Label></td>
        <td style="width: 200px" align="left">
            <asp:TextBox ID="DEPT_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="DEPT_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td align="left" style="width: 187px">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Department Name :"></asp:Label></td>
        <td style="width: 200px" align="left">
            <asp:TextBox ID="DEPT_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="100" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="DEPT_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
    <td style="height: 26px; width: 208px;" align="left"><asp:Label CssClass="text" ID="Label3" runat="server" Text="Department Description :"></asp:Label></td>
        <td align="left" style="width: 184px; height: 26px">
            <asp:TextBox ID="DEPT_DESC" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="100" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox></td>
        <td align="left" style="height: 26px; width: 187px;"></td>
        <td style="height: 26px; width: 200px;" align="left">
            &nbsp;</td>
    </tr>
</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>

