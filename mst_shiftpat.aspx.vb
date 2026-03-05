Imports System.Data.OleDb
Partial Class mst_shiftpat
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds As New System.Data.DataSet
    Dim da As New OleDbDataAdapter
    Dim ds1 As New System.Data.DataSet
    Dim da1 As New OleDbDataAdapter
   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "SHIFT_PAT_MST"
                Session("listqry") = "SHIFT_PAT_CODE,SHIFT_PAT_NAME,SHIFT_CODE_1,SHIFT_CODE_2,SHIFT_CODE_3,SHIFT_CODE_4,SHIFT_CODE_5,SHIFT_CODE_6,SHIFT_CODE_7,SHIFT_CODE_8,SHIFT_CODE_9,SHIFT_CODE_10,DUR1,DUR2,DUR3,DUR4,DUR5,DUR6,DUR7,DUR8,DUR9,DUR10,WEEKLY_SHIFT,LOC_CODE,WO1,WO2,WO3,WO4,WO5,WO6,WO7,WO8,WO9,WO10"
                Session("prkey") = "SHIFT_PAT_CODE"
                Session("list") = "SHIFT_PAT_CODE,SHIFT_PAT_NAME,SHIFT_CODE_1,SHIFT_CODE_2,SHIFT_CODE_3,SHIFT_CODE_4,SHIFT_CODE_5"
                Session("page") = "mst_shiftpat.aspx"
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
                da = New OleDbDataAdapter("select isnull(LOC_CODE,'') as LOC_CODE from LOC_MST order by LOC_CODE", con)
                da.Fill(ds, "LOC_MST")
                c = ds.Tables(0).Rows.Count
                If c > 0 Then
                    For i = 0 To c - 1
                        LOC_CODE.Items.Add(ds.Tables(0).Rows(i)("LOC_CODE").ToString)
                    Next
                End If

                Dim c1 As Integer = 0
                da1 = New OleDbDataAdapter("select isnull(SHIFT_CODE,'') as SHIFT_CODE from SHIFT_MST order by SHIFT_CODE", con)
                da1.Fill(ds1, "SHIFT_MST")
                c1 = ds1.Tables(0).Rows.Count
                If c1 > 0 Then
                    For i = 0 To c1 - 1
                        SHIFT_CODE_1.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_2.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_3.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_4.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_5.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_6.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_7.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_8.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_9.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        SHIFT_CODE_10.Items.Add(ds1.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                    Next
                End If
                ds.Clear()
                ds.Dispose()
                da.Dispose()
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

    Protected Sub WEEKLY_SHIFT_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles WEEKLY_SHIFT.CheckedChanged
        Try
            If WEEKLY_SHIFT.Checked = True Then
                DUR1.Enabled = False
                DUR2.Enabled = False
                DUR3.Enabled = False
                DUR4.Enabled = False
                DUR5.Enabled = False
                DUR6.Enabled = False
                DUR7.Enabled = False
                DUR8.Enabled = False
                DUR9.Enabled = False
                DUR10.Enabled = False
                WO1.Enabled = False
                WO2.Enabled = False
                WO3.Enabled = False
                WO4.Enabled = False
                WO5.Enabled = False
                WO6.Enabled = False
                WO7.Enabled = False
                WO8.Enabled = False
                WO9.Enabled = False
                WO10.Enabled = False

                'DUR1.Text = ""
                'DUR2.Text = ""
                'DUR3.Text = ""
                'DUR4.Text = ""
                'DUR5.Text = ""
                'DUR6.Text = ""
                'DUR7.Text = ""
                'DUR8.Text = ""
                'DUR9.Text = ""
                'DUR10.Text = ""
                WO1.Checked = False
                WO2.Checked = False
                WO3.Checked = False
                WO4.Checked = False
                WO5.Checked = False
                WO6.Checked = False
                WO7.Checked = False
                WO8.Checked = False
                WO9.Checked = False
                WO10.Checked = False
            Else
                DUR1.Enabled = True
                DUR2.Enabled = True
                DUR3.Enabled = True
                DUR4.Enabled = True
                DUR5.Enabled = True
                DUR6.Enabled = True
                DUR7.Enabled = True
                DUR8.Enabled = True
                DUR9.Enabled = True
                DUR10.Enabled = True
                WO1.Enabled = True
                WO2.Enabled = True
                WO3.Enabled = True
                WO4.Enabled = True
                WO5.Enabled = True
                WO6.Enabled = True
                WO7.Enabled = True
                WO8.Enabled = True
                WO9.Enabled = True
                WO10.Enabled = True
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class