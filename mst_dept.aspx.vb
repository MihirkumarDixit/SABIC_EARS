Imports System.Data.OleDb
Partial Class mst_dept
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds As New System.Data.DataSet
    Dim da As New OleDbDataAdapter

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "DEPT_MST"
                Session("listqry") = "DEPT_CODE,DEPT_NAME,DEPT_DESC"
                Session("prkey") = "DEPT_CODE"
                Session("list") = "DEPT_CODE,DEPT_NAME"
                Session("page") = "mst_dept.aspx"
            End If
            'If Not IsPostBack Then
            '    con = conn.RET_CONN()
            '    'If con.State = ConnectionState.Closed Then 'MEHUL
            '    '    con.Open()
            '    'End If
            '    If con.State = Data.ConnectionState.Closed Then 'MIHIR
            '        con.Open()
            '    End If

            '    con.Close()
            'End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

End Class