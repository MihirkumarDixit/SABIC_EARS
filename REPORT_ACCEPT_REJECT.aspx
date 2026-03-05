<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="REPORT_ACCEPT_REJECT.aspx.vb" Inherits="VBDESK_WEB.REPORT_ACCEPT_REJECT" 
    title="Accept Reject List" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="text-align: center">
        <table style="width: 100%">
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" CssClass="head" Text="Accept / Reject List"></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btn_exit" runat="server" CssClass="button1" Text="Exit" /></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="GV" runat="server" CssClass="text"
                        DataKeyNames="EMP_CODE" PageSize="25" Style="border-left-color: darkgray;
                    border-bottom-color: darkgray; border-top-style: solid; border-top-color: darkgray;
                    border-right-style: solid; border-left-style: solid; border-right-color: darkgray;
                    border-bottom-style: solid"
                        Width="80%">
                        <EmptyDataTemplate>
                            &nbsp;
                        </EmptyDataTemplate>
                        <HeaderStyle Wrap="True" BackColor="Gray" ForeColor="White" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
