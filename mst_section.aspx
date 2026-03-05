<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" Inherits="VBDESK_WEB.login_final" Codebehind="mst_section.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=SECT_CODE.ClientID %>").value;
    var name=document.getElementById("<%=SECT_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){            
        alert("Your Section Code seems incorrect. Please try again.");
        document.getElementById("<%=SECT_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Section Name seems incorrect. Please try again.");
         document.getElementById("<%=SECT_NAME.ClientID %>").focus();
         return false;
    }                
    if (document.getElementById("<%=SECT_CODE.ClientID%>").value=="" || document.getElementById("<%=SECT_NAME.ClientID%>").value==""){     
        if(document.getElementById("<%=SECT_CODE.ClientID%>").value==""){
            document.getElementById("<%=SECT_CODE.ClientID%>").focus();   
            alert("Section Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=SECT_NAME.ClientID%>").value==""){
            document.getElementById("<%=SECT_NAME.ClientID%>").focus();
            alert("Section Name Must Not Be Blank");
            return false;
        }
        return false;
    }  
}

function noNumbers(e){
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
<center><span style="text-decoration: underline; text-transform: uppercase;"><strong></strong></span>
    <asp:Label ID="Label1" runat="server" CssClass="head" Text="Section Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td align="left">
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="Section Code :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="SECT_CODE"  onkeypress="return noNumbers(event)" runat="server" MaxLength="5" Height="16px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="SECT_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Section Name :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="SECT_NAME" onkeypress="return noNumbers(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="30"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="SECT_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <center>&nbsp;</center>
        <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
    </center>
</asp:Content>
