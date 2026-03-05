<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="tran_miss_punch_approval.aspx.vb" Inherits="VBDESK_WEB.tran_miss_punch_approval" 
    title="Untitled Page" %>
    
    <%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="text" style="border-right: black 1px solid; border-top: black 1px solid;
        border-left: black 1px solid; width: 80%; border-bottom: black 1px solid">
        <tr>
            <td colspan="4" style="height: 40px">
                <asp:Label ID="Label1" runat="server" CssClass="head" Text="Punch Regularization"></asp:Label></td>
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
            <td align="center" colspan="4">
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
                        <asp:BoundField DataField="PUNCH1" HeaderText="PUNCH1" SortExpression="PUNCH1">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PUNCH2" HeaderText="PUNCH2" SortExpression="PUNCH2">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <asp:BoundField DataField="REMARK" HeaderText="Employee's Remark" SortExpression="REMARK">
                            <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                        </asp:BoundField>
                        <%--<asp:TemplateField>
                            <HeaderTemplate>
                                Remark</HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="REMARK" runat="server" MaxLength="40" Width="200px"></asp:TextBox>
                            </ItemTemplate>
                            <HeaderStyle BackColor="Gray" BorderColor="White" BorderStyle="Solid" ForeColor="White"
                                Width="200px" />
                        </asp:TemplateField>--%>
                    </Columns>
                    <EmptyDataTemplate>
                        &nbsp;
                    </EmptyDataTemplate>
                    <HeaderStyle Wrap="True" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4" style="height: 18px">
                <asp:Label ID="lbl_mail" runat="server" ForeColor="Red" Text="Label" Visible="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Button ID="btn_find" runat="server" CssClass="button1" Text="Find" Visible="False" />
                <asp:Button ID="btn_accept" runat="server" CssClass="button1" Text="Accept" />
                <asp:Button ID="btn_reject" runat="server" CssClass="button1" Text="Reject" />
                <asp:Button ID="btn_exit" runat="server" CssClass="button1" Text="Exit" /></td>
        </tr>
    </table>
</asp:Content>
