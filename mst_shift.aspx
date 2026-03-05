<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_shift" title="Untitled Page" Codebehind="mst_shift.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
//      var codepat = /^([A-Za-z0-9 ]*)$/;
//      var namepat = /^([A-Za-z0-9 ]*)$/;
    var timepat = /^([ ]*|(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2}))$/;
    var minpat = /^([ ]*|[0][0][:][0-5][0-9])$/;     
//      var code=document.getElementById("<%=SHIFT_CODE.ClientID %>").value;
//      var name=document.getElementById("<%=SHIFT_NAME.ClientID %>").value;
    var ss=document.getElementById("<%=SHIFT_START.ClientID %>").value;
    var se=document.getElementById("<%=SHIFT_END.ClientID %>").value;
//    var lig=document.getElementById("<%=LATE_IN_GRACE.ClientID %>").value;
//    var eog=document.getElementById("<%=EARLY_OUT_GRACE.ClientID %>").value;
    var ls=document.getElementById("<%=LUNCH_IN.ClientID %>").value;
    var le=document.getElementById("<%=LUNCH_OUT.ClientID %>").value;  
//      var matchArray1 = code.match(codepat);
//      var matchArray2 = name.match(namepat);
    var matchArray3 = ss.match(timepat);
    var matchArray4 = se.match(timepat);
    //var matchArray5 = lig.match(minpat);
    //var matchArray6 = eog.match(minpat);
    var matchArray7 = ls.match(timepat);
    var matchArray8 = le.match(timepat);
//      
//      if(matchArray1 == null)
//      {
//            alert("Your Shift Code seems incorrect. Please try again.");
//            document.getElementById("<%=SHIFT_CODE.ClientID %>").focus();
//            return false;
//      }
//      if(matchArray2 == null)
//      {
//             alert("Your Shift Name seems incorrect. Please try again.");
//             document.getElementById("<%=SHIFT_NAME.ClientID %>").focus();
//             return false;
//      }
        if(matchArray3 == null){
            alert("Your Shift Start Time seems incorrect. Please try again.");
            document.getElementById("<%=SHIFT_START.ClientID %>").focus();
            return false;
        }
        if(matchArray4 == null){
            alert("Your Shift End Time seems incorrect. Please try again.");
            document.getElementById("<%=SHIFT_END.ClientID %>").focus();
            return false;
        }
//       if(matchArray5 == null)
//      {
//            alert("Your late in grace Time format is 00:mm . Please try again.");
//            document.getElementById("<%=LATE_IN_GRACE.ClientID %>").focus();
//            return false;
//      }
//       if(matchArray6 == null)
//      {
//            alert("Your early out grace Time format is hh:mm . Please try again..");
//            document.getElementById("<%=EARLY_OUT_GRACE.ClientID %>").focus();
//            return false;
//      }
        if(matchArray7 == null){
            alert("Your  Lunch Start Time seems incorrect. Please try again.");
            document.getElementById("<%=LUNCH_IN.ClientID %>").focus();
            return false;
        }
        if(matchArray8 == null){
            alert("Your Lunch End Time seems incorrect. Please try again.");
            document.getElementById("<%=LUNCH_OUT.ClientID %>").focus();
            return false;
        }
