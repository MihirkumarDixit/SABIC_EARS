Imports System.Data
Imports System.Data.OleDb

Partial Class tran_leave_sanction
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim ds, ds1, ds2, ds3, ds4, ds5, ds6, ds7, ds8, ds9, ds10, ds11 As New DataSet
    Dim da, da1, da2, da3, da4, da5, da6, da7, da8, da9, da10, da11 As New OleDbDataAdapter
    Dim cmd, cmd2, cmd3, cmd4, cmd5, cmd6 As New OleDbCommand
    Private Tran_Leave As Boolean = False
    Dim Row_No As Integer
    Dim D_T As New Class1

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
            Dim str As String = ""
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            If EmployeeCode.Text = "" Then
                str = "select top 200 l.emp_code as 'Code',emp_name as 'Name',frm_no as 'Form No',leave_code as 'Leave',convert(datetime,from_date,103) as 'From Date',convert(datetime,to_date,103) as 'To Date',applied as 'Applied',half as 'Half',Remark  from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='P' order by l.EMP_CODE,FROM_DATE,FRM_NO"
            Else
                str = "select l.emp_code as 'Code',emp_name as 'Name',frm_no as 'Form No',leave_code as 'Leave',convert(datetime,from_date,103) as 'From Date',convert(datetime,to_date,103) as 'To Date',applied as 'Applied',half as 'Half',Remark  from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='P' and l.emp_code like '" + EmployeeCode.Text + "%' order by l.emp_code,emp_name,from_date"
            End If
            da3 = New OleDbDataAdapter(str, con)
            da3.Fill(ds3, "LV_FORM")
            GV.DataSource = ds3
            GV.DataBind()
            ds3.Clear()
            ds3.Dispose()
            da3.Dispose()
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

    Protected Sub Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save.Click
        Try
            Dim i As Integer = 0
            Dim k As Integer = 0
            Tran_Leave = False
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            '''''''''''''''''''''''''''''''''''''''''
            If Sanctioned_N.Checked = True Then
                For i = 0 To GV.Rows.Count - 1
                    Dim row As GridViewRow = GV.Rows(i)
                    If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then
                        cmd = New OleDbCommand("update LV_FORM set SANCTIONED='N' where EMP_CODE='" + GV.Rows(i).Cells(1).Text + "' and FRM_NO='" + GV.Rows(i).Cells(3).Text + "'", con)
                        k += cmd.ExecuteNonQuery()
                        'For Log Update in lv_form
                        Call Log_Update2(GV.Rows(i).Cells(1).Text, GV.Rows(i).Cells(3).Text, "N")
                    End If
                Next
                If k > 0 Then
                    Label1.Text = "Leave Reject Successfully..."
                    Call Fill_Grid()
                End If
                Exit Sub
            End If
            ''''''''''''''''''''''''''''''''''''''''
            For i = 0 To GV.Rows.Count - 1
                Dim row As GridViewRow = GV.Rows(i)
                If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then
                    Row_No = i                  'mehul
                    'Row_No = GV.Rows.Count      'mihir
                    da = New OleDbDataAdapter("select leave_code,leave_max,leave_min,pr_equ,ab_equ,lv_equ,wo_club,wo_cover,ph_club,ph_cover,club,club_lst,lwb from LEAVE_MST where leave_code='" + GV.Rows(i).Cells(4).Text + "'", con)
                    da.Fill(ds, "LEAVE_MST")
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0)("ab_equ").ToString = "Y" Then
                            'Leave Without Pay=Y then calculate leave transaction
                            'Club Leave logic NOT apply here. calculate LEAVE TRANSACTION directly for all LEAVE
                            'Club Leave logic apply here then calculate LEAVE TRANSACTION
                            Call Lv_PunchRecord_Update()
                            If Tran_Leave = True Then
                                k += 1
                            Else
                                Label1.Text = "Record NOT Save, check Leave & Leave balance..."
                                Exit Sub
                            End If

                        ElseIf ds.Tables(0).Rows(0)("pr_equ").ToString = "Y" Then
                            'Leave Treated as Present - effect generate in PUNCHRECORD only
                            Call Lv_PunchRecord_Update()
                            Tran_Leave = True
                            k += 1
                        ElseIf ds.Tables(0).Rows(0)("lwb").ToString = "Y" Then
                            'Leave without Balance - bal of leave cannot be calculate here... just effect generate in punchrecord only
                            Call Lv_PunchRecord_Update()
                            Tran_Leave = True
                            k += 1
                        Else
                            'NEW ONE
                            Call Lv_PunchRecord_Update()
                            If Tran_Leave = True Then
                                Label1.Text = ""
                                k += 1
                            Else
                                Label1.Text = "Record NOT Save, check Leave & Leave balance..."
                                Exit Sub
                            End If
                        End If
                    End If
                    ds.Clear()
                End If
            Next
            If k > 0 Then
                Label1.Text = "Leave Sanction Successfully..."
                Call Fill_Grid()
            Else
                Label1.Text = "Record NOT Save, check Leave & Leave balance..."
            End If
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Lv_PunchRecord_Update()
        'PUNCHRECORD update with LEAVE_CODE...
        Try
            Dim day_cnt As Double = 0
            Dim k As Integer = 0
            Dim str As String = ""
            Dim Z As Integer = 0
            Dim DT As Date
            If con.State = ConnectionState.Closed Then con.Open()

            For Z = Row_No To Row_No
                Dim f_D As Date = GV.Rows(Z).Cells(5).Text


                Dim t_D As Date = GV.Rows(Z).Cells(6).Text
                da9 = New OleDbDataAdapter("select emp_code,punchdate,isnull(schstatus,'') as schstatus,musthalf1,musthalf2 from punchrecord where punchdate between '" + f_D.ToString("dd-MMM-yyyy") + "' and '" + t_D.ToString("dd-MMM-yyyy") + "' and emp_code='" + GV.Rows(Z).Cells(1).Text + "' order by punchdate", con)
                da9.Fill(ds9, "PUNCHRECORD")
                If ds9.Tables("PUNCHRECORD").Rows.Count <= 0 Then Label1.Text = "Punchrecord Not Available..."
                da10 = New OleDbDataAdapter("select leave_code,leave_max,leave_min,pr_equ,ab_equ,lv_equ,wo_club,isnull(wo_cover,'') as wo_cover,ph_club,isnull(ph_cover,'') as ph_cover,club,club_lst,lwb from LEAVE_MST where leave_code='" + GV.Rows(Z).Cells(4).Text + "'", con)
                da10.Fill(ds10, "LEAVE_MST")
                If ds10.Tables("LEAVE_MST").Rows.Count <= 0 Then Label1.Text = "Leave_Mst Not Available..."

                If ds9.Tables("PUNCHRECORD").Rows.Count > 0 Then
                    For k = 0 To ds9.Tables("PUNCHRECORD").Rows.Count - 1
                        DT = ds9.Tables(0).Rows(k)("punchdate").ToString
                        If ds9.Tables(0).Rows(k)("schstatus").ToString = "WO" And ds10.Tables(0).Rows(0)("wo_cover").ToString = "Y" Then
                            day_cnt = day_cnt + 1
                            'str = "update PUNCHRECORD set musthalf1='" + GV.Rows(Z).Cells(4).Text + "',musthalf2='" + GV.Rows(Z).Cells(4).Text + "' where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate='" + DT.ToString("dd-MMM-yyyy") + "'"
                            str = "update PUNCHRECORD set HALF1='" + GV.Rows(Z).Cells(4).Text + "',HALF2='" + GV.Rows(Z).Cells(4).Text + "',musthalf1='" + GV.Rows(Z).Cells(4).Text + "',musthalf2='" + GV.Rows(Z).Cells(4).Text + "' where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate='" + DT.ToString("dd-MMM-yyyy") + "'"
                            cmd2 = New OleDbCommand(str, con)
                            cmd2.ExecuteNonQuery()
                        ElseIf ds9.Tables(0).Rows(k)("schstatus").ToString = "PH" And ds10.Tables(0).Rows(0)("ph_cover").ToString = "Y" Then
                            day_cnt = day_cnt + 1
                            str = "update PUNCHRECORD set HALF1='" + GV.Rows(Z).Cells(4).Text + "',HALF2='" + GV.Rows(Z).Cells(4).Text + "',musthalf1='" + GV.Rows(Z).Cells(4).Text + "',musthalf2='" + GV.Rows(Z).Cells(4).Text + "' where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate='" + DT.ToString("dd-MMM-yyyy") + "'"
                            cmd2 = New OleDbCommand(str, con)
                            cmd2.ExecuteNonQuery()
                        Else
                            If ds9.Tables(0).Rows(k)("musthalf1").ToString = "AB" Or ds9.Tables(0).Rows(k)("musthalf1").ToString = "" Then
                                If GV.Rows(Z).Cells(8).Text = 1 Or GV.Rows(Z).Cells(8).Text = 0 Then
                                    str = "update PUNCHRECORD set musthalf1='" + GV.Rows(Z).Cells(4).Text + "' where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate='" + DT.ToString("dd-MMM-yyyy") + "'"
                                    day_cnt = day_cnt + 0.5
                                    cmd2 = New OleDbCommand(str, con)
                                    cmd2.ExecuteNonQuery()
                                End If
                            End If
                            If ds9.Tables(0).Rows(k)("musthalf2").ToString = "AB" Or ds9.Tables(0).Rows(k)("musthalf2").ToString = "" Then
                                If GV.Rows(Z).Cells(8).Text = 2 Or GV.Rows(Z).Cells(8).Text = 0 Then
                                    str = "update PUNCHRECORD set musthalf2='" + GV.Rows(Z).Cells(4).Text + "' where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate='" + DT.ToString("dd-MMM-yyyy") + "'"
                                    day_cnt = day_cnt + 0.5
                                    cmd2 = New OleDbCommand(str, con)
                                    cmd2.ExecuteNonQuery()
                                End If
                            End If
                        End If
                    Next
                    'POSTED updated in lv_form here...
                    cmd4 = New OleDbCommand("update LV_FORM set POSTED='" + day_cnt.ToString + "',SANCTIONED='Y' where EMP_CODE = '" + GV.Rows(Z).Cells(1).Text + "' AND frm_no='" + GV.Rows(Z).Cells(3).Text + "'", con)
                    cmd4.ExecuteNonQuery()
                    'For Log Update in lv_form
                    Call Log_Update2(GV.Rows(Row_No).Cells(1).Text, GV.Rows(Row_No).Cells(3).Text, "Y")

                    'HIGH PRIORITY
                    If day_cnt < 0.5 Then
                        Tran_Leave = True
                        Exit Sub
                    End If
                    Dim i As Integer = 0
                    Dim j As Integer = 0
                    'Dim Str As String = ""
                    Dim Str1 As String = ""
                    'Dim Str2 As String = ""
                    'Dim POSTED = ""
                    Dim db_l1 As Double = 0
                    Dim db_l2 As Double = 0
                    Dim db_l3 As Double = 0
                    Dim db_l4 As Double = 0
                    Dim db_l5 As Double = 0
                    Dim db_l6 As Double = 0
                    Try
                        '1.) LEAVE calculation and checking leave.
                        '2.) applied leave - balance leave = current leave save in EMP_MST
                        '3.) Also cheking COMP_CODE for lb1 = bl1 , lb2 = bl2 , etc...
                        If con.State = ConnectionState.Closed Then con.Open()

                        'DA11 for Cut balance from other leave code...
                        Dim BalFrom As String = ""
                        da11 = New OleDbDataAdapter("select leave_code,bl_from from leave_mst where leave_code='" + GV.Rows(Z).Cells(4).Text + "' and bl_from is not null", con)
                        da11.Fill(ds11, "LEAVE_MST")
                        If ds11.Tables(0).Rows.Count > 0 Then
                            BalFrom = ds11.Tables("LEAVE_MST").Rows(0)("bl_from").ToString
                        End If
                        'end DA11
                        da1 = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6,comp_code from emp_mst where emp_code='" + GV.Rows(Z).Cells(1).Text + "'", con)
                        da1.Fill(ds1, "EMP_MST")

                        If ds1.Tables(0).Rows.Count > 0 Then
                            Dim bal1 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl1").ToString)
                            Dim bal2 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl2").ToString)
                            Dim bal3 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl3").ToString)
                            Dim bal4 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl4").ToString)
                            Dim bal5 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl5").ToString)
                            Dim bal6 As Double = CDbl(ds1.Tables("EMP_MST").Rows(0)("bl6").ToString)

                            str = "select comp_code,isnull(lb1,'0') as lb1,isnull(lb2,'0') as lb2,isnull(lb3,'0') as lb3,isnull(lb4,'0') as lb4,isnull(lb5,'0') as lb5,isnull(lb6,'0') as lb6,isnull(lwb1,'') as lwb1,isnull(lwb2,'') as lwb2,isnull(lwb3,'') as lwb3,isnull(lwb4,'') as lwb4,isnull(lwb5,'') as lwb5,isnull(lwb6,'') as lwb6 from comp_mst where comp_code='" + ds1.Tables("EMP_MST").Rows(0)("comp_code").ToString + "'"
                            da2 = New OleDbDataAdapter(str, con)
                            da2.Fill(ds2, "COMP_MST")
                            If ds2.Tables(0).Rows.Count > 0 Then
                                If ds2.Tables("COMP_MST").Rows(0)("lb1").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb1").ToString = BalFrom.ToString Then
                                    bal1 = CDbl(bal1) - CDbl(day_cnt)
                                    'this balance is call posted leave balance
                                    'applied are more than posted, so please upadate posted leave count in out LV_FORM table for accurate calculation
                                    db_l1 = CDbl(day_cnt)
                                ElseIf ds2.Tables("COMP_MST").Rows(0)("lb2").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb2").ToString = BalFrom.ToString Then
                                    bal2 = CDbl(bal2) - CDbl(day_cnt)
                                    db_l2 = CDbl(day_cnt)
                                ElseIf ds2.Tables("COMP_MST").Rows(0)("lb3").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb3").ToString = BalFrom.ToString Then
                                    bal3 = CDbl(bal3) - CDbl(day_cnt)
                                    db_l3 = CDbl(day_cnt)
                                ElseIf ds2.Tables("COMP_MST").Rows(0)("lb4").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb4").ToString = BalFrom.ToString Then
                                    bal4 = CDbl(bal4) - CDbl(day_cnt)
                                    db_l4 = CDbl(day_cnt)
                                ElseIf ds2.Tables("COMP_MST").Rows(0)("lb5").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb5").ToString = BalFrom.ToString Then
                                    bal5 = CDbl(bal5) - CDbl(day_cnt)
                                    db_l5 = CDbl(day_cnt)
                                ElseIf ds2.Tables("COMP_MST").Rows(0)("lb6").ToString = GV.Rows(Z).Cells(4).Text Or ds2.Tables("COMP_MST").Rows(0)("lb6").ToString = BalFrom.ToString Then
                                    bal6 = CDbl(bal6) - CDbl(day_cnt)
                                    db_l6 = CDbl(day_cnt)
                                End If
                                Str1 = "update EMP_MST set BL1='" + bal1.ToString + "',BL2='" + bal2.ToString + "',BL3='" + bal3.ToString + "',BL4='" + bal4.ToString + "',BL5='" + bal5.ToString + "',BL6='" + bal6.ToString + "' where EMP_CODE='" + GV.Rows(Z).Cells(1).Text + "'"
                            End If
                            'EMP_MST updated here with balance leave...
                            cmd = New OleDbCommand(Str1, con)
                            cmd.ExecuteNonQuery()
                            'Logic of 25th Dec. ketan sir ...handled by date_picker
                            Dim Frm_Month = CDate(GV.Rows(Z).Cells(5).Text).Month
                            Dim Frm_Year = CDate(GV.Rows(Z).Cells(5).Text).Year
                            cmd2 = New OleDbCommand("select count(emp_code) from opbal where EMP_CODE = '" + GV.Rows(Z).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'", con)
                            j = cmd2.ExecuteScalar
                            'Data Not found then j=0
                            If j = 0 Then
                                'INSERT
                                cmd3 = New OleDbCommand("INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,db_l1,db_l2,db_l3,db_l4,db_l5,db_l6) VALUES('" + GV.Rows(Z).Cells(1).Text + "','" + Frm_Month.ToString + "','" + Frm_Year.ToString + "','" + IIf(db_l1.ToString = "", "0", db_l1.ToString) + "','" + IIf(db_l2.ToString = "", "0", db_l2.ToString) + "','" + IIf(db_l3.ToString = "", "0", db_l3.ToString) + "','" + IIf(db_l4.ToString = "", "0", db_l4.ToString) + "','" + IIf(db_l5.ToString = "", "0", db_l5.ToString) + "','" + IIf(db_l6.ToString = "", "0", db_l6.ToString) + "')", con)
                                cmd3.ExecuteNonQuery()
                            Else
                                cmd3 = New OleDbCommand("update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(db_l1.ToString = "", "0", db_l1.ToString) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(db_l2.ToString = "", "0", db_l2.ToString) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(db_l3.ToString = "", "0", db_l3.ToString) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(db_l4.ToString = "", "0", db_l4.ToString) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(db_l5.ToString = "", "0", db_l5.ToString) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(db_l6.ToString = "", "0", db_l6.ToString) + "') where EMP_CODE = '" + GV.Rows(Z).Cells(1).Text + "' AND month='" + Frm_Month.ToString + "' and year='" + Frm_Year.ToString + "'", con)
                                cmd3.ExecuteNonQuery()
                            End If
                            'updated 08/05/2012
                            Tran_Leave = True
                            ' end
                        Else
                            Tran_Leave = False
                        End If
                    Catch ex As Exception
                        Tran_Leave = False
                        con.Close()
                    End Try
                    'HIGH PRIORITY
                End If
                day_cnt = 0
                ds9.Clear()
                ds10.Clear()
                ds1.Clear()
                ds2.Clear()
            Next
            con.Close()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Public Structure Leave_WoPh
        'Structure for wo or ph count
        Public Name As String
        Public Count As Double
        Public Name2 As String
        Public Count2 As Double
    End Structure

    Private Function Leave_WoPh_Logic() As Leave_WoPh
        '1.) Leave both side will cover WO logic...
        '2.) Leave both side will cover PH logic...
        Dim Wo_Count As Double = 0
        Dim Ph_Count As Double = 0
        Dim Tran_WoPh As Leave_WoPh
        If con.State = ConnectionState.Closed Then con.Open()

        Dim Z As Integer
        For Z = Row_No To Row_No
            'Check Current Leave is cover WO - PH 
            da5 = New OleDbDataAdapter("select leave_code,wo_club,wo_cover,ph_club,ph_cover from LEAVE_MST where leave_code='" + GV.Rows(Z).Cells(4).Text + "'", con)
            da5.Fill(ds5, "LEAVE_MST")
            'Count WO - PH if LEAVE can cover WO - PH
            da6 = New OleDbDataAdapter("select emp_code,punchdate,musthalf1,musthalf2,schshift,schstatus from punchrecord where emp_code='" + GV.Rows(Z).Cells(1).Text + "' and punchdate between '" + GV.Rows(Z).Cells(5).Text + "' and '" + GV.Rows(Z).Cells(6).Text + "' and (schstatus='WO' or schstatus='PH')", con)
            da6.Fill(ds6, "punchrecord")
            Dim cnt = ds6.Tables(0).Rows.Count
            If ds5.Tables(0).Rows.Count > 0 Then
                If ds6.Tables(0).Rows.Count > 0 Then
                    For i As Integer = 0 To cnt - 1
                        If ds5.Tables("LEAVE_MST").Rows(0)("wo_cover").ToString = "N" And ds6.Tables(0).Rows(i)("schstatus").ToString = "WO" Then
                            Wo_Count = Wo_Count + 1
                        End If
                        If ds5.Tables("LEAVE_MST").Rows(0)("ph_cover").ToString = "N" And ds6.Tables(0).Rows(i)("schstatus").ToString = "PH" Then
                            Ph_Count = Ph_Count + 1
                        End If
                    Next
                End If
            End If
        Next
        ds5.Clear()
        ds5.Dispose()
        da5.Dispose()
        ds6.Clear()
        ds6.Dispose()
        da6.Dispose()
        con.Close()
        Tran_WoPh.Name = "WO"
        Tran_WoPh.Count = Wo_Count
        Tran_WoPh.Name2 = "PH"
        Tran_WoPh.Count2 = Ph_Count
        Return Tran_WoPh
    End Function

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
            Dim logform As String = "tran_leave_sanction.aspx" 'Session("page").ToString
            Dim Final_O As String = "" + str.ToString + "," + str2.ToString + ",P"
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