<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.Ars_Process" title="Untitled Page" Codebehind="Ars_Process.aspx.vb" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
        <table style="width: 100%">
            <tr>
                <td align="center">
                    <asp:Label ID="Label1" runat="server" Font-Bold="False" Font-Underline="False" CssClass="head">ARS  Process</asp:Label><br />
                </td>
            </tr>
            <tr>
                <td align="center">
        <table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" class="text">
            <tr>
                <td align="left" style="height: 24px">Company</td>
                <td align="left" colspan="2">
                    <asp:DropDownList ID="CMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" DataTextField="COMP_NAME" DataValueField="COMP_NAME" Width="100%">
                    </asp:DropDownList>
                </td>
                <td colspan="4" align="right">
                    <asp:Button ID="btn_SelectAll" runat="server" Text="Select All" CssClass="button1"/>&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
             </tr>
            <tr>
                <td align="left" style="height: 23px">Department&nbsp;</td>
                <td style="height: 23px">From</td>
                <td style="width: 255px; height: 23px;">
                    <asp:DropDownList ID="DEPT_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="DEPT_NAME" DataValueField="DEPT_NAME" Width="250px" AutoPostBack="True">
                    </asp:DropDownList>
                </td>
                <td colspan="2" style="height: 23px">To</td>
                <td style="height: 23px">
                    <asp:DropDownList ID="DEPT_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"   DataTextField="DEPT_NAME" DataValueField="DEPT_NAME" Width="250px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left" style="height: 24px">Category</td>
                <td style="height: 24px">From</td>
                <td style="height: 24px; width: 255px;">
                    <asp:DropDownList ID="CTG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px" AutoPostBack="True">
                    </asp:DropDownList>
                </td>
                <td colspan="2" style="height: 24px">To</td>
                <td style="height: 24px">
                    <asp:DropDownList ID="CTG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"  DataTextField="CTG_NAME" DataValueField="CTG_NAME" Width="250px">
                    </asp:DropDownList>    
                </td>
            </tr>
            <tr>
                <td align="left" style="height: 26px" >Employee</td>
                <td style="height: 26px">From</td>
                <td style="height: 26px; width: 255px;">
                    <asp:TextBox ID="txtDisplay" runat="server" Width="110px"></asp:TextBox>
                    <asp:DropDownList ID="EMP_FRM" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="130px" >
                    </asp:DropDownList>
                </td>
                <td colspan="2" style="height: 26px">To</td>
                <td style="height: 26px; width: 255px;">
                    <asp:TextBox ID="txtDisplay1" runat="server" Width="110px"></asp:TextBox>
                    <asp:DropDownList ID="EMP_TO" runat="server" onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                        onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="130px">
                    </asp:DropDownList>    
                </td>
            </tr>
            <tr>
                <td align="left" style="height: 45px">
                    <asp:Label ID="Label4" runat="server" Text="Date"></asp:Label>
                </td>
                <td style="height: 45px">
                    <asp:Label id="Label5" runat="server" Text="MONTH " ></asp:Label>
                </td>
                <td align="left" style="height: 45px; width: 255px;">
                    <asp:DropDownList ID="cmb_month" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';">
                        <asp:ListItem>January</asp:ListItem>
                        <asp:ListItem>February</asp:ListItem>
                        <asp:ListItem>March</asp:ListItem>
                        <asp:ListItem>April</asp:ListItem>
                        <asp:ListItem>May</asp:ListItem>
                        <asp:ListItem>June</asp:ListItem>
                        <asp:ListItem>July</asp:ListItem>
                        <asp:ListItem>August</asp:ListItem>
                        <asp:ListItem>September</asp:ListItem>
                        <asp:ListItem>October</asp:ListItem>
                        <asp:ListItem>November</asp:ListItem>
                        <asp:ListItem>December</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td colspan="2" style="height: 45px">
                    <asp:Label id="Label6" runat="server" Text="YEAR "></asp:Label>
                </td>
                <td align="left" style="height: 45px">
                    <asp:DropDownList ID="cmb_year" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"></asp:DropDownList>
	            </td>
            </tr>
            <tr>
                <td colspan="10" align="center" >
                    <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Maroon" Font-Bold="False" CssClass="text" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="10" align="center" >
                    <asp:Label ID="Label7" runat="server" Width="100%" ForeColor="Green" Font-Bold="False" Text="Please do not close window until Process Muster End.[Catagory wise Selection]" CssClass="text"></asp:Label>
                </td>
            </tr>        
            <tr>
                <td colspan="10" align="center" >
                    <asp:Label ID="Label3" runat="server" Width="100%" ForeColor="Green" Font-Bold="False" Text="Log can be create on selected MONTH and YEAR [C:\Log_Web]. (All Log will be available on Database)" CssClass="text"></asp:Label>
                </td>
            </tr>         
            <tr>
                <td colspan="10" align="center" >
                    <asp:Label ID="Label2" runat="server" Width="100%" ForeColor="Green" Font-Bold="False" Text="Please do not close any window while taking BACKUP [C:\TimeOfficeBkp]" CssClass="text"></asp:Label>
                </td>
            </tr>  
        </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="gen" runat="server" Text="Process Muster" Width="120px" CssClass="button1" />
                    <asp:Button ID="Btn_Log" runat="server" Text="Create Log File" Width="120px" CssClass="button1"/>
                    <asp:Button ID="Btn_Bkp" runat="server" Text="Create Backup" Width="120px" CssClass="button1"/>
                    <asp:Button ID="exit1" runat="server" Text="Exit" Width="120px" CssClass="button1"/></td>
            </tr>
        </table>
    </center>
    <center>
        &nbsp;</center>
    <center>&nbsp;</center>
    <center>
        &nbsp;</center>
    
</asp:Content>