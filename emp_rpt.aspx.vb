Imports System.Data.OleDb
Imports System.Data

Partial Class emp_rpt
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As OleDbCommand
    Dim c1 As Integer = 0
    Dim d As Date
    Dim d1 As Date

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        frm_dt.SelectedDate = Now.Date.ToString
        frm_dt.MaxValidDate = Now.Date.ToString
        to_dt.SelectedDate = Now.Date.ToString
        to_dt.MaxValidDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                Label1.Text = Session("MenuItem").ToString
                Dim days As Integer = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)
                Dim years As Integer = DateTime.Now.Year
                Dim y As Integer = years
                For y = years To years - 10 Step -1
                    cmb_year.Items.Add(y.ToString)
                Next

                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("Select EMP_CODE,EMP_NAME from EMP_MST where EMP_CODE='" + Session("uid") + "'", con)
                da.Fill(ds, "EMP_MST")
                If ds.Tables("EMP_MST").Rows.Count > 0 Then
                    lbl_EMP_CODE.Text = ds.Tables("EMP_MST").Rows(0)("EMP_CODE").ToString
                    lbl_EMP_NAME.Text = ds.Tables("EMP_MST").Rows(0)("EMP_NAME").ToString
                End If
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
        'Response.Redirect("Emp_User.aspx")
    End Sub

    Protected Sub gen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles gen.Click
        Try
            If frm_dt.SelectedDate > to_dt.SelectedDate Then
                Response.Write("<script>alert('Select Proper Date...')</script>")
                Exit Sub
            End If
            Dim whr As String = "P.EMP_CODE='" + lbl_EMP_CODE.Text + "'"
            'Dim whr As String = "P.EMP_CODE in (select emp_code from emp_view where reportingoff1='" + lbl_EMP_CODE.Text + "' or reportingoff1='" + lbl_EMP_CODE.Text + "' or emp_code='" + lbl_EMP_CODE.Text + "')"

            If Session("MenuItem").ToString = "Punch Data Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " AND P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "punchdata_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Daily Attendance Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " AND P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Chronic Absentism" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " AND P.PUNCHDATE between (to_date('" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "')-3) and (to_date('" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "')-1)"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("page") = "cr_absent.aspx"

            ElseIf Session("MenuItem").ToString = "Daily Attendance Summary Report" Or Session("MenuItem").ToString = "Monthly Attendance Summary Report" Or Session("MenuItem").ToString = "Monthly Status Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " AND P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Miss Punch Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("page") = "misspunch_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Employee In Same Shift" Then
                'for punchdate checking
                If cmb_month.SelectedItem.Text <> " " Then
                    Dim NewMonth As Integer = cmb_month.SelectedIndex.ToString() + 1
                    Dim fday As String = "01" + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text
                    Dim days As String = DateTime.DaysInMonth(cmb_year.Text, NewMonth)
                    Dim tday As String = days.ToString + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text
                    whr = whr + "and p.PUNCHDATE between '" + fday.ToString + "' and '" + tday.ToString + "'"
                    Session("dt") = fday.ToString + " to " + tday.ToString
                End If
                Session("page") = "emp_sameshift_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Daily Overtime Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("page") = "overtime_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Late Come Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("page") = "latecome_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Absent Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("page") = "dar_rpt.aspx"
            Else
                Response.Write("<script>alert('Report Not Available...')</script>")
                Exit Sub
            End If

            Session("wr") = whr.ToString
            Dim prop As String = "directories=no,  location=no, menubar=no, scrollbars=yes, resizable=yes, addressbar=no, status=yes, toolbar=no, channelmode=yes"
            Response.Write("<script>window.open('rpt_mst.aspx','_blank','" + prop + "');</script>")
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class