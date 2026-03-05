Imports System.Data.OleDb

Partial Class mst_shift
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
                Session("teb") = "SHIFT_MST"
                Session("listqry") = "SHIFT_CODE,SHIFT_NAME,SHIFT_START,SHIFT_END,LATE_IN_GRACE,EARLY_OUT_GRACE,LUNCH_IN,LUNCH_OUT,LOC_CODE"
                Session("prkey") = "SHIFT_CODE"
                Session("list") = "SHIFT_CODE,SHIFT_NAME,SHIFT_START,SHIFT_END"
                Session("page") = "mst_shift.aspx"
            End If

            If Not IsPostBack Then
                con = conn.RET_CONN()
                'If con.State = ConnectionState.Closed Then 'MEHUL
                '    con.Open()
                'End If
                If con.State = Data.ConnectionState.Closed Then 'MIHIR
                    con.Open()
                End If
                Dim c As Integer = 0
                Dim i As Integer = 0
                da = New OleDbDataAdapter("select LOC_CODE from LOC_MST ", con)
                da.Fill(ds, "LOC_MST")
                c = ds.Tables(0).Rows.Count

                For i = 0 To c - 1
                    LOC_CODE.Items.Add(ds.Tables(0).Rows(i)("LOC_CODE").ToString)
                Next
                con.Close()
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    
End Class
