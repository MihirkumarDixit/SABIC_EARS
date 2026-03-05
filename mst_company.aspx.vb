Imports System.Data
Imports System.Data.OleDb

Partial Class mst_company
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds, ds2 As New DataSet
    Dim da, da2 As New OleDbDataAdapter
    Dim c As Integer = 0
    Dim i As Integer = 0
    Dim c2 As Integer = 0

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "COMP_MST"
                Session("listqry") = "COMP_CODE,COMP_NAME,LB1,LB2,LB3,LB4,LB5,LB6,LWB1,LWB2,LWB3,LWB4,LWB5,LWB6,ADDR1,ADDR2,ADDR3"
                Session("prkey") = "COMP_CODE"
                Session("list") = "COMP_CODE,COMP_NAME"
                Session("page") = "mst_company.aspx"
            End If

            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N'", con)
                da.Fill(ds, "LEAVE_MST")
                c = ds.Tables(0).Rows.Count
                For i = 0 To c - 1
                    LB1.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LB2.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LB3.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LB4.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LB5.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LB6.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                da2 = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'Y'", con)
                da2.Fill(ds2, "LEAVE_MST")
                c2 = ds2.Tables(0).Rows.Count
                For i = 0 To c2 - 1
                    LWB1.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LWB2.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LWB3.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LWB4.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LWB5.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    LWB6.Items.Add(ds2.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                Next
                ds2.Clear()
                ds2.Dispose()
                da2.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub
   
    Protected Sub LB1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LB1.SelectedIndexChanged
        Try
            LB2.Enabled = True
            Session("ddl1") = LB1.SelectedItem.ToString
            LB2.Items.Clear()
            LB2.Items.Add(" ")

            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            If Session("ddl1").ToString = " " Then
                da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N'", con)
                da.Fill(ds, "LEAVE_MST")
            Else
                da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N' and LEAVE_CODE <>'" + Session("ddl1").ToString + "'", con)
                da.Fill(ds, "LEAVE_MST")
            End If
            c = ds.Tables(0).Rows.Count
            da.Fill(ds, "LEAVE_MST")
            For i = 0 To c - 1
                LB2.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub LB2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LB2.SelectedIndexChanged
        Try
            LB3.Enabled = True
            Session("ddl2") = LB2.SelectedItem.ToString
            LB3.Items.Clear()
            LB3.Items.Add(" ")
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N' and LEAVE_CODE <>'" + Session("ddl2").ToString + "' and LEAVE_CODE <>'" + Session("ddl1").ToString + "'", con)
            da.Fill(ds, "LEAVE_MST")
            c = ds.Tables(0).Rows.Count
            For i = 0 To c - 1
                LB3.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub LB3_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LB3.SelectedIndexChanged
        Try
            Session("ddl3") = LB3.SelectedItem.ToString
            LB4.Items.Clear()
            LB4.Enabled = True
            LB4.Items.Add(" ")
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N' and LEAVE_CODE <>'" + Session("ddl2").ToString + "' and LEAVE_CODE <>'" + Session("ddl1").ToString + "'and LEAVE_CODE <>'" + Session("ddl3").ToString + "'", con)
            da.Fill(ds, "LEAVE_MST")
            c = ds.Tables(0).Rows.Count
            For i = 0 To c - 1
                LB4.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub LB4_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LB4.SelectedIndexChanged
        Try
            Session("ddl4") = LB4.SelectedItem.ToString
            LB5.Items.Clear()
            LB5.Enabled = True
            LB5.Items.Add(" ")
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N' and LEAVE_CODE <>'" + Session("ddl2").ToString + "' and LEAVE_CODE <>'" + Session("ddl1").ToString + "'and LEAVE_CODE <>'" + Session("ddl3").ToString + "'and LEAVE_CODE <>'" + Session("ddl4").ToString + "'", con)
            da.Fill(ds, "LEAVE_MST")
            c = ds.Tables(0).Rows.Count
            For i = 0 To c - 1
                LB5.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub LB5_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LB5.SelectedIndexChanged
        Try
            Session("ddl5") = LB5.SelectedItem.ToString
            LB6.Items.Clear()
            LB6.Enabled = True
            LB6.Items.Add(" ")
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            da = New OleDbDataAdapter("select LEAVE_CODE from LEAVE_MST where LWB= 'N' and LEAVE_CODE <>'" + Session("ddl2").ToString + "' and LEAVE_CODE <>'" + Session("ddl1").ToString + "'and LEAVE_CODE <>'" + Session("ddl3").ToString + "'and LEAVE_CODE <>'" + Session("ddl4").ToString + "'and LEAVE_CODE <>'" + Session("ddl5").ToString + "'", con)
            da.Fill(ds, "LEAVE_MST")
            c = ds.Tables(0).Rows.Count
            For i = 0 To c - 1
                LB6.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class