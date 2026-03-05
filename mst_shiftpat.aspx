<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.mst_shiftpat" title="Untitled Page" Codebehind="mst_shiftpat.aspx.vb" %>
<%@ Register Src="btnctrl.ascx" TagName="btnctrl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
function validate(){
    var codepat = /^([A-Za-z0-9 ]*)$/;
    var namepat = /^([A-Za-z0-9 ]*)$/;
    var durpat= /^([0-9]*)$/;
    var code=document.getElementById("<%=SHIFT_PAT_CODE.ClientID %>").value;
    var name=document.getElementById("<%=SHIFT_PAT_NAME.ClientID %>").value;
    var dur1=document.getElementById("<%=DUR1.ClientID %>").value;
    var dur2=document.getElementById("<%=DUR2.ClientID %>").value;
    var dur3=document.getElementById("<%=DUR3.ClientID %>").value;
    var dur4=document.getElementById("<%=DUR4.ClientID %>").value;
    var dur5=document.getElementById("<%=DUR5.ClientID %>").value;
    var dur6=document.getElementById("<%=DUR6.ClientID %>").value;
    var dur7=document.getElementById("<%=DUR7.ClientID %>").value;
    var dur8=document.getElementById("<%=DUR8.ClientID %>").value;
    var dur9=document.getElementById("<%=DUR9.ClientID %>").value;
    var dur10=document.getElementById("<%=DUR10.ClientID %>").value;

    var matchArray1 = code.match(codepat);
    var matchArray2 = name.match(namepat);
    var matchArray3 = dur1.match(durpat);
    var matchArray4 = dur2.match(durpat);
    var matchArray5 = dur3.match(durpat);
    var matchArray6 = dur4.match(durpat);
    var matchArray7 = dur5.match(durpat);
    var matchArray8 = dur6.match(durpat);
    var matchArray9 = dur7.match(durpat);
    var matchArray10 = dur8.match(durpat);
    var matchArray11 = dur9.match(durpat);
    var matchArray12 = dur10.match(durpat);
      
    if(matchArray1 == null){
        alert("Your Shift Pattern Code seems incorrect. Please try again.");
        document.getElementById("<%=SHIFT_PAT_CODE.ClientID %>").focus();
        return false;
    }
    if(matchArray2 == null){
         alert("Your Shift Pattern Name seems incorrect. Please try again.");
         document.getElementById("<%=SHIFT_PAT_NAME.ClientID %>").focus();
         return false;
    }
    if(matchArray3 == null){
        alert("Your Duration 1 seems incorrect. Please try again.");
        document.getElementById("<%=DUR1.ClientID %>").focus();
        return false;
    }
    if(matchArray4 == null){
        alert("Your Duration 2  seems incorrect. Please try again.");
        document.getElementById("<%=DUR2.ClientID %>").focus();
        return false;
    }
    if(matchArray5 == null){
        alert("Your Duration 3 seems incorrect. Please try again.");
        document.getElementById("<%=DUR3.ClientID %>").focus();
        return false;
    }
    if(matchArray6 == null){
        alert("Your Duration 4 seems incorrect. Please try again.");
        document.getElementById("<%=DUR4.ClientID %>").focus();
        return false;
    }
    if(matchArray7 == null){
        alert("Your Duration 5 seems incorrect. Please try again.");
        document.getElementById("<%=DUR5.ClientID %>").focus();
        return false;
    }
    if(matchArray8 == null){
        alert("Your Duration 6  seems incorrect. Please try again.");
        document.getElementById("<%=DUR6.ClientID %>").focus();
        return false;
    }
    if(matchArray9 == null){
        alert("Your Duration 7  seems incorrect. Please try again.");
        document.getElementById("<%=DUR7.ClientID %>").focus();
        return false;
    }
    if(matchArray10 == null){
        alert("Your Duration 8 seems incorrect. Please try again.");
        document.getElementById("<%=DUR8.ClientID %>").focus();
        return false;
    }
    if(matchArray11 == null){
        alert("Your Duration 9 seems incorrect. Please try again.");
        document.getElementById("<%=DUR9.ClientID %>").focus();
        return false;
    }
    if(matchArray12 == null){
        alert("Your Duration 10 seems incorrect. Please try again.");
        document.getElementById("<%=DUR10.ClientID %>").focus();
        return false;
    }
    if(document.getElementById("<%=DUR1.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_1.ClientID%>").value != ""){
            alert("Shift Pattern Code 1 & Duration 1 Must Not Be Blank");
            return false;
        }
    }
    if(document.getElementById("<%=DUR2.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_2.ClientID%>").value != ""){
            alert("Shift Pattern Code 2 & Duration 2 Must Not Be Blank");
            return false;
        }
    }
    if(document.getElementById("<%=DUR3.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_3.ClientID%>").value != ""){
            alert("Shift Pattern Code 3 & Duration 3 Must Not Be Blank");
            return false;
        }
    }    
    if(document.getElementById("<%=DUR4.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_4.ClientID%>").value != ""){
            alert("Shift Pattern Code 4 & Duration 4 Must Not Be Blank");
            return false;
        }
    }
    if(document.getElementById("<%=DUR5.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_5.ClientID%>").value != ""){
            alert("Shift Pattern Code 5 & Duration 5 Must Not Be Blank");
            return false;
        }
    }
    if(document.getElementById("<%=DUR6.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_6.ClientID%>").value != ""){
            alert("Shift Pattern Code 6 & Duration 6 Must Not Be Blank");
            return false;
        }
    }         
    if(document.getElementById("<%=DUR7.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_7.ClientID%>").value != ""){
            alert("Shift Pattern Code 7 & Duration 7 Must Not Be Blank");
            return false;
        }
    }   
    if(document.getElementById("<%=DUR8.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_8.ClientID%>").value != ""){
            alert("Shift Pattern Code 8 & Duration 8 Must Not Be Blank");
            return false;
        }
    }   
    if(document.getElementById("<%=DUR9.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_9.ClientID%>").value != ""){
            alert("Shift Pattern Code 9 & Duration 9 Must Not Be Blank");
            return false;
        }
    }
    if(document.getElementById("<%=DUR10.ClientID%>").value==""){
        if(document.getElementById("<%=SHIFT_CODE_10.ClientID%>").value != ""){
            alert("Shift Pattern Code 10 & Duration 10 Must Not Be Blank");
            return false;
        }
    }                  
    if (document.getElementById("<%=SHIFT_PAT_CODE.ClientID%>").value=="" || document.getElementById("<%=SHIFT_PAT_NAME.ClientID%>").value=="" || document.getElementById("<%=LOC_CODE.ClientID%>").value==""){     
        if(document.getElementById("<%=SHIFT_PAT_CODE.ClientID%>").value==""){
            document.getElementById("<%=SHIFT_PAT_CODE.ClientID%>").focus();   
            alert("Shift Pattern Code Must Not Be Blank");
            return false;
        }
        if(document.getElementById("<%=SHIFT_PAT_NAME.ClientID%>").value==""){
            document.getElementById("<%=SHIFT_PAT_NAME.ClientID%>").focus();
            alert("Shift Pattern Name Must Not Be Blank");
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
    if(event){
      keynum = e.keyCode;
      }
    else if(e.which){
      keynum = e.which;
      }
    keychar = String.fromCharCode(keynum);
    numcheck = /^([A-Za-z0-9 ]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>    
    <asp:Label ID="Label4" runat="server" CssClass="head" Text="Shift Pattern Master"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
    <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr >
            <td style="width: 702px; height: 27px;" align="left">
                <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                    <tr >
                        <td align="left" style="width: 500px; height: 26px;">
                            <asp:Label ID="Label1" runat="server" CssClass="text" Text="Shift Pattern Code:"></asp:Label></td>
                        <td style="width: 350px; height: 26px;" align="left">
                            <asp:TextBox ID="SHIFT_PAT_CODE" onkeypress="return onlyalphanumeric(event)" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="5" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_PAT_CODE" Font-Size="X-Large" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            &nbsp;
                        </td>
                        <td align="left" style="width: 577px; height: 26px;">
                            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Shift Pattern Name:"></asp:Label></td>
                        <td style="width: 300px; height: 26px;" align="left">
                            <asp:TextBox ID="SHIFT_PAT_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" Enabled="False" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="50" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="SHIFT_PAT_NAME" Font-Size="X-Large" SetFocusOnError="True"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 24px; width: 487px;">
                            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Location Code:"></asp:Label></td>
                        <td style="width: 300px; height: 24px">
                            <asp:DropDownList ID="LOC_CODE" runat="server" Enabled="False" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="120px" CssClass="ctr">
                             <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td colspan="2" style="height: 24px">
                            <asp:CheckBox ID="WEEKLY_SHIFT" runat="server"  Text="Weekly Shift" Enabled="False" AutoPostBack="True" CssClass="text"/>&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 702px" align="center">
                <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                    <tr style="height: 13px">
                        <td align="left" style="width: 95px; height: 13px;">
                            <asp:Label ID="Label7" runat="server" CssClass="text" Text="Shift Code"></asp:Label></td>
                        <td style="height: 13px; width: 158px;" align="center">
                            <asp:Label ID="Label6" runat="server" CssClass="text" Text="Duration (in Days)"></asp:Label></td>
                        <td style="width: 76px">
                            <asp:Label ID="Label5" runat="server" CssClass="text" Text="Week Off"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px; ">
                            <asp:DropDownList ID="SHIFT_CODE_1" runat="server" onkeypress="validateDays" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                             <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td align="center" style="width: 158px;">
                            <asp:TextBox ID="DUR1" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px;">
                            <asp:CheckBox ID="WO1" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_2" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px;" align="center">
                            <asp:TextBox ID="DUR2" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO2" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_3" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td align="center" style="width: 158px">
                            <asp:TextBox ID="DUR3" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO3" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_4" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td align="center" style="width: 158px">
                            <asp:TextBox ID="DUR4" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO4" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_5" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td align="center" style="width: 158px">
                            <asp:TextBox ID="DUR5" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO5" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                         <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_6" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px" align="center">
                            <asp:TextBox ID="DUR6" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO6" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px; ">
                            <asp:DropDownList ID="SHIFT_CODE_7" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px; " align="center">
                            <asp:TextBox ID="DUR7" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>        
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO7" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>    
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_8" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px" align="center">
                            <asp:TextBox ID="DUR8" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                        <asp:CheckBox ID="WO8" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_9" runat="server" Enabled="False" Width="70px" AppendDataBoundItems="True" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                                <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px" align="center">
                            <asp:TextBox ID="DUR9" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO9" runat="server" Enabled="False" CssClass="text" />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 95px">
                            <asp:DropDownList ID="SHIFT_CODE_10" runat="server"  Enabled="False" Width="70px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" CssClass="ctr">
                            <asp:ListItem></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td style="width: 158px" align="center">
                            <asp:TextBox ID="DUR10" runat="server" Enabled="False" Width="32px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" MaxLength="2" AutoCompleteType="Disabled" CssClass="ctr"></asp:TextBox>
                        </td>
                        <td style="width: 76px">
                            <asp:CheckBox ID="WO10" runat="server" Enabled="False" Width="80px" CssClass="text" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <center>&nbsp;</center>
    <center><uc1:btnctrl ID="btnctrl" runat="server"/></center>
</center>
</asp:Content>