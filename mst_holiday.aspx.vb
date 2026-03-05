Imports System.Data.OleDb
Partial Class mst_holiday
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds As New System.Data.DataSet
    Dim da As New OleDbDataAdapter
    Dim ds1 As New System.Data.DataSet
    Dim da1 As New OleDbDataAdapter

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        HOLI_DATE.SelectedDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim c As Integer = 0
        Dim i As Integer = 0
        Try
            Session.LCID = 2057
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "HOLIDAY_MST"
                Session("listqry") = "HOLI_DATE,HOLI_NAME,COMP_CODE,CTG_CODE,RH"
                Session("prkey") = "HOLI_DATE"
                Session("list") = "convert(char,HOLI_DATE,103) as HOLI_DATE,HOLI_NAME"
                Session("page") = "mst_holiday.aspx"
            End If
            If Not IsPostBack Then
                con = conn.RET_CONN()
                'If con.State = ConnectionState.Closed Then con.Open() 'MEHUL
                
                If con.State = Data.ConnectionState.Closed Then 'MIHIR
                    con.Open()
                End If
                da = New OleDbDataAdapter("select CTG_CODE from CATAGORY_MST order by CTG_CODE", con)
                da.Fill(ds, "CATAGORY_MST")
                c = ds.Tables(0).Rows.Count
                For i = 0 To c - 1
                    CTG_CODE.Items.Add(ds.Tables(0).Rows(i)("CTG_CODE").ToString)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                da1 = New OleDbDataAdapter("select COMP_CODE from COMP_MST order by COMP_CODE", con)
                da1.Fill(ds1, "COMP_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    COMP_CODE.Items.Add(ds1.Tables(0).Rows(i)("COMP_CODE").ToString)
                Next
                ds1.Clear()
                ds1.Dispose()
                da1.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class
