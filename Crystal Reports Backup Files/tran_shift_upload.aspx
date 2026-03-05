<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeBehind="tran_shift_upload.aspx.vb" Inherits="VBDESK_WEB.tran_shift_upload" %>

<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
        <table style="width: 100%; vertical-align: middle; text-transform: capitalize; text-align: center;"
            class="text">
            <tr>
                <td align="center">
                    <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Font-Underline="True"
                        CssClass="head">Shift Upload</asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                        border-bottom: black 1px solid;">
                        <tr>
                            <td align="center" colspan="3" style="height: 52px">
                                <table style="width: 100%; border-right: black 1px solid; border-top: black 1px solid;
                                    border-left: black 1px solid; border-bottom: black 1px solid;">
                                    <tr>
                                        <td colspan="6" align="center" style="height: 32px">
                                            <asp:FileUpload ID="FileUpload1" runat="server" />
                                            <asp:RegularExpressionValidator ID="regexValidator_CSV" runat="server" ControlToValidate="FileUpload1"
                                                ErrorMessage="Only .csv is allowed" ValidationExpression="(.*\.(([Cc][Ss][Vv])))$"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Button ID="btnDownloadEmpty" runat="server" Text="Download Empty" />
                            </td>
                            <td align="center">
                                <asp:Button ID="btnUpload" runat="server" Text="Upload File" />
                            </td>
                            <td align="center">
                                <asp:Button ID="btnDownloadStatus" runat="server" Text="Download Status File" />
                            </td>
                            <td>
                                <asp:Button ID="btnExit" runat="server" Text="Exit" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </center>
    <center>
        &nbsp;</center>
    <center>
        <asp:GridView ID="GridView1" runat="server">
        </asp:GridView>
    </center>
</asp:Content>
