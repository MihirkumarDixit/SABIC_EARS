Imports System.Data.OleDb
Imports System.Data

Partial Class mstrpt2
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim LstItem As ListItem
    Dim i As Integer

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        frm_dt.SelectedDate = Now.Date.ToString
        frm_dt.MaxValidDate = Now.Date.ToString
        to_dt.SelectedDate = Now.Date.ToString
        to_dt.MaxValidDate = Now.Date.ToString
    End Sub

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                'MEHUL DONE
                Dim i As Integer = 0, c As Integer = 0
                da = New OleDbDataAdapter("select v_code,v_name from visitor_mst order by v_code asc", con)
                da.Fill(ds, "visitor_mst1")
                c = ds.Tables("visitor_mst1").Rows.Count
                For i = 0 To c - 1
                    frm_ddl.Items.Add(ds.Tables("visitor_mst1").Rows(i)("v_code").ToString)
                Next
                da = New OleDbDataAdapter("select v_code,v_name from visitor_mst order by v_code desc", con)
                da.Fill(ds, "visitor_mst2")
                c = ds.Tables("visitor_mst2").Rows.Count
                For i = 0 To c - 1
                    to_ddl.Items.Add(ds.Tables("visitor_mst2").Rows(i)("v_code").ToString)
                Next
                da.Dispose()
                ds.Clear()
                ds.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub gen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles gen.Click
        Try
            Dim whr As String = ""
            'MEHUL
            If frm_ddl.SelectedItem.Text = " " Or frm_ddl.SelectedItem.Text.Length = 0 Then
                Response.Write("<script>alert('Select From')</script>")
                Exit Sub
            ElseIf to_ddl.SelectedItem.Text = " " Or to_ddl.SelectedItem.Text.Length = 0 Then
                Response.Write("<script>alert('Select To')</script>")
                Exit Sub
            End If
            If frm_dt.SelectedDate > to_dt.SelectedDate Then
                Response.Write("<script>alert('Select Proper Date...')</script>")
                Exit Sub
            End If
            'Session("frm") = frm_ddl.SelectedItem.Value
            'Session("to") = to_ddl.SelectedItem.Value

            If frm_ddl.SelectedValue.ToString <> " " And to_ddl.SelectedValue.ToString <> " " Then
                whr = whr + "d.v_code between '" + frm_ddl.SelectedValue.ToString + "' and '" + to_ddl.SelectedValue.ToString + "'"
            End If
            If sel_mst.SelectedItem.Text = "Daily Report" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and visitDate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "visitor_daily_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Master Report" Then
                Session("page") = "visitor_master_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Plann Report" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and entryDate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "visitor_plann_rpt.aspx"
            Else
                Response.Write("<script>alert('Select Option for Master')</script>")
                Exit Sub
            End If
            Session("wr") = whr.ToString
            Dim prop As String = "directories=no, location=no, menubar=no, scrollbars=yes, resizable=yes, addressbar=no, status=yes, toolbar=no, channelmode=yes"
            Response.Write("<script>window.open('rpt_mst.aspx','_blank','" + prop + "');</script>")
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

End Class