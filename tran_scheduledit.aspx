<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_scheduledit" title="Untitled Page" Codebehind="tran_scheduledit.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<center><strong><span style="text-decoration: underline; text-transform: uppercase;"></span></strong></center>
<center>
    <asp:Label ID="Label37" runat="server" CssClass="head" Text="Schedule Edit"></asp:Label>&nbsp;</center>
    <center>
        &nbsp;</center>
<center>
    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td style="width: 899px; height: 20px;" align="center">
            <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                <tr>
                    <td align="left">
                        <asp:Label ID="Label33" runat="server" CssClass="text" Text="Employee Code :"></asp:Label></td>
                    <td style="width: 198px; height: 32px" align="left">
                        <asp:TextBox ID="EMP_CODE" runat="server" 
                            onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" 
                            AutoPostBack="True" AutoCompleteType="Disabled"></asp:TextBox>
	                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Size="X-Large" ForeColor="Firebrick" SetFocusOnError="True"></asp:RequiredFieldValidator>
	                </td>
                    <td align="right" >
                        <asp:Label ID="Label34" runat="server" CssClass="text" Text="Employee Name :"></asp:Label></td>
                    <td align="left">
                    <asp:TextBox ID="EMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" Width="200px"></asp:TextBox></td>
                </tr>
            </table>     
        </td>
    </tr>
    <tr>
        <td style="width: 899px; height: 20px;" align="center">
         <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                <tr>
                    <td align="left">&nbsp;<asp:Label ID="Label35" runat="server" CssClass="text" Text="Month :"></asp:Label>&nbsp;</td>
                    <td align="left">
                        <asp:DropDownList ID="MONTH" runat="server" Width="80px" 
                            onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" 
                            AutoPostBack="True">
                            <asp:ListItem>01</asp:ListItem>
                            <asp:ListItem>02</asp:ListItem>
                            <asp:ListItem>03</asp:ListItem>
                            <asp:ListItem>04</asp:ListItem>
                            <asp:ListItem>05</asp:ListItem>
                            <asp:ListItem>06</asp:ListItem>
                            <asp:ListItem>07</asp:ListItem>
                            <asp:ListItem>08</asp:ListItem>
                            <asp:ListItem>09</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                        </asp:DropDownList>&nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="MONTH" Font-Bold="True"></asp:RequiredFieldValidator>
                        </td>
                    <td align="center">&nbsp;<asp:Label ID="Label36" runat="server" CssClass="text" Text="Year :"></asp:Label>&nbsp;</td>
                    <td style=" height: 32px;" align="left">
                        <asp:DropDownList ID="YEAR" runat="server" Width="80px" 
                            onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" 
                            AutoPostBack="True">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="YEAR" Font-Bold="True"></asp:RequiredFieldValidator>
                    </td>
                    <td align="left" style=" height: 32px">
                    </td>                    
                </tr>
            </table> 
        </td>
    </tr>
    <tr>
        <td style="width: 899px; height: 283px;">
        <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;" align="center">
        <tr>
            <td style="height: 7px">
                <asp:Label ID="Label1" runat="server" Text="1" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label2" runat="server" Text="2" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label3" runat="server" Text="3" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label4" runat="server" Text="4" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label5" runat="server" Text="5" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label6" runat="server" Text="6" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label7" runat="server" Text="7" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
        </tr>
         <tr style= "height: 40px">
         <td style="width: 141px; height: 14px" align="center">
             <asp:DropDownList ID="DLA1" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                 <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB1" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
         <asp:DropDownList ID="DLA2" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB2" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                <asp:ListItem></asp:ListItem>
                <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList></td>
        <td style="width: 141px; height: 14px;" align="center">
        <asp:DropDownList ID="DLA3" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
            <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB3" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
         </td>
        <td style="width: 141px; height: 14px;" align="center">
            <asp:DropDownList ID="DLA4" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB4" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList></td>
        <td style="width: 141px; height: 14px;" align="center">
            <asp:DropDownList ID="DLA5" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB5" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
         </td>
        <td style="width: 141px; height: 14px;" align="center">
            <asp:DropDownList ID="DLA6" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB6" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList></td>
             <td align="center" style="width: 141px; height: 14px">
             <asp:DropDownList ID="DLA7" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                 <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB7" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         </tr>
         <tr>
            <td style="height: 7px">
                <asp:Label ID="Label8" runat="server" Text="8" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label9" runat="server" Text="9" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label10" runat="server" Text="10" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label11" runat="server" Text="11" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label12" runat="server" Text="12" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label13" runat="server" Text="13" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label14" runat="server" Text="14" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
        </tr>
         <tr style= "height: 40px">
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA8" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB8" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA9" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB9" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA10" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB10" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA11" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB11" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
            </td>
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA12" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB12" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             &nbsp;</td>
         <td style="height: 14px; width: 141px;" align="center">
             <asp:DropDownList ID="DLA13" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB13" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
             <td align="center" style="width: 141px; height: 14px">
             <asp:DropDownList ID="DLA14" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                 <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB14" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         
         </tr>
         <tr>
            <td style="height: 7px">
                <asp:Label ID="Label15" runat="server" Text="15" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label16" runat="server" Text="16" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label17" runat="server" Text="17" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label18" runat="server" Text="18" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label19" runat="server" Text="19" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label20" runat="server" Text="20" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label21" runat="server" Text="21" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
        </tr>
         <tr style= "height: 40px">
            <td style="height: 14px; width: 141px;" align="center">
            <asp:DropDownList ID="DLA15" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB15" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
         <asp:DropDownList ID="DLA16" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB16" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         <td style="height: 14px; width: 141px;" align="center">
         <asp:DropDownList ID="DLA17" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB17" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
         </td>
         <td style="width: 141px; height: 14px" align="center">
         <asp:DropDownList ID="DLA18" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB18" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
         </td>
         <td style="height: 14px; width: 141px;" align="center">
         <asp:DropDownList ID="DLA19" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB19" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             &nbsp;</td>
         <td style="height: 14px; width: 141px;" align="center">
         <asp:DropDownList ID="DLA20" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
             <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB20" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
             <td align="center" style="width: 141px; height: 14px">
             <asp:DropDownList ID="DLA21" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                 <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB21" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
             </td>
         
         </tr>
         <tr>
            <td style="height: 7px">
                <asp:Label ID="Label22" runat="server" Text="22" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label23" runat="server" Text="23" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label24" runat="server" Text="24" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label25" runat="server" Text="25" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label26" runat="server" Text="26" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label27" runat="server" Text="27" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label28" runat="server" Text="28" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
        </tr>
            <tr style= "height: 40px">
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA22" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB22" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA23" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB23" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA24" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB24" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                
                <asp:DropDownList ID="DLA25" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB25" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA26" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB26" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA27" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB27" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 141px; height: 14px">
                <asp:DropDownList ID="DLA28" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB28" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
            </tr>
            <tr>
            <td style="height: 7px">
                <asp:Label ID="Label29" runat="server" Text="29" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label30" runat="server" Text="30" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
            <td style="height: 7px">
                <asp:Label ID="Label31" runat="server" Text="31" Font-Size="Smaller" Visible="False" CssClass="text"></asp:Label>
            </td>
        </tr>
            <tr style= "height: 40px">
                <td align="center" style="width: 143px; height: 12px">
                <asp:DropDownList ID="DLA29" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB29" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 143px; height: 12px">
                <asp:DropDownList ID="DLA30" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB30" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
                <td align="center" style="width: 143px; height: 12px">
                <asp:DropDownList ID="DLA31" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False" AppendDataBoundItems="True">
                    <asp:ListItem></asp:ListItem>
             </asp:DropDownList>
             <asp:DropDownList ID="DLB31" runat="server" Width="50px" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Enabled="False">
                 <asp:ListItem></asp:ListItem>
                 <asp:ListItem>WO</asp:ListItem>
                 <asp:ListItem>PH</asp:ListItem>
                 <asp:ListItem>RH</asp:ListItem>
             </asp:DropDownList>
                </td>
            </tr>
         </table>
        </td>
    </tr>
    <tr>
        <td align="center" >
            <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="For any date, Fill only 1 Value" CssClass="text" ></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="center" >
            <asp:Label id="Label32" runat="server" ForeColor="Red" Font-Bold="True" CssClass="text"></asp:Label>
        </td>
    </tr>      
</table>
    <center>&nbsp;</center>
    <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td>
                <asp:Button id="Find1" runat="server" ForeColor="Black" Text="Find" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="Edit1" runat="server" ForeColor="Black" Text="Edit" CausesValidation="False" Enabled="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="Save1" runat="server" ForeColor="Black" Text="Save" CausesValidation="False" Enabled="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="Revert1" runat="server" ForeColor="Black" Text="Revert" CausesValidation="False" Enabled="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="exit1" runat="server" ForeColor="Black" Text="Exit" CausesValidation="False" CssClass="button1"></asp:Button>
            </td>
        </tr>
    </table>
</center>
</asp:Content>
