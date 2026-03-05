Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration.ConfigurationManager
Imports System.IO

Public Class Schedule_Generate

    Inherits System.Web.UI.Page

    Dim con As New OleDbConnection
    Dim CONN As New Class1
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim i, j As Integer
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If IsPostBack = False Then
                ddl_month.Items.Clear()
                ddl_year.Items.Clear()
                lbl_error.Text = ""
                con = CONN.RET_CONN
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                i = 0
                For i = 1 To 12
                    ddl_month.Items.Add(i.ToString)
                Next
                i = 0
                For i = 0 To 19
                    ddl_year.Items.Add(2014 + i)
                Next
                'ddl_month.Text = Date.Today.ToString("M")
                'ddl_year.Text = Date.Today.ToString("yyyy")
            End If
        Catch ex As Exception
            lbl_error.Text = ex.Message
        End Try

    End Sub

    Protected Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        If Session("utype") = "S" Then
            Response.Redirect("Menu.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        ElseIf Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        Else
            Response.Redirect("Menu.aspx")
        End If
    End Sub

    Private Sub btn_gen_Click(sender As Object, e As System.EventArgs) Handles btn_gen.Click
        btn_gen.Enabled = False
        Try
            lbl_msg.Text = ""
            Dim ow As String
            con = CONN.RET_CONN
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            If chk_ow.Checked = True Then
                ow = "Y"
            Else
                ow = "N"
            End If
            lbl_msg.Text = ""
            lbl_error.Text = ""
            da = New OleDbDataAdapter("select EMP_CODE FROM EMP_MST", con)
            da.Fill(ds, "EMP_MST")

            If ds.Tables(0).Rows.Count > 0 Then

                For j = 0 To ds.Tables(0).Rows.Count - 1
                    cmd = New OleDbCommand("exec gen_schedule  '" + ds.Tables(0).Rows(j)("emp_code").ToString + "','" + ddl_year.Text.ToString + "','" + ddl_month.Text.ToString + "','" + ow.ToString + "'", con)
                    cmd.ExecuteNonQuery()
                    'lbl_msg.Text = ds.Tables(0).Rows(j)("emp_code").ToString
                Next

                lbl_msg.Text = "Schedule Generated for Month : " + ddl_month.Text.ToString + " and Year : " + ddl_year.Text.ToString
            Else
                MsgBox("No Employee Exist...")
            End If
            con.Close()
            'ds.Clone()
            ds.Clear()
        Catch ex As Exception
            lbl_error.Text = ex.Message
        End Try
        btn_gen.Enabled = True
    End Sub
End Class