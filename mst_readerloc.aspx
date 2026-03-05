<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_readerloc" title="Untitled Page" Codebehind="mst_readerloc.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=RDRLOC_CODE.ClientID %>").value;
    var name=document.getElementById("<%=RDRLOC_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){
        alert("Your Reader location Code seems incorrect. Please try again.");
        document.getElementById("<%=RDRLOC_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Reader location Name seems incorrect. Please try again.");
         document.getElementById("<%=RDRLOC_NAME.ClientID %>").focus();
         return false;
    }
    if (document.getElementById("<%=RDRLOC_CODE.ClientID%>").value=="" || document.getElementById("<%=RDRLOC_NAME.ClientID%>").value=="" || document.getElementById("<%=LOC_CODE.ClientID%>").value==""){     
        if(document.getElementById("<%=RDRLOC_CODE.ClientID%>").value==""){
            document.getElementById("<%=RDRLOC_CODE.ClientID%>").focus();   
            alert("Reader location Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=RDRLOC_NAME.ClientID%>").value==""){
            document.getElementById("<%=RDRLOC_NAME.ClientID%>").focus();
            alert("Reader location Name Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=LOC_CODE.ClientID%>").value==""){
            document.getElementById("<%=LOC_CODE.ClientID%>").focus();
            alert("Location Code Must Not Be Blank");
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
    <asp:Label ID="Label4" runat="server" CssClass="head" Text="Reader  Location Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
    <center>
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" CssClass="text" Text="RLoc Code :"></asp:Label></td>
                <td>
                    <asp:TextBox ID="RDRLOC_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="RDRLOC_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" CssClass="text" Text="RLoc Name :"></asp:Label></td>
                <td>
                    <asp:TextBox ID="RDRLOC_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="RDRLOC_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" CssClass="text" Text="Location Code :"></asp:Label></td>
                <td>
                    <asp:DropDownList ID="LOC_CODE" runat="server"  Enabled="False" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                     <asp:ListItem> </asp:ListItem>
                    </asp:DropDownList>&nbsp;
                </td>
            </tr>
        </table>
        <center>&nbsp;</center>
        <center><uc1:btnctrl ID="btnctrl1" runat="server" /></center>
    </center>
</asp:Content>



