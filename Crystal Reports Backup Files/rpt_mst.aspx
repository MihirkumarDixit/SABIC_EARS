<%@ Page Language="VB" AutoEventWireup="false" Inherits="VBDESK_WEB.rpt_mst"  Codebehind="rpt_mst.aspx.vb" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Report Display</title>
    <%-- ADD BELOW meta TAG IF REPORT SHOWS DATA IN HALF SCREEN--%>
    <meta http-equiv="X-UA-Compatible" content="IE=9" >
   
</head>
<body>
    <form id="Rpt_View" runat="server">
        <div>
            <center>
                <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" DisplayToolbar="True"
                HasToggleParameterPanelButton="False" HasPageNavigationButtons="True" HasGotoPageButton="True" HasSearchButton="True"
                ToolPanelView="None" HasCrystalLogo="False" HasToggleGroupTreeButton="false"
                ReuseParameterValuesOnRefresh="True" HasExportButton="True" Visible="True"
                Style="z-index: 19; left: 0px; position: relative; top: 0px"/>
                &nbsp;
            </center>
        </div>
    </form>
</body>
</html>

