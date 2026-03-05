Imports System.Data.OleDb
Imports System.Data

Partial Public Class REPORT_ACCEPT_REJECT
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    'Dim cmd, cmd1 As OleDbCommand
    'Dim c1 As Integer = 0
    'Dim d As Date
    'Dim d1 As Date

    Public Sub fill_grid()
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        da = New OleDbDataAdapter("SELECT E.EMP_CODE,EMP_NAME,PUNCHDATE,CURRENT_SHIFT,NEW_SHIFT,CASE WHEN STATUS='A' THEN 'ACCEPT' WHEN STATUS='R' THEN 'REJECT' ELSE 'PENDING' END AS 'STATUS' FROM SHIFT_REQUEST SR,EMP_MST E WHERE E.EMP_CODE=SR.EMP_CODE AND E.EMP_CODE='" + Session("USER_NAME") + "' ORDER BY PUNCHDATE DESC", con)
        da.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            GV.DataBind()
        Else
            GV.DataSource = ds
            GV.DataBind()
           
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub

    Protected Sub btn_exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
    End Sub
End Class