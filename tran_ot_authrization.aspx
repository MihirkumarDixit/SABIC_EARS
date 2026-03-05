<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_ot_authrization" title="Untitled Page" Codebehind="tran_ot_authrization.aspx.vb" %>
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
    numcheck = /^([0-9:]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>
    <strong><span style="text-decoration: underline; text-transform: uppercase;">ot&nbsp; authorization</span></strong>
</center>
<center>
<table style="border-right : #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
    <tr>
        <td align="left">
            <asp:Label ID="Label2" runat="server" CssClass="text" Text="Employee Code :"></asp:Label></td>
        <td align="left" style="width:200px;">
            <asp:TextBox ID="EMP_CODE" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" AutoPostBack="True"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="EMP_CODE" Font-Bold="True" Font-Size="Larger"></asp:RequiredFieldValidator>
        </td>
        <td align="left">
            <asp:Label ID="Label3" runat="server" CssClass="text" Text="Employee Name :"></asp:Label></td>
        <td align="left">
            <asp:TextBox ID="EMP_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" 
	            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="200px" Enabled="False"></asp:TextBox>&nbsp;
        </td>
    </tr>
    <tr>
        <td align="left">
            <asp:Label ID="Label4" runat="server" CssClass="text" Text="From Date :"></asp:Label></td>
        <td >
            <eo:DatePicker ID="FRMDATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" VisibleDate="2011-06-01" Width="144px" Height="14px">
                <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
            </eo:DatePicker>
        </td>
        <td align="left">
            <asp:Label ID="Label5" runat="server" CssClass="text" Text="To Date :"></asp:Label></td>
        <td >
            <eo:DatePicker ID="TODATE" runat="server" ControlSkinID="None" DayCellHeight="16" DayCellWidth="24" PickerFormat="dd/MM/yyyy" PopupDownImageUrl="00040202" PopupHoverImageUrl="00040203" PopupImageUrl="00040201" TitleLeftArrowHoverImageUrl="00040205" TitleLeftArrowImageUrl="00040204" TitleRightArrowHoverImageUrl="00040207" TitleRightArrowImageUrl="00040206" VisibleDate="2011-06-01" Width="144px" Height="14px">
                <SelectedDayStyle CssText="font-family: verdana; font-size: 8pt; background-image: url(00040208)" />
                <DisabledDayStyle CssText="font-family: verdana; font-size: 8pt; color:Gray;" />
                <PickerStyle CssText="border-right: black 1px solid; border-top: black 1px solid; font-size: 8pt; border-left: black 1px solid; border-bottom: black 1px solid; font-family: courier new" />
                <CalendarStyle CssText="background-color:#e0e0e0;border-bottom-color:black;border-bottom-style:solid;border-bottom-width:1px;border-left-color:black;border-left-style:solid;border-left-width:1px;border-right-color:black;border-right-style:solid;border-right-width:1px;border-top-color:black;border-top-style:solid;border-top-width:1px;" />
                <DayHoverStyle CssText="font-family: verdana; font-size: 8pt; background-image:url('00040208');" />
                <MonthStyle CssText="background-color:white;border-bottom-color:black;border-left-color:black;border-right-color:black;border-top-color:black;cursor:hand;font-family:verdana;font-size:8pt;" />
                <TitleStyle CssText="padding-right: 3px; padding-left: 3px; font-weight: bold; font-size: 8pt; padding-bottom: 3px; color: black; padding-top: 3px; font-family: tahoma; background-color: transparent" />
                <DayHeaderStyle CssText="font-weight: bold; font-size: 11px; color: black; border-bottom: black 1px solid; font-family: verdana" />
                <DayStyle CssText="font-family: verdana; font-size: 8pt;" />
            </eo:DatePicker>
        </td>
    </tr>
    <tr>
        <td colspan="6" align="center" >
            <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="Find button search only Overstay List of Employee's" CssClass="text" ></asp:Label>
        </td>
    </tr>    
    <tr>
        <td colspan="6" style="border-bottom-width: thick;" visible="true">
            <asp:Label id="Label1" runat="server" Width="424px" Font-Bold="True" ForeColor="Red" CssClass="text"></asp:Label></td>
    </tr>
</table>
<center>&nbsp;</center>
    <table style="border-right: #000000 thin ridge; border-top: #000000 thin ridge; border-left: #000000 thin ridge; border-bottom: #000000 thin ridge;">
        <tr>
            <td>
                <asp:Button id="Find1" runat="server" Text="Find" CausesValidation="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="Save1" runat="server" Text="Save" CausesValidation="False" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="exit1" runat="server" Text="Exit" CausesValidation="False" CssClass="button1"></asp:Button>    
            </td>
        </tr>
    </table>
<center>&nbsp;</center>
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="View1" runat="server">
                <asp:GridView ID="GV" runat="server" AutoGenerateColumns="False" DataKeyNames="EMP_CODE,PUNCHDATE" AllowPaging="True" BorderStyle="Solid" BorderWidth="2px" BorderColor="Black" PageSize="20" CssClass="text">
                <Columns>
                    <asp:BoundField DataField="EMP_CODE" HeaderText="EMP_CODE" ReadOnly="True" SortExpression="EMP_CODE">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="PUNCH1" HeaderText="PUNCH1" SortExpression="PUNCH1">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="PUNCH2" HeaderText="PUNCH2" SortExpression="PUNCH2">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="PUNCHDATE" HeaderText="PUNCHDATE" ReadOnly="True" SortExpression="PUNCHDATE">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="150px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OVERSTAY" HeaderText="OVERSTAY" SortExpression="OVERSTAY">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OVERTIME" HeaderText="OVERTIME" SortExpression="OVERTIME">
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="120px" />
                    </asp:BoundField>  
                    <asp:TemplateField>
                        <HeaderTemplate>OT Auth [hh:mm]</HeaderTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtotauth" runat="server" Width ="70px" onkeypress="return onlynumeric(event)" MaxLength="5"></asp:TextBox>
                        </ItemTemplate>
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="100px" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>OT Remark</HeaderTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtotre" runat="server" Width ="200px" MaxLength="40"></asp:TextBox>
                        </ItemTemplate>
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="200px" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>OT Entry</HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkentry" runat="server" />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="#972296" BorderStyle="Solid" Width="80px" />
                    </asp:TemplateField>
                </Columns>
                    <HeaderStyle BackColor="White" BorderColor="Black" BorderStyle="Solid" />
                </asp:GridView>
            </asp:View> 
        </asp:MultiView>
    </center>
</asp:Content>

