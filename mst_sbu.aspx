<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="mst_sbu.aspx.vb" Inherits="VBDESK_WEB.mst_sbu" 
    title="Untitled Page" %>
    
    <%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;

    var code=document.getElementById("<%=SBU_CODE.ClientID %>").value;
    var name=document.getElementById("<%=SBU_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
     
    if(matchArray1 == null){
        alert("Your Department Code seems incorrect. Please try again.");
        document.getElementById("<%=SBU_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Department Name seems incorrect. Please try again.");
         document.getElementById("<%=SBU_NAME.ClientID %>").focus();
         return false;
    }
    if (document.getElementById("<%=SBU_CODE.ClientID%>").value=="" || document.getElementById("<%=SBU_NAME.ClientID%>").value=="" ){     
        if(document.getElementById("<%=SBU_CODE.ClientID%>").value==""){
            document.getElementById("<%=SBU_CODE.ClientID%>").focus();   
            alert("Department Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=SBU_NAME.ClientID%>").value==""){
            document.getElementById("<%=SBU_NAME.ClientID%>").focus();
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
    <asp:Label ID="Label1" runat="server" CssClass="head" Text="SBU Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <span style="text-transform: uppercase; text-decoration: underline"><strong></strong>
        </span>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td align="right" style="width: 150px">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="SBU Code :"></asp:Label></td>
        <td style="width: 250px" align="left">
            <asp:TextBox ID="SBU_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="SBU_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td align="right" style="width: 150px">
            <asp:Label ID="Label3" runat="server" CssClass="text" Text="SBU Name :"></asp:Label></td>
        <td style="width: 250px" align="left">
            <asp:TextBox ID="SBU_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="100" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="SBU_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
    <td style="height: 26px; width: 150px;" align="right"> 
        <asp:Label ID="Label4" runat="server" CssClass="text" Text="Description :"></asp:Label></td>
        <td align="left" style="width: 250px; height: 26px">
            <asp:TextBox ID="SBU_DESC" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="100" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
        </td>
        <td align="left" style="height: 26px; width: 150px;"></td>
        <td style="height: 26px; width: 250px;" align="left">
            &nbsp;</td>
    </tr>
</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>


</asp:Content>
