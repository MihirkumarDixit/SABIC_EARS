Imports System.Data
Imports System.Data.OleDb

Partial Class tran_leave_delete
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim ds, ds1, ds2, ds3, ds4 As New DataSet
    Dim da, da1, da2, da3, da4 As New OleDbDataAdapter
    Dim cmd, cmd2, cmd3, cmd4 As New OleDbCommand
    Private Tran_Leave As Boolean = False
    Dim Row_No As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            End If
            'MEHUL
            If Not IsPostBack Then
                Call Fill_Grid()
            End If
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Grid()
        Try
            Dim Str As String = ""
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            If EmployeeCode.Text = "" Then
                Str = "select top 100 l.emp_code,emp_name as name,frm_no as form_no,leave_code as leave,convert(char,from_date,106) as from_date,convert(char,to_date,106) as to_date,applied,posted,half,remark from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='Y' order by l.emp_code,from_date,frm_no"
            Else
                Str = "select top 100 l.emp_code,emp_name as name,frm_no as form_no,leave_code as leave,convert(char,from_date,106) as from_date,convert(char,to_date,106) as to_date,applied,posted,half,remark from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='Y' and l.emp_code like '" + EmployeeCode.Text + "%' order by l.emp_code,emp_name,from_date"
            End If
            da = New OleDbDataAdapter(Str, con)
            da.Fill(ds, "LV_FORM")
            GV.DataSource = ds
            GV.DataBind()
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Delete.Click
        Try
            Dim i As Integer = 0
            Dim k As Integer = 0
            Dim Str As String = ""
            Dim Str1 As String = ""
            Dim Str2 As String = ""
            Tran_Leave = False
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            For i = 0 To GV.Rows.Count - 1
                Dim row As GridViewRow = GV.Rows(i)
                If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then

                    'Balance addition in EMP_MST.....
                    'for Cut balance from other leave code...
                    Dim BalFrom As String = ""
                    da1 = New OleDbDataAdapter("select leave_code,bl_from from leave_mst where leave_code='" + GV.Rows(i).Cells(4).Text + "' and bl_from is not null", con)
                    da1.Fill(ds1, "LEAVE_MST")
                    If ds1.Tables(0).Rows.Count > 0 Then
                        BalFrom = ds1.Tables("LEAVE_MST").Rows(0)("bl_from").ToString
                    End If

                    Dim Frm_Month = CDate(GV.Rows(i).Cells(5).Text).Month
                    Dim Frm_Year = CDate(GV.Rows(i).Cells(5).Text).Year

                    Str = "select isnull(lb1,'') as lb1,isnull(lb2,'') as lb2,isnull(lb3,'') as lb3,isnull(lb4,'') as lb4,isnull(lb5,'') as lb5,isnull(lb6,'') as lb6,isnull(lwb1,'') as lwb1,isnull(lwb2,'') as lwb2,isnull(lwb3,'') as lwb3,isnull(lwb4,'') as lwb4,isnull(lwb5,'') as lwb5,isnull(lwb6,'') as lwb6 from comp_mst c,emp_mst e where c.comp_code=e.comp_code and emp_code='" + GV.Rows(i).Cells(1).Text + "'"
                    da2 = New OleDbDataAdapter(Str, con)
                    da2.Fill(ds2, "COMP_MST")
                    If ds2.Tables(0).Rows.Count > 0 Then
                        If ds2.Tables("COMP_MST").Rows(0)("lb1").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb1").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL1=(isnull(BL1,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l1=(isnull(db_l1,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        ElseIf ds2.Tables("COMP_MST").Rows(0)("lb2").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb2").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL2=(isnull(BL2,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l2=(isnull(db_l2,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        ElseIf ds2.Tables("COMP_MST").Rows(0)("lb3").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb3").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL3=(isnull(BL3,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l3=(isnull(db_l3,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        ElseIf ds2.Tables("COMP_MST").Rows(0)("lb4").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb4").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL4=(isnull(BL4,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l4=(isnull(db_l4,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        ElseIf ds2.Tables("COMP_MST").Rows(0)("lb5").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb5").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL5=(isnull(BL5,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l5=(isnull(db_l5,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        ElseIf ds2.Tables("COMP_MST").Rows(0)("lb6").ToString = GV.Rows(i).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb6").ToString = BalFrom.ToString Then
                            Str1 = "update EMP_MST set BL6=(isnull(BL6,'0')+'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "'"
                            Str2 = "update OPBAL set db_l6=(isnull(db_l6,'0')-'" + GV.Rows(i).Cells(8).Text + "') where EMP_CODE = '" + GV.Rows(i).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'"
                        End If
                        'EMP_MST updated here...
                        cmd = New OleDbCommand(Str1, con)
                        cmd.ExecuteNonQuery()
                        'END Balance addition in EMP_MST.....

                        'Update in OPBAL.....
                        cmd2 = New OleDbCommand(Str2, con)
                        cmd2.ExecuteNonQuery()
                        'END Update in OPBAL.....
                    End If

                    'Update in PUNCHRECORD.....
                    cmd3 = New OleDbCommand("update PUNCHRECORD set punch1=punch1,musthalf1='',musthalf2='' where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "' and punchdate between '" + GV.Rows(i).Cells(5).Text + "' and '" + GV.Rows(i).Cells(6).Text + "'", con)
                    cmd3.ExecuteNonQuery()
                    'END Update in PUNCHRECORD.....

                    'Update in LV_FORM.....
                    cmd4 = New OleDbCommand("update LV_FORM set SANCTIONED='D' where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "' and FRM_NO='" + GV.Rows(i).Cells(3).Text + "'", con)
                    k += cmd4.ExecuteNonQuery()
                    'For Log Update in lv_form
                    Call Log_Update2(GV.Rows(i).Cells(1).Text, GV.Rows(i).Cells(3).Text, "D")
                    'END Update in LV_FORM.....
                End If
            Next
            If k > 0 Then
                Label1.Text = "Leave Deletion Successfully..."
                Call Fill_Grid()
            Else
                Label1.Text = "Record NOT Deteleted..."
            End If
            con.Close()
            con.Dispose()
            cmd.Dispose()
            cmd2.Dispose()
            cmd3.Dispose()
            cmd4.Dispose()
            ds1.Clear()
            ds1.Dispose()
            da1.Dispose()
            ds2.Clear()
            ds2.Dispose()
            da2.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Find_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Find.Click
        Call Fill_Grid()
        Label1.Text = ""
    End Sub

    Private Sub Log_Update2(ByVal str As String, ByVal str2 As String, ByVal str3 As String)
        Try
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = "tran_leave_delete.aspx" 'Session("page").ToString
            Dim Final_O As String = "" + str.ToString + "," + str2.ToString + ",Y"
            Dim Final_N As String = "" + str.ToString + "," + str2.ToString + "," + str3.ToString + ""
            Dim Final_K As String = "EMP_CODE,FRM_NO,SANCTIONED"
            Dim ss As String = "insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','edit','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')"
            Cmd_Log = New OleDbCommand(ss, con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

End Class