//      return true;
}
//     
//      if (document.getElementById("<%=SHIFT_CODE.ClientID%>").value=="" || document.getElementById("<%=SHIFT_NAME.ClientID%>").value==""||document.getElementById("<%=SHIFT_START.ClientID%>").value==""||document.getElementById("<%=SHIFT_END.ClientID%>").value=="" || document.getElementById("<%=LOC_CODE.ClientID%>").value=="")
//      {     
//              if(document.getElementById("<%=SHIFT_CODE.ClientID%>").value=="")
//              {
//                    document.getElementById("<%=SHIFT_CODE.ClientID%>").focus();   
//                    alert("Shift Code Must Not Be Blank");
//                    return false;
//               }
//               if(document.getElementById("<%=SHIFT_NAME.ClientID%>").value=="")
//               {
//                    document.getElementById("<%=SHIFT_NAME.ClientID%>").focus();
//                    alert("Shift Name Must Not Be Blank");
//                    return false;
//                }
//                if(document.getElementById("<%=SHIFT_START.ClientID%>").value=="")
//                {
//                    document.getElementById("<%=SHIFT_START.ClientID%>").focus();   
//                    alert("Shift Start Time Must Not Be Blank");
//                    return false;
//                }
//               if(document.getElementById("<%=SHIFT_END.ClientID%>").value=="")
//                {
//                    document.getElementById("<%=SHIFT_END.ClientID%>").focus();   
//                    alert("Shift End Time Must Not Be Blank");
//                    return false;
//                } 
//                if(document.getElementById("<%=LOC_CODE.ClientID%>").value=="")
//               {
//                    document.getElementById("<%=LOC_CODE.ClientID%>").focus();
//                    alert("Location Code Must Not Be Blank");
//                    return false;
//                }     
//                return false;
//       }   
//}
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
function onlynumeric(e){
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
    numcheck = /^([0-9:]*)$/;
    return numcheck.test(keychar);
}
</script>
<center><span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span>
    <asp:Label ID="Label5" runat="server" CssClass="head" Text="Shift Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td align="left">
                <asp:Label ID="Label2" runat="server" CssClass="text" Text="Shift Code :"></asp:Label></td>
            <td align="left">
                <asp:TextBox id="SHIFT_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" Width="155px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
            <td align="left">
                <asp:Label ID="Label6" runat="server" CssClass="text" Text="Shift Name :"></asp:Label></td>
            <td align="left">
                <asp:TextBox ID="SHIFT_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" Width="155px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="left">
                <asp:Label ID="Label1" runat="server" CssClass="text" Text="Shift Start :"></asp:Label></td>
            <td align="left">
                <asp:TextBox ID="SHIFT_START" onkeypress="return onlynumeric(event)" runat="server" Enabled="False"  Width="100px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                [hh:mm] <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_START" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
            <td align="left">
                <asp:Label ID="Label7" runat="server" CssClass="text" Text="Shift End :"></asp:Label></td>
            <td align="left">
                <asp:TextBox ID="SHIFT_END" onkeypress="return onlynumeric(event)"  runat="server" Enabled="False" Width="100px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                [hh:mm] <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_END" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="left" >
                <asp:Label ID="Label3" runat="server" CssClass="text" Text="Late In Grace :"></asp:Label></td>
            <td align="left" >
                <asp:TextBox ID="LATE_IN_GRACE" onkeypress="return onlynumeric(event)"  runat="server" Enabled="False"  Width="60px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>&nbsp;[mm]</td>
            <td align="left" >
                <asp:Label ID="Label8" runat="server" CssClass="text" Text="Early Out Grace :"></asp:Label></td>
            <td align="left" >
                <asp:TextBox ID="EARLY_OUT_GRACE" onkeypress="return onlynumeric(event)"  runat="server" Enabled="False" Width="60px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                    onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>&nbsp;[mm]
            </td>
        </tr>
        <tr>
            <td align="left" >
                <asp:Label ID="Label4" runat="server" CssClass="text" Text="Lunch In :"></asp:Label></td>
            <td align="left" >
                <asp:TextBox ID="LUNCH_IN" onkeypress="return onlynumeric(event)" runat="server" Enabled="False" Width="100px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                [hh:mm]</td>
            <td align="left" >
                <asp:Label ID="Label9" runat="server" CssClass="text" Text="Lunch Out:"></asp:Label></td>
            <td align="left" >
                <asp:TextBox ID="LUNCH_OUT" onkeypress="return onlynumeric(event)"  runat="server" Enabled="False" Width="100px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="text"></asp:TextBox>
                &nbsp;[hh:mm]</td>
        </tr>
        <tr>
            <td align="left"></td>
            <td align="left">
                <asp:DropDownList ID="LOC_CODE" runat="server" Enabled="False" Width="80px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Visible="False">
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*" ControlToValidate="LOC_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True" Enabled="False"></asp:RequiredFieldValidator>
            </td>
            <td colspan="2" align="left">&nbsp;</td>
        </tr>
    </table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>
