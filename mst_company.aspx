<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_company" title="Untitled Page" Codebehind="mst_company.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var code=document.getElementById("<%=COMP_CODE.ClientID %>").value;
    var name=document.getElementById("<%=COMP_NAME.ClientID %>").value;
    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    if(matchArray1 == null){
        alert("Your Company Code seems incorrect. Please try again.");
        document.getElementById("<%=COMP_CODE.ClientID %>").style.background = '#F7F6F3';
        document.getElementById("<%=COMP_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
        alert("Your Company Name seems incorrect. Please try again.");
        document.getElementById("<%=COMP_NAME.ClientID %>").focus();
        document.getElementById("<%=COMP_CODE.ClientID %>").style.background = '#F7F6F3';
        return false;
    }
    if (document.getElementById("<%=COMP_CODE.ClientID%>").value=="" || document.getElementById("<%=COMP_NAME.ClientID%>").value==""){     
        if(document.getElementById("<%=COMP_CODE.ClientID%>").value==""){
            document.getElementById("<%=COMP_CODE.ClientID%>").focus();   
            alert("Company Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=COMP_NAME.ClientID%>").value==""){
            document.getElementById("<%=COMP_NAME.ClientID%>").focus();
            alert("Company Name Must Not Be Blank");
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
    <span style="text-decoration: underline; text-transform: uppercase;"><strong> </strong></span><asp:Label CssClass="head" ID="Label1" runat="server" Text="Company Master "></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
<table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr >
    <td align="center">
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td align="left" ><asp:Label CssClass="text" ID="Label4" runat="server" Text="Company Code :"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="COMP_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="COMP_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
        <td align="left">
            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Company Name :"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="COMP_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" Width="200px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="COMP_NAME" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
       </td>
    </tr>
    
    <tr>
        <td style="height: 26px;" align="left">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Company Address :"></asp:Label></td>
        <td align="left" colspan="3" style="height: 26px">
            <asp:TextBox ID="ADDR1" runat="server" Enabled="False" Width="232px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>&nbsp;
	        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="ADDR1" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td style="height: 26px;"></td>
        <td align="left" colspan="3" style="height: 26px">
            <asp:TextBox ID="ADDR2" runat="server" Enabled="False" Width="232px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>&nbsp;
       </td>
    </tr>
    <tr>
        <td style="height: 26px"></td>
        <td colspan="3" align="left" style="height: 26px">
            <asp:TextBox ID="ADDR3" runat="server" Enabled="False" Width="232px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
        </td>
    </tr>
    </table>
    
    </td>
    </tr>
    
    <tr>
        <td colspan="4" align="center" style="height: 21px">
        <br />
            <span style="text-decoration: underline">
                <asp:Label ID="Label5" runat="server" CssClass="text" Text="Leave  With  Balance"></asp:Label><br />
            </span>
            <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">

                <tr>
                    <td style="width: 100px; height: 24px;">
                        <asp:DropDownList ID="LB1" runat="server" AutoPostBack="True" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                    <td style="width: 100px; height: 24px;">
                       <asp:DropDownList ID="LB2" runat="server" AutoPostBack="True" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                       <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                    <td style="width: 100px; height: 24px;">
                        <asp:DropDownList ID="LB3" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LB4" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LB5" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LB6" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                    </td>
                </tr>
            </table>
          
        </td>
        
    </tr>

    <tr>
        <td colspan="4" align="center" style="height: 21px">
        <br />
            <span style="text-decoration: underline">
                <asp:Label ID="Label6" runat="server" CssClass="text" Text="Leave  Without  Balance"></asp:Label></span><table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">

                <tr>
                    <td style="width: 100px; height: 24px;">
                        <asp:DropDownList ID="LWB1" runat="server" AutoPostBack="True" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LWB2" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LWB3" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr"
>
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LWB4" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LWB5" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 100px; height: 24px;">
                    <asp:DropDownList ID="LWB6" runat="server" AutoPostBack="True"  Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                        <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <br />    
        </td>
    </tr>

</table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server" /></center>
</center>
</asp:Content>
