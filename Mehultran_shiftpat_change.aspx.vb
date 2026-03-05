Imports System.Data.OleDb
Imports System.Data
Partial Class tran_shiftpat_change
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds, ds1, ds2 As New DataSet
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim cmd, cmd1 As New OleDbCommand
    Dim Rem_Mth_Sft_Cnt As Integer
    Dim Rem_Mth_Day_Cnt As Integer

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        EFFECT_DATE.SelectedDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                If Session("flg") = False Then
                    Response.Redirect("login.aspx")
                Else
                    Session("teb") = "emp_mst"
                    Session("listqry") = "emp_code,shift_pat_code"
                    Session("prkey") = "EMP_CODE"
                    Session("list") = "emp_code,shift_pat_code"
                    Session("page") = "tran_shiftpat_change.aspx"
                End If
                EMP_CODE.Focus()
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("SELECT SHIFT_PAT_CODE FROM SHIFT_PAT_MST ORDER BY SHIFT_PAT_CODE ASC", con)
                da.Fill(ds, "SHIFT_PAT_MST")
                Dim LstItm As New ListItem
                Dim c As Integer = 0
                Dim i As Integer = 0
                If ds.Tables(0).Rows.Count > 0 Then
                    'SHIFT_PAT_CODE.Items.Clear()
                    c = ds.Tables(0).Rows.Count
                    For i = 0 To c - 1
                        LstItm = New ListItem
                        LstItm.Text = ds.Tables(0).Rows(i)("SHIFT_PAT_CODE").ToString
                        LstItm.Value = ds.Tables(0).Rows(i)("SHIFT_PAT_CODE").ToString
                        SHIFT_PAT_CODE.Items.Add(LstItm)
                    Next
                End If
                da.Dispose()
                ds.Clear()
                ds.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Save1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save1.Click
        Dim i, j As Integer
        Try
            con = conn.RET_CONN
            If con.State = ConnectionState.Closed Then con.Open()
            Dim dt As Date = EFFECT_DATE.SelectedDate
            'MEHUL dynamic last day of selected month code

            If REM_DAY.Text = "" Or REM_SHIFT_CNT.Text = "" Then
                Label32.Text = "Fill Data Properly...!!"
                Exit Sub
            End If

            Dim LastDay As Integer = CInt(DateSerial(dt.Year, dt.Month + 1, 0).Day) ' - dt.Day + 1
            Dim NewDt As String = LastDay.ToString + "/" + dt.Month.ToString + "/" + dt.Year.ToString
            Dim Ndt As Date = NewDt.ToString
            'before update Log
            Call Log_before_Update(EMP_CODE.Text)
            '
            cmd = New OleDbCommand("update emp_mst set shift_pat_code='" + SHIFT_PAT_CODE.SelectedItem.Value + "',remsft_cnt='" + Rem_Mth_Sft_Cnt.ToString + "',rem_day='" + Rem_Mth_Day_Cnt.ToString + "' where emp_code='" + EMP_CODE.Text + "'", con)
            i = cmd.ExecuteNonQuery()
            cmd1 = New OleDbCommand("update PUNCHRECORD set SCHSFT=upper('" + SHIFT_PAT_CODE.SelectedItem.Value + "'),SHIFT_CODE=upper('" + SHIFT_PAT_CODE.SelectedItem.Value + "'),SCHSHIFT='" + SHIFT_PAT_CODE.SelectedItem.Value + "',MANENT='Y' where emp_code='" + EMP_CODE.Text + "' and punchdate between '" + dt.ToString("dd-MMM-yyyy") + "' and '" + Ndt.ToString("dd-MMM-yyyy") + "'", con)
            j = cmd1.ExecuteNonQuery()
            cmd = New OleDbCommand("update mthsum set shiftpatcode='" + SHIFT_PAT_CODE.SelectedItem.Value + "',remsftcnt='" + Rem_Mth_Sft_Cnt.ToString + "',remday='" + Rem_Mth_Day_Cnt.ToString + "' where emp_code='" + EMP_CODE.Text + "' and month='" + dt.Month.ToString + "' and year='" + dt.Year.ToString + "'", con)
            cmd.ExecuteNonQuery()

            ''''''''''''''''
            LastDay = LastDay - dt.Day ' + 1
            Dim val, qry As String
            For i = 0 To LastDay '- 1
                val = GridView1.Rows(1).Cells(i).Text
                If val = "WO" Or val = "PH" Or val = "RH" Then
                    qry = "update punchrecord set schstatus='" + val.ToString + "',schstat='" + val.ToString + "',shift_code='',schshift='',schsft='' where punchdate='" + dt.AddDays(i).ToString("dd-MMM-yyyy") + "' and emp_code='" + EMP_CODE.Text + "'"
                Else
                    qry = "update punchrecord set shift_code='" + val.ToString + "',schshift='" + val.ToString + "',schsft='" + val.ToString + "',schstatus='',schstat='',manent='Y' where punchdate='" + dt.AddDays(i).ToString("dd-MMM-yyyy") + "' and emp_code='" + EMP_CODE.Text + "'"
                End If
                cmd = New OleDbCommand(qry, con)
                cmd.ExecuteNonQuery()
            Next i
            '''''''''''''''''''''''''''
            'before after Log
            Call Log_after_Update(EMP_CODE.Text)
            '
            If i > 0 Then
                Call Clear()
                Label32.Text = "Record Save Successfully..."
                'EMP_CODE.Text = ""
            Else
                Label32.Text = "Problem in Save..."
            End If
            cmd.Dispose()
            cmd1.Dispose()

            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Find1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Find1.Click
        Try
            'MEHUL START
            Dim c As Integer = 0
            Dim i As Integer = 0
            Call Clear()
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            da1 = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME,SHIFT_PAT_CODE FROM EMP_MST where EMP_CODE='" + EMP_CODE.Text + "'", con)
            da1.Fill(ds1, "SHIFT_PAT_MST")
            If ds1.Tables(0).Rows.Count > 0 Then
                OLD_SHIFT_PAT_CODE.Text = ds1.Tables("SHIFT_PAT_MST").Rows(0)("SHIFT_PAT_CODE").ToString
                EMP_NAME.Text = ds1.Tables("SHIFT_PAT_MST").Rows(0)("EMP_NAME").ToString
            Else
                Label32.Text = "No Data Found...!!"
                Exit Sub
            End If
            da1.Dispose()
            ds1.Clear()
            ds1.Dispose()

            ''''''''''''''''
            Dim Ds_SftPat As New DataSet
            Dim Ds_EmpMst As New DataSet
            Dim Da_EmpMst As New OleDbDataAdapter
            Dim Da_SftPat As New OleDbDataAdapter
            Dim RemSftCnt As New Integer
            Dim Weekly_Shift As New Boolean
            'Dim SHIFT(10) As Integer
            Dim Dur(10) As Integer
            'Dim T_DUR As Integer = 0
            Dim Dur_Cnt As Integer = 0

            Da_EmpMst = New OleDbDataAdapter("select emp_code,off1,off2 from EMP_MST where emp_code='" + EMP_CODE.Text + "'", con)
            Da_EmpMst.Fill(Ds_EmpMst, "EMP_MST")
            Da_SftPat = New OleDbDataAdapter("select * from shift_pat_mst where shift_pat_code='" + SHIFT_PAT_CODE.SelectedValue + "' order by shift_pat_code", con)
            Da_SftPat.Fill(Ds_SftPat, "SHIFT_PAT_MST")

            For i = 1 To 10
                If Ds_SftPat.Tables(0).Rows(0)("SHIFT_CODE_" + i.ToString).ToString <> "" Then
                    REMSFTCNT = REMSFTCNT + 1
                End If
            Next

            For i = 1 To 10
                If Ds_SftPat.Tables(0).Rows(0)("DUR" + i.ToString).ToString <> "" Then
                    DUR(DUR_CNT) = CInt(Ds_SftPat.Tables(0).Rows(0)("DUR" + i.ToString).ToString)
                    DUR_CNT = DUR_CNT + 1
                End If
            Next

            Dim dt As Date = EFFECT_DATE.SelectedDate
            Dim LastDay As Integer = CInt(DateSerial(dt.Year, dt.Month + 1, 0).Day) ' - dt.Day + 1
            Dim NewDt As String = LastDay.ToString + "/" + dt.Month.ToString + "/" + dt.Year.ToString
            Dim Ndt As Date = NewDt.ToString

            '''''''''mmmmmmmmmmmmmmm
            Dim Day_Cnt As Integer = 0
            Dim Temp_RemSftCnt As Integer = CInt(IIf(REM_SHIFT_CNT.Text = "", 0, REM_SHIFT_CNT.Text))
            Dim Temp_Weekly_Sft As Boolean
            Dim Total_Sft_Day As Integer = 0
            Dim X As Integer = 0

            For i = 0 To DUR_CNT - 1
                TOTAL_SFT_DAY = TOTAL_SFT_DAY + DUR(i)
            Next
            Dim TEMP_DUR As Integer
            Dim TEMP_SHIFT As String
            Try
                TEMP_DUR = IIf(REM_DAY.Text = "", CInt(Ds_SftPat.Tables(0).Rows(0)("DUR" + Temp_RemSftCnt.ToString)), CInt(REM_DAY.Text))
            Catch ex2 As Exception
                Label32.Text = "Fill Proper Data...!!"
            End Try
            TEMP_SHIFT = Ds_SftPat.Tables(0).Rows(0)("SHIFT_CODE_" + Temp_RemSftCnt.ToString)
            Temp_Weekly_Sft = IIf(Ds_SftPat.Tables(0).Rows(0)("WEEKLY_SHIFT").ToString = "Y", True, False)
            ''''''''''mmmmmmmmmmmmmmmmmmm
            da2 = New OleDbDataAdapter("select to_char(punchdate,'dd-Mon') as punchdate,shift_code,schstatus from PUNCHRECORD where punchdate between '" + dt.ToString("dd-MMM-yyyy") + "' and '" + Ndt.ToString("dd-MMM-yyyy") + "' and emp_code='" + EMP_CODE.Text + "' order by punchdate", con)
            da2.Fill(ds2, "PUNCHRECORD")
            Dim DtTbl As New DataTable()
            DtTbl = New DataTable()
            Dim DrRow As DataRow = DtTbl.NewRow()
            DtTbl.Rows.Add(DrRow)
            Dim DrRow2 As DataRow = DtTbl.NewRow()
            DtTbl.Rows.Add(DrRow2)
            Dim dt2 As Date = EFFECT_DATE.SelectedDate
            If ds2.Tables(0).Rows.Count > 0 Then
                c = ds2.Tables(0).Rows.Count
                For i = 0 To c - 1
                    DtTbl.Columns.Add(ds2.Tables(0).Rows(i)("punchdate").ToString)
                    DtTbl.Rows.Item(0)(i) = IIf(ds2.Tables(0).Rows(i)("shift_code").ToString = "", ds2.Tables(0).Rows(i)("schstatus").ToString, ds2.Tables(0).Rows(i)("shift_code").ToString)
                Next
            End If
            GridView1.DataSource = DtTbl
            GridView1.DataBind()
            '''''''''''''''''
            Dim tmp As Date = EFFECT_DATE.SelectedDate
            LastDay = LastDay - dt.Day + 1
            Dim l As Integer = 0

            Do While Temp_RemSftCnt <= RemSftCnt And Day_Cnt < LastDay
                If Day_Cnt < LastDay Then
                    Dim J As Integer = 0
                    If Temp_Weekly_Sft = True Then
                        Do While (J < TEMP_DUR And Day_Cnt < LastDay)
                            'If GridView1.Rows(0).Cells(DAY_CNT).Text.ToString.ToUpper = Ds_EmpMst.Tables("EMP_MST").Rows(0)("OFF1").ToString Or GridView1.Rows(0).Cells(DAY_CNT).Text.ToString.ToUpper = Ds_EmpMst.Tables("EMP_MST").Rows(0)("OFF2").ToString Then
                            tmp = tmp.AddDays(l)
                            Dim tmp2 As String = Mid(tmp.DayOfWeek.ToString.ToUpper, 1, 3)
                            l += 1
                            If tmp2 = Ds_EmpMst.Tables("EMP_MST").Rows(0)("OFF1").ToString Or tmp2 = Ds_EmpMst.Tables("EMP_MST").Rows(0)("OFF2").ToString Then
                                GridView1.Rows(1).Cells(Day_Cnt).Text = "WO"
                                Day_Cnt = Day_Cnt + 1
                                TEMP_DUR = TEMP_DUR + 1
                            Else
                                GridView1.Rows(1).Cells(Day_Cnt).Text = TEMP_SHIFT
                                Day_Cnt = Day_Cnt + 1
                            End If
                            J = J + 1
                        Loop
                    Else
                        Do While (J < TEMP_DUR And Day_Cnt < LastDay)
                            If X Mod Total_Sft_Day = CInt(REM_DAY.Text) Then
                                GridView1.Rows(1).Cells(Day_Cnt).Text = "WO"
                                Day_Cnt = Day_Cnt + 1
                                TEMP_DUR = TEMP_DUR + 1
                            Else
                                GridView1.Rows(1).Cells(Day_Cnt).Text = TEMP_SHIFT
                                Day_Cnt = Day_Cnt + 1
                            End If
                            J = J + 1
                            X = X + 1
                        Loop
                    End If
                    Rem_Mth_Sft_Cnt = Temp_RemSftCnt
                    Rem_Mth_Day_Cnt = TEMP_DUR - J
                End If

                If Temp_RemSftCnt < RemSftCnt Then
                    Temp_RemSftCnt = Temp_RemSftCnt + 1
                Else
                    Temp_RemSftCnt = 1
                End If
                TEMP_DUR = CInt(Ds_SftPat.Tables(0).Rows(0)("DUR" + Temp_RemSftCnt.ToString))
                TEMP_SHIFT = Ds_SftPat.Tables(0).Rows(0)("SHIFT_CODE_" + Temp_RemSftCnt.ToString)
            Loop

            'Dim DtTbl As New DataTable()
            'DtTbl = New DataTable()
            'DtTbl.Columns.Add(Date.Now.Month.ToString)
            'DtTbl.Columns.Add(Date.Now.Year.ToString)
            'DtTbl.Columns.Add(Date.Now.Day.ToString)

            'Dim DrRow As DataRow = DtTbl.NewRow()
            'DrRow(Date.Now.Month.ToString) = "mmmmmmmmm"
            'DrRow(Date.Now.Year.ToString) = "hhhhhhhhhhhhhhh"
            'DrRow(Date.Now.Day.ToString) = "pppppppppp"
            'DtTbl.Rows.Add(DrRow)

            'GridView1.DataSource = DtTbl
            'GridView1.DataBind()
            ''''''''''''''''''''''''
            da2.Dispose()
            ds2.Clear()
            ds2.Dispose()
            con.Close()
            con.Dispose()
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Clear()
        EMP_NAME.Text = ""
        'SHIFT_PAT_CODE.Items.Clear()
        'EFFECT_DATE.SelectedDate = Now.Date.ToString
        'OLD_SHIFT_PAT_CODE.Text = ""
        'REM_SHIFT_CNT.Text = ""
        'REM_DAY.Text = ""
        Label32.Text = ""
    End Sub

    Private Sub Log_before_Update(ByVal str As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            'For Log purpose
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE = '" + str.ToString + "'"
            Da_Log = New OleDbDataAdapter(Log_query, con)
            Da_Log.Fill(Ds_Log)
            Log_query = ""
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("OLDVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_after_Update(ByVal str As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            Session("KEYFIELD") = Session("listqry").ToString
            'For Log purpose
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE = '" + str.ToString + "'"
            Da_Log = New OleDbDataAdapter(Log_query, con)
            Da_Log.Fill(Ds_Log)
            Log_query = ""
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("NEWVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
            Call Log_Update()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_Update()
        Try
            Dim l As Integer = 0
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString

            Dim Ary_O As Array
            Dim Ary_K As Array = Session("KEYFIELD").split(","c)
            Dim Final_O As String = ""
            Dim Final_N As String = ""
            Dim Final_K As String = ""
            Dim Ary_len = Ary_K.Length
            Session("LOGACTION") = "edit"
            Dim Ary_N As Array
            Ary_N = Session("NEWVALUE").split(","c)
            Ary_O = Session("OLDVALUE").split(","c)
            For l = 0 To Ary_len - 1
                If Ary_O(l) <> Ary_N(l) Or UCase(Ary_K(l)) = Session("prkey").ToString.ToUpper Then
                    Final_O = Final_O + Ary_O(l) + ","
                    Final_K = Final_K + Ary_K(l) + ","
                    Final_N = Final_N + Ary_N(l) + ","
                End If
            Next
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

End Class