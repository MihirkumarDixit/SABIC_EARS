<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_leave_delete" title="Untitled Page" Codebehind="tran_leave_delete.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
    function onlynumeric(e){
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
        numcheck = /^([0-9]*)$/;
        return numcheck.test(keychar);
    }
    function CheckAll(obj,itemChkID){       
        for (var i = 0; i < obj.form.elements.length; i++){
            if(obj.form.elements[i].name.indexOf(itemChkID)!=-1 && obj.form.elements[i].type=='checkbox' && obj.form.elements[i].name!=obj.name){ 
                if(obj.checked){
                    obj.form.elements[i].checked=true;
                }
                else{
                    obj.form.elements[i].checked=false;
                }
            }
        }
    }
</script>
<center><strong><span style="text-decoration: underline; text-transform: uppercase;">Delete Sanctioned Leave</span></strong></center>
<center>&nbsp;</center>
<center>
    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td>
                <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td align="center">Employee Code :-
                            <asp:TextBox ID="EmployeeCode" runat="server" onkeypress="return onlynumeric(event)" Width="100px"></asp:TextBox>
                            <asp:Button ID="Find" runat="server" Text="Find" Width="50px" />
                        </td>                        
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td>
                            <asp:Button id="Delete" runat="server" Text="Delete" Width="80px"></asp:Button>&nbsp;&nbsp;&nbsp;
                            <asp:Button id="exit1" runat="server" Text="Exit" Width="80px"></asp:Button>
                        </td>
                    </tr>
                </table>            
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
            </td>
        </tr>        
        <tr>
            <td>
                <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td>
                            <asp:GridView ID="GV" runat="server" >
                                <HeaderStyle ForeColor="#972296" Font-Bold="False"/>
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="cbSelectAll" runat="server" onclick="CheckAll(this,'CheckBox1');" Width="50px"></asp:CheckBox>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                           <asp:CheckBox ID="CheckBox1" runat="server" Width="50px"></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</center>
</asp:Content>

