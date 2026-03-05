Imports System.Data.OleDb
Imports System.Data
Partial Public Class MachineStatus
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds As New DataSet
    Dim da As New OleDbDataAdapter

    Dim qry As String = ""

    Protected Sub LinkButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LinkButton1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        MV1.ActiveViewIndex = Int32.Parse(e.Item.Value)
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        Dim qry As String
        If MV1.ActiveViewIndex = 0 Then
            qry = "SELECT  SRNO, LOCATION, CASE WHEN MTYPE = 'E' THEN 'Employee' WHEN MTYPE = 'C' THEN 'Contractor' WHEN MTYPE = 'V' THEN 'Visitor' ELSE 'N/A' END AS 'Type' , C_STATUS, L_STATUS, R_STATUS FROM MACHINEINFO WHERE upper(C_STATUS) LIKE 'C%' ORDER BY SRNO,C_STATUS"
            da.SelectCommand = New OleDbCommand(qry, con)
            da.Fill(ds, qry)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()
            GridView1.Dispose()

        ElseIf MV1.ActiveViewIndex = 1 Then
            qry = "SELECT  SRNO, LOCATION, CASE WHEN MTYPE = 'E' THEN 'Employee' WHEN MTYPE = 'C' THEN 'Contractor' WHEN MTYPE = 'V' THEN 'Visitor' ELSE 'N/A' END AS 'Type' , C_STATUS, L_STATUS, R_STATUS FROM MACHINEINFO WHERE upper(C_STATUS) NOT LIKE 'C%' ORDER BY SRNO,C_STATUS"       'MEHUL 15-jULY-2014

            da.SelectCommand = New OleDbCommand(qry, con)
            da.Fill(ds, qry)
            GridView2.DataSource = ds.Tables(0)
            GridView2.DataBind()
            GridView2.Dispose()
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    'Private Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
    '    'If e.Row.RowType = DataControlRowType.DataRow Then
    '    'If InStr(e.Row.Cells(3).Text.ToUpper, "DISCONNECT") > 0 Then
    '    'e.Row.BackColor = Drawing.Color.Red
    '    e.Row.Cells(3).ForeColor = Drawing.Color.Green
    '    'End If
    '    'End If
    'End Sub

    Private Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            con = conn.RET_CONN
            If con.State = ConnectionState.Closed Then con.Open()
            qry = "SELECT SRNO, IPADDRESS, LOCATION, C_STATUS, L_STATUS, R_STATUS, RDRLOC_CODE, LOC_CODE FROM MACHINEINFO WHERE upper(C_STATUS) LIKE 'C%' ORDER BY SRNO,C_STATUS"
            da.SelectCommand = New OleDbCommand(qry, con)
            da.Fill(ds, qry)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()
            GridView1.Dispose()
        End If
     
    End Sub
End Class