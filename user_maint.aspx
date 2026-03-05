<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.user_maint" title="Untitled Page" Codebehind="user_maint.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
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
        numcheck = /^([A-Za-z0-9]*)$/;
        return numcheck.test(keychar);
    }
</script>
<strong><span style="text-decoration: underline">User Maintanance</span></strong>
<br /><br />
<center>
    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge;">
        <tr>
            <td>User Name :-&nbsp;</td>
            <td>
                <asp:TextBox ID="USER_NAME" onkeypress="return onlyalphanumeric(event)" runat="server" BackColor="White" MaxLength="10" Width="120px"></asp:TextBox>
            </td>
            <td style="width:120px" align="right">
                <asp:Button ID="Find" runat="server" Text="Find" Width="100px" />
            </td>
            <td>
                <asp:Label ID="lbl_Msg" runat="server" Font-Bold="True" Width="100%" ForeColor="Red"></asp:Label>
            </td>                                  
        </tr>
    </table>
</center>
<center>
    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td align="right">
                <asp:Label ID="lbl_Superuser" runat="server" Text="SuperUser :- " ForeColor="#972296" BackColor="Snow" Font-Bold="true" Font-Names="Verdana" Font-Size="7.5pt"></asp:Label>
                <asp:CheckBox ID="SUPERUSER" runat="server"  ForeColor="black" BackColor="Snow" Font-Names="Verdana" Font-Size="7.5pt"/>&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="GV" runat="server" AutoGenerateColumns="False" DataKeyNames="SRNO" Width="800px" AllowPaging="false" PageSize="25" BackColor="White" Font-Names="Verdana" Font-Size="7.5pt">
                    <Columns>
                        <asp:BoundField DataField="SRNO" HeaderText="Sr No." ReadOnly="True" SortExpression="SRNO" >
                            <HeaderStyle ForeColor="#972296" BackColor="Snow" BorderColor="Black" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MENU_LABEL" HeaderText="Menu Form Name" SortExpression="MENU_LABEL" >
                            <HeaderStyle ForeColor="#972296" BackColor="Snow" BorderColor="Black" />
                        </asp:BoundField>
                        <asp:TemplateField>
                            <HeaderTemplate>Null&nbsp;&nbsp;&nbsp;&nbsp;Read&nbsp;&nbsp;&nbsp;Write&nbsp;&nbsp;&nbsp;&nbsp;Full</HeaderTemplate>                            
                            <ItemTemplate>
                                  <asp:RadioButton ID="R1" runat="server" Width="50px" GroupName="R1"></asp:RadioButton>
                                <asp:RadioButton ID="R2" runat="server" Width="50px" GroupName="R1"></asp:RadioButton>
                                <asp:RadioButton ID="R3" runat="server" Width="50px" GroupName="R1"></asp:RadioButton>
                                <asp:RadioButton ID="R4" runat="server" Width="50px" GroupName="R1"></asp:RadioButton>
                            </ItemTemplate>
                            <HeaderStyle ForeColor="#972296" BackColor="Snow" BorderColor="Black" />
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle Wrap="True" />
                </asp:GridView>            
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="btn_Save" runat="server" Text="Save" Width="100px"/>&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btn_Exit" runat="server" Text="Exit" Width="100px"/>
            </td>
        </tr>
    </table>
</center>
</asp:Content>