Imports System.Data.OleDb
Imports System.Data

Partial Class mstrpt3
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
                da = New OleDbDataAdapter("select itemcode from canItem order by itemcode asc", con)
                da.Fill(ds, "canItem1")
                c = ds.Tables("canItem1").Rows.Count
                For i = 0 To c - 1
                    frm_ddl.Items.Add(ds.Tables("canItem1").Rows(i)("itemcode").ToString)
                Next
                da = New OleDbDataAdapter("select itemcode from canItem order by itemcode desc", con)
                da.Fill(ds, "canItem2")
                c = ds.Tables("canItem2").Rows.Count
                For i = 0 To c - 1
                    to_ddl.Items.Add(ds.Tables("canItem2").Rows(i)("itemcode").ToString)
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

            If frm_ddl.SelectedValue.ToString <> " " And to_ddl.SelectedValue.ToString <> " " Then
                whr = whr + "i.itemcode between '" + frm_ddl.SelectedValue.ToString + "' and '" + to_ddl.SelectedValue.ToString + "'"
            End If
            If sel_mst.SelectedItem.Text = "Daily Report" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and punchdate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "c_daily_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Item Master Report" Then
                Session("page") = "c_master_rpt.aspx"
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