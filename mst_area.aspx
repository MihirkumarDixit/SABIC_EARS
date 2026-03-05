<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="mst_area.aspx.vb" Inherits="VBDESK_WEB.mst_area" 
    title="Untitled Page" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=AREA_CODE.ClientID %>").value;
    var name=document.getElementById("<%=AREA_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){            
        alert("Your Area Code seems incorrect. Please try again.");
        document.getElementById("<%=AREA_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Area Name seems incorrect. Please try again.");
         document.getElementById("<%=AREA_NAME.ClientID %>").focus();
         return false;
    }                
    if (document.getElementById("<%=AREA_CODE.ClientID%>").value=="" || document.getElementById("<%=AREA_NAME.ClientID%>").value==""){     
        if(document.getElementById("<%=AREA_CODE.ClientID%>").value==""){
            document.getElementById("<%=AREA_CODE.ClientID%>").focus();   
            alert("Area Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=AREA_NAME.ClientID%>").value==""){
            document.getElementById("<%=AREA_NAME.ClientID%>").focus();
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
    <asp:Label ID="Label4" runat="server" CssClass="head" Text="Area Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td align="left">
                    <asp:Label ID="Label1" runat="server" CssClass="text" Text="Area Code :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="AREA_CODE"  onkeypress="return noNumbers(event)" runat="server" MaxLength="5" Height="16px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="AREA_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="Area Name :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="AREA_NAME" onkeypress="return noNumbers(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="30" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="AREA_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Description :"></asp:Label></td>
                <td align="left">
                    <asp:TextBox ID="AREA_DESC" runat="server" AutoCompleteType="Disabled" Enabled="False" CssClass="text"></asp:TextBox></td>
                <td>
                </td>
                <td align="left">
                </td>
            </tr>
        </table>
        <center>&nbsp;</center>
        <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
    </center>

</asp:Content>
