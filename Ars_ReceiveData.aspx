<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.Ars_ReceiveData" title="Untitled Page" Codebehind="Ars_ReceiveData.aspx.vb" %>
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
<center>
    <strong><span style="text-decoration: underline; text-transform: uppercase;">Reader Upload Data on Server</span></strong>
</center>
<center>&nbsp;</center>
<center>
    <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td>
                <table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
                    <tr>
                        <td>
                            <asp:GridView ID="GV" runat="server" CellPadding="14" ForeColor="#333333" Width="100%" style="text-align:center" DataMember="DefaultView" GridLines="Both" AutoGenerateColumns="False">
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" Wrap="False" BorderStyle="Dashed" BorderWidth="15px"/>
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <HeaderStyle Font-Bold="False" HorizontalAlign="Center" Wrap="false" BackColor="#507CD1"/>
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="cbSelectAll" runat="server" onclick="CheckAll(this,'CheckBox1');" Width="50px"></asp:CheckBox>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                           <asp:CheckBox ID="CheckBox1" runat="server" Width="50px"></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SRNO" HeaderText="Sr No." SortExpression="SRNO" />
                                    <asp:BoundField DataField="IPADDRESS" HeaderText="IP Address" SortExpression="IPADDRESS" />
                                    <asp:BoundField DataField="C_STATUS" HeaderText="Connection Status" SortExpression="C_STATUS">
                                        <ItemStyle ForeColor="Maroon" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="R_STATUS" HeaderText="Data Status" SortExpression="R_STATUS">
                                        <ItemStyle Font-Bold="True" ForeColor="Green" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="f_upload" HeaderText="Offline Update" SortExpression="f_upload" />
                                </Columns>
                            </asp:GridView>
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
                            <asp:Button id="Save" runat="server" Text="Save" Width="100px"></asp:Button>&nbsp;&nbsp;&nbsp;
                            <asp:Button id="Refresh" runat="server" Text="Refresh" Width="100px"></asp:Button>&nbsp;&nbsp;&nbsp;
                            <asp:Button id="exit1" runat="server" Text="Exit" Width="100px"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</center>
</asp:Content>

