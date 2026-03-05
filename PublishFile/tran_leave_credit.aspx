<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="VBDESK_WEB.tran_leave_credit" title="Untitled Page" Codebehind="tran_leave_credit.aspx.vb" %>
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
    numcheck = /^([0-9.]*)$/;
    return numcheck.test(keychar);
}
</script>
<center>
    <asp:Label ID="Label19" runat="server" CssClass="head" Text="Leave Credit"></asp:Label>
</center>
<center>&nbsp;</center>
<center>
<table style="border-right : black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
    <tr>
        <td align="center">
            <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                <tr>
                    <td colspan="12">
                        <asp:Label ID="Label3" runat="server" CssClass="text" Text="Company Code :-"></asp:Label>
                        <asp:DropDownList ID="COMP_CODE" runat="server" AutoPostBack="True" Width="120px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="12">
                        <asp:Label ID="Label5" runat="server" CssClass="text" Text="-: Leave Credit :-"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width:160px;"> 
                        <asp:Label ID="Label7" runat="server" CssClass="text" Text="Month :"></asp:Label><asp:DropDownList ID="MONTH" runat="server" Width="100px">
                            <asp:ListItem Value="1">January</asp:ListItem>
                            <asp:ListItem Value="2">February</asp:ListItem>
                            <asp:ListItem Value="3">March</asp:ListItem>
                            <asp:ListItem Value="4">April</asp:ListItem>
                            <asp:ListItem Value="5">May</asp:ListItem>
                            <asp:ListItem Value="6">June</asp:ListItem>
                            <asp:ListItem Value="7">July</asp:ListItem>
                            <asp:ListItem Value="8">August</asp:ListItem>
                            <asp:ListItem Value="9">September</asp:ListItem>
                            <asp:ListItem Value="10">October</asp:ListItem>
                            <asp:ListItem Value="11">November</asp:ListItem>
                            <asp:ListItem Value="12">December</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Label ID="LB1" runat="server" Text="LB1" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LB2" runat="server" Text="LB2" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LB3" runat="server" Text="LB3" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LB4" runat="server" Text="LB4" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LB5" runat="server" Text="LB5" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LB6" runat="server" Text="LB6" BorderWidth="1px" Width="50px" CssClass="text"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width:160px;"> 
                        <asp:Label ID="Label9" runat="server" CssClass="text" Text="Year :"></asp:Label><asp:DropDownList ID="YEAR" runat="server" Width="100px">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:TextBox ID="BL1" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="BL2" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="BL3" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="BL4" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="BL5" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="BL6" runat="server" onkeypress="return onlynumeric(event)" BorderWidth="1px" Width="50px" MaxLength="5" CssClass="text"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </td>
    </tr> 
    <tr>
        <td align="center" >
            <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                <tr>
                    <td align="left">
                        <asp:RadioButton ID="ALL" runat="server" Text=" All" GroupName="Select" AutoPostBack="True" Checked="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="SELRNG" runat="server" Text=" Selected Range" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="SELEMP" runat="server" Text=" Selected Employee" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td>
                    <td align="left">
                        <asp:RadioButton ID="Manual" runat="server" Text=" Select Manually" GroupName="Select" AutoPostBack="True" Width="180px" CssClass="text"/>
                    </td> 
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="center">
            <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
                <tr>
                    <td>
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                            <table>
                                <tr>
                                    <td>Location</td>
                                    <td align="right" colspan="2">
                                        <asp:DropDownList ID="LOC_NAME" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Department</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="DEPT_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="DEPT_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Designation</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="DSG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="DSG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">Category</td>
                                    <td >From</td>
                                    <td >
                                        <asp:DropDownList ID="CTG_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2" >To</td>
                                    <td >
                                        <asp:DropDownList ID="CTG_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        Area</td>
                                    <td>
                                        From</td>
                                    <td>
                                        <asp:DropDownList ID="AREA_NMFRM" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                        To</td>
                                    <td>
                                        <asp:DropDownList ID="AREA_NMTO" runat="server" DataTextField="AREA_NAME" DataValueField="AREA_NAME"
                                            onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        SBU</td>
                                    <td>
                                        From</td>
                                    <td>
                                        <asp:DropDownList ID="SBU_NMFRM" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                        To</td>
                                    <td>
                                        <asp:DropDownList ID="SBU_NMTO" runat="server" AutoPostBack="True" DataTextField="AREA_NAME"
                                            DataValueField="AREA_NAME" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';"
                                            onfocus="this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" Width="250px">
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td align="left">Grade</td>
                                    <td>From</td>
                                    <td>
                                        <asp:DropDownList ID="GRD_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan="2">To</td>
                                    <td>
                                        <asp:DropDownList ID="GRD_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList>    
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="SEC_NMFRM" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px" AutoPostBack="True">
                                        </asp:DropDownList></td>
                                    <td colspan="2">
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="SEC_NMTO" runat="server" onfocus= "this.style.backgroundColor='#fffacd'; this.style.color = 'bLACK';" onblur="this.style.backgroundColor='Window'; this.style.color='WindowText';" Width="250px">
                                        </asp:DropDownList></td>
                                </tr>
                            </table>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                            <center>
                            <table>
                                <tr>
                                    <td >
                                        <asp:GridView ID="GV" runat="server" AutoGenerateColumns="False" DataKeyNames="EMP_CODE" AllowPaging="True" style="border-left-color: darkgray; border-bottom-color: darkgray; border-top-style: solid; border-top-color: darkgray; border-right-style: solid; border-left-style: solid; border-right-color: darkgray; border-bottom-style: solid" Width="600px" PageSize="15" CssClass="text">
                                            <Columns>
                                                <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle BackColor="Gray" />
                                            </asp:TemplateField>
                                                <asp:BoundField DataField="EMP_CODE" HeaderText="Employee Code" ReadOnly="True" SortExpression="EMP_CODE" >
                                                    <HeaderStyle BackColor="Gray" ForeColor="White" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" >
                                                    <HeaderStyle BackColor="Gray" BorderColor="White" ForeColor="White" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                &nbsp;
                                            </EmptyDataTemplate>
                                            <HeaderStyle Wrap="True" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            </center>
                            </asp:View>
                            <asp:View ID="View3" runat="server">
                            <center>
                            <table>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label2" runat="server" Text="Employee Code 1 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode1" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label4" runat="server" Text="Employee Code 2 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode2" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>                                                                
                                <tr>
                                    <td >
                                        <asp:Label ID="Label6" runat="server" Text="Employee Code 3 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode3" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label8" runat="server" Text="Employee Code 4 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode4" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label10" runat="server" Text="Employee Code 5 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode5" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label12" runat="server" Text="Employee Code 6 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode6" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label14" runat="server" Text="Employee Code 7 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode7" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="Label16" runat="server" Text="Employee Code 8 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode8" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr> 
                                <tr>
                                    <td >
                                        <asp:Label ID="Label18" runat="server" Text="Employee Code 9 :- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode9" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <asp:Label ID="lbl_Emp_Code" runat="server" Text="Employee Code 10:- " CssClass="text"></asp:Label>
                                        <asp:TextBox ID="txt_EmpCode10" runat="server" onkeypress="return onlynumeric(event)" Width="120px"></asp:TextBox>&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_Info" runat="server" Width="100%" ForeColor="Green" Text="EmployeeCode required for Updation." CssClass="text" ></asp:Label>
                                    </td>
                                </tr>                                                                                                                                                                                                                                                               
                            </table>
                            </center>
                            </asp:View>
                        </asp:MultiView>
                    </td>
                </tr>
            </table>
            <asp:Label id="Label1" runat="server" ForeColor="#FF8080" Font-Bold="True" BorderStyle="None" CssClass="text"></asp:Label>
        </td>
    </tr>
</table>
    <center>&nbsp;</center>
    <table style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;">
        <tr>
            <td>
                <asp:Button id="Save" runat="server" Text="Save" CssClass="button1"></asp:Button>&nbsp;
                <asp:Button id="exit1" runat="server" Text="Exit" CausesValidation="False" CssClass="button1"></asp:Button>
            </td>
        </tr>
    </table>
</center>
</asp:Content>

