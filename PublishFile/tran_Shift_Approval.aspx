<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="tran_Shift_Approval.aspx.vb" Inherits="VBDESK_WEB.tran_Shift_Approval" 
    title="Shift Request Approval Form" %>
    
    <%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table style="width: 80%; border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
        <tr>
            <td colspan="4" style="height: 40px">
                <asp:Label ID="Label2" runat="server" CssClass="head" Text="Shift Approval Form"></asp:Label></td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
            </td>
            <td>
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <asp:GridView ID="GV" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="text" DataKeyNames="EMP_CODE" PageSize="25" Style="border-left-color: darkgray;
                    border-bottom-color: darkgray; border-top-style: solid; border-top-color: darkgray;
                    border-right-style: solid; border-left-style: solid; border-right-color: darkgray;
                    border-bottom-style: solid" Width="100%">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle BackColor="Gray" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="EMP_CODE" HeaderText="Employee Code" ReadOnly="True" SortExpression="EMP_CODE">
                            <HeaderStyle BackColor="Gray" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PUNCHDATE" HeaderText="PunchDate" SortExpression="PUNCHDATE">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="CURRENT_SHIFT" HeaderText="Current Shift" SortExpression="CURRENT_SHIFT">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NEW_SHIFT" HeaderText="New Shift" SortExpression="NEW_SHIFT">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                         <asp:BoundField DataField="REMARK_EMP" HeaderText="Employee's Remark" SortExpression="REMARK_EMP">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:TemplateField>
                            <HeaderTemplate>Remark</HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="REMARK" runat="server" Width ="200px" MaxLength="40"></asp:TextBox>
                            </ItemTemplate>
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" BorderStyle="Solid" Width="200px" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        &nbsp;
                    </EmptyDataTemplate>
                    <HeaderStyle Wrap="True" />
                </asp:GridView>
                
                <br />
                <asp:Label ID="lbl_mail" runat="server" ForeColor="Red" Text="Label" Visible="False"></asp:Label>
                
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Button ID="btn_find" runat="server" CssClass="button1" Text="Find" Visible="False" />
                <asp:Button ID="btn_accept" runat="server" CssClass="button1" Text="Accept" />
                <asp:Button ID="btn_reject" runat="server" CssClass="button1" Text="Reject" />
                <asp:Button
                    ID="btn_exit" runat="server" CssClass="button1" Text="Exit" /></td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Label ID="Label11" runat="server" 
                    Text="Note  : 'Remark' field is mandatory"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
