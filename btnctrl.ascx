<%@ Control Language="VB" AutoEventWireup="false" Inherits="VBDESK_WEB.btnctrl" Codebehind="btnctrl.ascx.vb" %>
<%@ Register Assembly="msWebControlsLibrary" Namespace="msWebControlsLibrary" TagPrefix="cc1" %>
<%@ Register Assembly="EO.Web" Namespace="EO.Web" TagPrefix="eo" %> 
<center>
    <table style=" top:2; border-right : purple thin ridge; border-top: purple thin ridge; border-left: purple thin ridge; border-bottom: purple thin ridge;">
        <tr>
            <td style="height: 20px" >
                <asp:TextBox ID="addedit" runat="server" Visible="False" Width="1px"></asp:TextBox>
                <cc1:ExImageButton ID="find" runat="server" ImageUrl="images/color_search.png" DisableImageURL="images/grey_search.png"  Text="Search" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White"  TabIndex="1"  CausesValidation="False" Font-Bold="True" Font-Size="Medium" ToolTip="Search" />
                <cc1:ExImageButton ID="add" runat="server" ImageUrl="images/color_add.png" DisableImageUrl="images/grey_add.png" Text="Add" ToolTip= "Add Record" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White" TabIndex="2"  CausesValidation="false" Font-Bold="True" Font-Size="Medium" />
                <cc1:ExImageButton ID="edit" runat="server" ImageUrl="images/color_edit.png" DisableImageUrl="images/grey_edit.png" Text="Edit" ToolTip ="Edit Data" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White" TabIndex="3"  CausesValidation="false" Font-Bold="True" Font-Size="Medium"  />
                <cc1:ExImageButton ID="save"  OnClientClick="return validate()" runat="server" ImageUrl="images/color_save.png" DisableImageUrl="images/grey_save.png" Text="Save" ToolTip ="Save Changes" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White"  TabIndex="4"  CausesValidation="true" Font-Bold="True" Font-Size="Medium" Enabled="False"  />
                <cc1:ExImageButton ID="revers" runat="server" ImageUrl="images/color_revert.png" DisableImageUrl="images/grey_revert.png" Text="Revert"  ToolTip ="Cancel Changes" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White"  TabIndex="5" CausesValidation="false" Font-Bold="True" Font-Size="Medium" Enabled="False" />
                <cc1:ExImageButton ID="del" runat="server"  OnClientClick="return confirm('Are you sure you want to delete the record ?')" ImageUrl="images/color_delete.png" DisableImageUrl="images/grey_delete.png" Text="Delete" ToolTip ="Delete Record" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White" TabIndex="6" CausesValidation="false" Font-Bold="True" Font-Size="Medium" />
                <cc1:ExImageButton id="list" runat="server" ImageUrl="images/color_list.png" DisableImageUrl="images/grey_list.png"  Text="List" ToolTip ="List Records" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White" TabIndex="7" CausesValidation="false" Font-Bold="True" Font-Size="Medium" />
                <cc1:ExImageButton id="exit1" runat="server" ImageUrl="images/color_exit.png" DisableImageUrl="images/grey_exit.png"  Text="List" ToolTip ="List Records" BackColor="#E0E0E0" BorderColor="Gray" BorderStyle="Double" ForeColor="White" TabIndex="8" CausesValidation="false" Font-Bold="True" Font-Size="Medium"  />  
            </td>
        </tr>
    </table>
</center>
<center>
    <asp:Label ID="lbl_nf" runat="server"  Font-Bold="True" Font-Size="Larger" ForeColor="Firebrick" Height="8px" style="z-index: 90; left: 8px; position:relative; " BackColor="Transparent"></asp:Label>
</center>

