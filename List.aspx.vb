Imports System.Text
Imports System.Data.OleDb
Imports System.Data

Partial Class List
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim cmd As New OleDbCommand
    Dim ar As Array
    Dim str As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'MEHUL
        Try
            Session.LCID = 2057
            LinkButton1.Attributes.Add("onClick", "javascript:history.back(); return false;")

            ar = Session("listqry").Split(","c)
            If Session("Label1.Text") = "No Record Found" Then
                Session("Label1.Text") = ""
                Exit Sub
            End If

            If Not IsPostBack Then
                Dim Old_Date As Date = DateTime.Now.AddMonths(-3)
                If Session("page") = "tran_manualpunch.aspx" Then
                    If Session("list_emp_code") = "" Then
                        Exit Sub
                    End If
                    'Upto 3 Months Data from system dt will be Display in list for tran_manualpunch
                    str = "select " + Session("list") + " from " + Session("teb") + " where EMP_CODE='" + Session("list_emp_code") + "' and PUNCHDATE between '" + Old_Date.ToString("dd-MMM-yyyy") + "' and '" + Now.Date.ToString("dd-MMM-yyyy") + "' order by " + ar(0)
                    Session("list_page") = "true"

                ElseIf Session("page") = "tran_leave.aspx" Then
                    If Session("list_emp_code") = "" Then
                        Exit Sub
                    End If
                    'Upto 3 Months Data from system dt will be Display in list for tran_leave
                    str = "select " + Session("list") + " from " + Session("teb") + " where EMP_CODE='" + Session("list_emp_code") + "' and APPL_DATE between '" + Old_Date.ToString("dd-MMM-yyyy") + "' and '" + Now.Date.ToString("dd-MMM-yyyy") + "' order by " + ar(0)
                    Session("list_page") = "false"
                ElseIf Session("page") = "employee_leave.aspx" Then
                    'Upto 3 Months Data from system dt will be Display in list for emp_leave
                    str = "select " + Session("list") + " from " + Session("teb") + " where EMP_CODE='" + Session("uid") + "' and APPL_DATE between '" + Old_Date.ToString("dd-MMM-yyyy") + "' and '" + Now.Date.ToString("dd-MMM-yyyy") + "' order by " + ar(0)
                    Session("list_page") = "false"
                Else
                    str = "select " + Session("list") + " from " + Session("teb") + " order by " + ar(0)
                    Session("list_page") = "false"
                End If
                'If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                cmd = New OleDbCommand(str, con)
                GV.DataSource = cmd.ExecuteReader()
                GV.DataBind()
                cmd.Dispose()
                con.Close()
                con.Dispose()
                'End If
            End If
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub GV_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GV.SelectedIndexChanged
        Try
            Session.LCID = 2057
            Dim Row As GridViewRow = GV.Rows(GV.SelectedIndex)
            ar = Session("prkey").Split(","c)
            If GV.SelectedIndex >= 0 Then
                If Row.Cells(1).Text.ToString.IndexOf("/"c) > 0 Then
                    Session("Where") = CDate(Row.Cells(1).Text)
                    Session("cmp") = CDate(Row.Cells(1).Text)
                Else
                    Session("Where") = Mid(Row.Cells(1).Text, 1, 10)
                    Session("cmp") = Mid(Row.Cells(1).Text, 1, 10)
                End If
                If Row.Cells(2).Text.ToString.IndexOf("/"c) > 0 Then
                    Row.Cells(2).Text = CDate(Row.Cells(2).Text)
                Else
                    Row.Cells(2).Text = Row.Cells(2).Text
                End If
                If ar.Length > 1 Then
                    Dim whrstr As String = Convert.ToString(Row.Cells(1).Text + "," + Row.Cells(2).Text)
                    Session("Where") = whrstr
                End If
            End If
            If Session("page") = "tran_manualpunch.aspx" Or Session("page") = "tran_leave.aspx" Then
            Else
                Session("type") = "display"
            End If
            Response.Redirect(Session("page"), False)
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Try
            'If Session("page") = "tran_manualpunch.aspx" Or Session("page") = "tran_leave.aspx" Then
            'Else
            '    Session("type") = "display"
            'End If
            'Response.Redirect(Session("page"), False)

            Dim currentPage As String = Session("page").ToString()
            If Not (currentPage = "tran_manualpunch.aspx" Or currentPage = "tran_leave.aspx") Then
                Session("type") = "display"
            End If
            Response.Redirect(currentPage, False)

        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub
End Class