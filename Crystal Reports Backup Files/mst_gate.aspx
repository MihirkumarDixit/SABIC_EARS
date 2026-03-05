<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_gate" title="Untitled Page" Codebehind="mst_gate.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
function validate()
{
      var codepat = /^([A-Za-z0-9 ]*)$/;
      var namepat = /^([A-Za-z0-9 ]*)$/;
      var code=document.getElementById("<%=GATE_CODE.ClientID %>").value;
      var name=document.getElementById("<%=NAME.ClientID %>").value;
      var matchArray1 = code.match(codepat);
      var matchArray2 = name.match(namepat);
      if(matchArray1 == null)
      {
            alert("Your Grade Code seems incorrect. Please try again.");
            document.getElementById("<%=GATE_CODE.ClientID %>").focus();
            return false;
       }
       if(matchArray2 == null)
       {
             alert("Your Grade Name seems incorrect. Please try again.");
             document.getElementById("<%=NAME.ClientID %>").focus();
             return false;
       }
      if (document.getElementById("<%=GATE_CODE.ClientID%>").value=="" || document.getElementById("<%=NAME.ClientID%>").value=="")
      {     
              if(document.getElementById("<%=GATE_CODE.ClientID%>").value=="")
              {
                    document.getElementById("<%=GATE_CODE.ClientID%>").focus();   
                    alert("Grade Code Must Not Be Blank");
                    return false;
               }
               if(document.getElementById("<%=NAME.ClientID%>").value=="")
               {
                    document.getElementById("<%=NAME.ClientID%>").focus();
                    alert("Grade Name Must Not Be Blank");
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
<center><span style="text-decoration: underline; text-transform: uppercase;"><strong>Guard&nbsp;Gate&nbsp;Master&nbsp;</strong></span></center>
<center>&nbsp;</center>
<center>
    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td style="height: 24px; width: 113px;">Gate Code :</td>
            <td style="height: 24px" align="left">
                <asp:TextBox ID="GATE_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="15" Width="100px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="GATE_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
            <td style="height: 24px; width: 114px;">Description :</td>
            <td style="height: 24px" align="left">
                <asp:TextBox ID="NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="200" Width="250px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
    </table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>