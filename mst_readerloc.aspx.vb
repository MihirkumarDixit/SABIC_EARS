Imports System.Data.OleDb
Partial Class mst_readerloc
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
                Session("teb") = "RDRLOC_MST"
                Session("listqry") = "RDRLOC_CODE,RDRLOC_NAME,LOC_CODE"
                Session("prkey") = "RDRLOC_CODE"
                Session("list") = "RDRLOC_CODE,RDRLOC_NAME"
                Session("page") = "mst_readerloc.aspx"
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
