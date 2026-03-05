Imports System.Data.OleDb
Imports System.Data

Partial Class tran_shiftpat_change
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim dt, dt1, dt2 As New DataTable
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim cmd As New OleDbCommand
    Dim i, j As Integer
    Public Shared Rem_Mth_Sft, Rem_Mth_Day As Integer

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim FirstDay As DateTime = New DateTime(Now.Date.Year.ToString, Now.Date.Month.ToString, "1")
        EFFECT_DATE.SelectedDate = FirstDay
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

                    EMP_CODE.Focus()
                    con = conn.RET_CONN()
                    If con.State = ConnectionState.Closed Then con.Open()
                    da = New OleDbDataAdapter("SELECT SHIFT_PAT_CODE FROM SHIFT_PAT_MST ORDER BY SHIFT_PAT_CODE ASC", con)
                    da.Fill(dt)
                    Dim LstItm As New ListItem
                    Dim c As Integer = 0
                    Dim i As Integer = 0
                    If dt.Rows.Count > 0 Then
                        'SHIFT_PAT_CODE.Items.Clear()
                        For i = 0 To dt.Rows.Count - 1
                            LstItm = New ListItem
                            LstItm.Text = dt.Rows(i)("SHIFT_PAT_CODE").ToString
                            LstItm.Value = dt.Rows(i)("SHIFT_PAT_CODE").ToString
                            SHIFT_PAT_CODE.Items.Add(LstItm)
                        Next
                    End If
                    da.Dispose()
                    dt.Clear()
                    dt.Dispose()
                End If
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Save1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save1.Click
        Try
            Dim val As String = " ", val2 As String = " "
            Dim Date1 As Date = EFFECT_DATE.SelectedDate

            If GridView1.Rows.Count <= 0 Then
                Label32.Text = "Grid not Available...!!"
                Exit Sub
            End If
            con = conn.RET_CONN
            If con.State = ConnectionState.Closed Then con.Open()

            'MEHUL dynamic last day of selected month code
            If REM_DAY.Text = "" Or REM_SHIFT_CNT.Text = "" Then
                Label32.Text = "Fill Data Properly...!!"
                Exit Sub
            End If

            Dim LastDay As Integer = CInt(DateSerial(Date1.Year, Date1.Month + 1, 0).Day) ' - dt.Day + 1
            'before update Log
            Call Log_before_Update(EMP_CODE.Text)
            '
            cmd = New OleDbCommand("update emp_mst set shift_pat_code='" + SHIFT_PAT_CODE.SelectedItem.Value + "',remsft_cnt='" + Rem_Mth_Sft.ToString + "',rem_day='" + Rem_Mth_Day.ToString + "' where emp_code='" + EMP_CODE.Text + "'", con)
            i = cmd.ExecuteNonQuery()
            cmd = New OleDbCommand("update mthsum set shiftpatcode='" + SHIFT_PAT_CODE.SelectedItem.Value + "',remsftcnt='" + Rem_Mth_Sft.ToString + "',remday='" + Rem_Mth_Day.ToString + "' where emp_code='" + EMP_CODE.Text + "' and month='" + Date1.Month.ToString + "' and year='" + Date1.Year.ToString + "'", con)
            j = cmd.ExecuteNonQuery()

            ''''''''''''''''
            LastDay = LastDay - Date1.Day ' + 1

            For i = 0 To LastDay '- 1
                val = GridView1.Rows(1).Cells(i).Text
                val2 = GridView1.Rows(2).Cells(i).Text
                cmd = New OleDbCommand("update punchrecord set shift_code='" + val.ToString + "',schshift='" + val.ToString + "',schsft='" + val.ToString + "',schstatus='" + val2.ToString + "',schstat='" + val2.ToString + "',manent=null where punchdate='" + Date1.AddDays(i).ToString("dd-MMM-yyyy") + "' and emp_code='" + EMP_CODE.Text + "'", con)
                cmd.ExecuteNonQuery()
            Next i
            '''''''''''''''''''''''''''
            'before after Log
            Call Log_after_Update(EMP_CODE.Text)
            '
            If i > 0 And j > 0 Then
                Call Clear()
                Label32.Text = "Record Save Successfully..."
                'EMP_CODE.Text = ""
            Else
                Label32.Text = "Problem in Save..."
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Find1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Find1.Click
        Try
            Dim SCHDATE As Date = EFFECT_DATE.SelectedDate
            Dim CNTDATE As Date = SCHDATE
            Dim CNT As Integer = 1, REMDAY As Integer = 0
            Dim MDUR As Integer = 0, ADDSFTCNT As Integer = 0
            Dim MSHIFT As String = "", MADDWO As String = "", SECSATOFF As Char = ""
            Dim MWEEKLY_SHIFT As Char = "", OFF1 As String = "", OFF2 As String = ""
            Dim MWOCNT As Integer = 0, REM_SFTCNT As Integer = 0
            Dim TEMPSHIFT As String = "", TEMPSTATUS As String = ""
            Dim MTHDAYS As Integer = CInt(DateSerial(SCHDATE.Year, SCHDATE.Month + 1, 0).Day)
            Dim ENDDATE As DateTime = New DateTime(SCHDATE.Year.ToString, SCHDATE.Month.ToString, MTHDAYS.ToString)
            Dim SSCNT, SSCNTNXT, SSDATEC2, SSDATEC4 As DateTime, SATCNT As Integer
            Dim Dt_SftPat, Dt_EmpMst, Dt_Holiday As New DataTable
            Dim Da_SftPat, Da_EmpMst, Da_Holiday As New OleDbDataAdapter
            Dim Dates As DateTime() = New DateTime(10) {}
            '
            'MEHUL START
            If REM_SHIFT_CNT.Text = "" Then
                REM_SHIFT_CNT.Text = "1"
                REM_SFTCNT = 1
            Else
                REM_SFTCNT = REM_SHIFT_CNT.Text
            End If
            If REM_DAY.Text = "" Then
                REM_DAY.Text = "0"
                REMDAY = 0
            Else
                REMDAY = REM_DAY.Text
            End If
            Call Clear()
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'Mehul...select Employee name & old shift_pat_code.
            da1 = New OleDbDataAdapter("SELECT EMP_CODE,isnull(EMP_NAME,'') as EMP_NAME,isnull(SHIFT_PAT_CODE,'') as SHIFT_PAT_CODE FROM EMP_MST where EMP_CODE='" + EMP_CODE.Text + "'", con)
            da1.Fill(dt1)
            If dt1.Rows.Count > 0 Then
                OLD_SHIFT_PAT_CODE.Text = dt1.Rows(0)("SHIFT_PAT_CODE").ToString
                EMP_NAME.Text = dt1.Rows(0)("EMP_NAME").ToString
            Else
                Label32.Text = "No Data Found...!!"
                Exit Sub
            End If
            da1.Dispose()
            dt1.Clear()
            dt1.Dispose()

            'Mehul...select punchrecord and display in grid.
            da2 = New OleDbDataAdapter("select REPLACE(CONVERT(char(6), punchdate, 106), ' ', '-') as punchdate,shift_code,schstatus from PUNCHRECORD where punchdate between '" + SCHDATE.ToString("dd-MMM-yyyy") + "' and '" + ENDDATE.ToString("dd-MMM-yyyy") + "' and emp_code='" + EMP_CODE.Text + "' order by punchdate", con)
            da2.Fill(dt2)

            Dim DtTbl As New DataTable()
            DtTbl = New DataTable()
            Dim DrRow As DataRow = DtTbl.NewRow()
            DtTbl.Rows.Add(DrRow)
            Dim DrRow2 As DataRow = DtTbl.NewRow()
            DtTbl.Rows.Add(DrRow2)
            Dim DrRow3 As DataRow = DtTbl.NewRow()
            DtTbl.Rows.Add(DrRow3)
            If dt2.Rows.Count > 0 Then
                For i = 0 To dt2.Rows.Count - 1
                    DtTbl.Columns.Add(dt2.Rows(i)("punchdate").ToString)
                    DtTbl.Rows.Item(0)(i) = IIf(dt2.Rows(i)("shift_code").ToString = "", dt2.Rows(i)("schstatus").ToString, dt2.Rows(i)("shift_code").ToString)
                Next
            Else
                Label32.Text = "Schedule not Generated...!!"
                Exit Sub
            End If
            GridView1.DataSource = DtTbl
            GridView1.DataBind()

            'Mehu...Taking Emp_Mst off1,off2, second saturday off
            Da_EmpMst = New OleDbDataAdapter("select emp_code,off1,off2,sec_sat_off,comp_code,ctg_code from EMP_MST where emp_code='" + EMP_CODE.Text + "'", con)
            Da_EmpMst.Fill(Dt_EmpMst)
            SECSATOFF = Convert.ToString(Dt_EmpMst.Rows(0)("sec_sat_off"))
            OFF1 = Convert.ToString(Dt_EmpMst.Rows(0)("off1"))
            OFF2 = Convert.ToString(Dt_EmpMst.Rows(0)("off2"))

            'Meh,.,.For Holiday Status.
            Da_Holiday = New OleDbDataAdapter("select holi_date,comp_code,ctg_code from HOLIDAY_MST where ctg_code='" + Convert.ToString(Dt_EmpMst.Rows(0)("ctg_code")) + "' and comp_code='" + Convert.ToString(Dt_EmpMst.Rows(0)("comp_code")) + "' " + _
                                              "and holi_date between '" + SCHDATE.ToString("dd-MMM-yyyy") + "' and '" + ENDDATE.ToString("dd-MMM-yyyy") + "' ", con)
            Da_Holiday.Fill(Dt_Holiday)
            For j = 0 To Dt_Holiday.Rows.Count - 1
                Dates(j) = Convert.ToDateTime(Dt_Holiday.Rows(j)("holi_date"))
            Next

            'Mehu... Taking Shift Pattern Master values.
            Da_SftPat = New OleDbDataAdapter("select * from shift_pat_mst where shift_pat_code='" + SHIFT_PAT_CODE.SelectedValue + "' order by shift_pat_code", con)
            Da_SftPat.Fill(Dt_SftPat)
            'Second SAT days count...
            SSCNT = SCHDATE
            SSCNTNXT = DateAdd(DateInterval.Month, 1, SSCNT)
            SATCNT = 0
            Do While SSCNT <= SSCNTNXT
                If Mid(SSCNT.DayOfWeek.ToString.ToUpper, 1, 3) = "SAT" Then
                    SATCNT = SATCNT + 1
                    If SATCNT = 2 Then
                        SSDATEC2 = SSCNT
                    ElseIf SATCNT = 4 Then
                        SSDATEC4 = SSCNT
                        Exit Do
                    End If
                End If
                SSCNT = SSCNT.AddDays(1)
            Loop
            'End Second SAT

            'Mehul...Weekly Shift
            MWEEKLY_SHIFT = Convert.ToString(Dt_SftPat.Rows(0)("WEEKLY_SHIFT"))

            For i = 0 To MTHDAYS - 1
                If i < MTHDAYS Then
                    'Mehul..Fetch remeaing shift, duration, weekoff.
                    If REM_SFTCNT = 1 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_1"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR1"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO1"))
                    ElseIf REM_SFTCNT = 2 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_2"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR2"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO2"))
                    ElseIf REM_SFTCNT = 3 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_3"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR3"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO3"))
                    ElseIf REM_SFTCNT = 4 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_4"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR4"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO4"))
                    ElseIf REM_SFTCNT = 5 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_5"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR5"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO5"))
                    ElseIf REM_SFTCNT = 6 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_6"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR6"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO6"))
                    ElseIf REM_SFTCNT = 7 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_7"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR7"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO7"))
                    ElseIf REM_SFTCNT = 8 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_8"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR8"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO8"))
                    ElseIf REM_SFTCNT = 9 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_9"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR9"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO9"))
                    ElseIf REM_SFTCNT = 10 Then
                        MSHIFT = Convert.ToString(Dt_SftPat.Rows(0)("SHIFT_CODE_10"))
                        MDUR = Convert.ToString(Dt_SftPat.Rows(0)("DUR10"))
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO10"))
                    End If

                    If MSHIFT = "" Then
                        MSHIFT = Dt_SftPat.Rows(0)("SHIFT_CODE_1").ToString
                        MDUR = CInt(Dt_SftPat.Rows(0)("DUR1").ToString)
                        MADDWO = Convert.ToString(Dt_SftPat.Rows(0)("WO1"))
                        REM_SFTCNT = 1
                    End If
                    If REMDAY > 0 Then
                        MDUR = REMDAY
                        REMDAY = 0
                    End If
                    CNT = 1
                    MWOCNT = 0

                    'Daywise weekly Loop
                    Do While (CNT <= MDUR And i < MTHDAYS)
                        TEMPSHIFT = MSHIFT
                        TEMPSTATUS = ""
                        If MWEEKLY_SHIFT = "Y" Then
                            'Mehul.. Second Saturday off logic
                            If Mid(CNTDATE.DayOfWeek.ToString.ToUpper, 1, 3) = "SAT" And SECSATOFF = "Y" Then
                                If CNTDATE = SSDATEC2 Or CNTDATE = SSDATEC4 Then
                                    'SKIPDATE  = 'Y' 
                                    TEMPSTATUS = "WO"
                                End If
                            End If
                            If Mid(CNTDATE.DayOfWeek.ToString.ToUpper, 1, 3) = OFF1 Or Mid(CNTDATE.DayOfWeek.ToString.ToUpper, 1, 3) = OFF2 Then
                                'SKIPDATE  = 'Y'
                                TEMPSTATUS = "WO"
                                MWOCNT = MWOCNT + 1
                                If CNT > 1 Then
                                    CNT = MDUR + 1
                                End If
                                If MWOCNT = 2 Then
                                    CNT = MDUR + 1
                                End If
                                'FIRSTSCH  = 'N'
                            End If
                        Else
                            If CNT = MDUR And MADDWO = "Y" Then
                                TEMPSTATUS = "WO"
                                'MPHWO = "Y"
                                MADDWO = "N"
                            End If
                        End If
                        ''
                        For j = 0 To Dates.Length - 1
                            If Dates(j) = CNTDATE Then
                                TEMPSTATUS = "PH"
                                Exit For
                            End If
                        Next
                        'Final Stamp
                        If (TEMPSHIFT <> "" Or TEMPSTATUS <> "") And CNTDATE >= SCHDATE Then ' NOT NULL CHECK
                            GridView1.Rows(1).Cells(i).Text = TEMPSHIFT
                            GridView1.Rows(2).Cells(i).Text = TEMPSTATUS
                        End If
                        i = i + 1
                        If i > MTHDAYS Then
                            If MDUR - CNT = 0 Then
                                ADDSFTCNT = 1
                            Else
                                ADDSFTCNT = 0
                            End If
                        End If
                        'Mehul..Date increment after update in database
                        CNTDATE = CNTDATE.AddDays(1)
                        TEMPSHIFT = ""
                        TEMPSTATUS = ""
                        ''Me..Final count for update in MTHSUM table.
                        'Rem_Mth_Sft = REM_SFTCNT + ADDSFTCNT
                        'Me..Final of Remaining Days Count update in MTHSUM table.
                        Rem_Mth_Day = MDUR - CNT
                        'Mehul..Weekly count increment
                        CNT = CNT + 1
                    Loop
                    'To handle grid
                    If CNT > MDUR Then
                        i = i - 1
                    End If
                    'Mehul..Remaining shift count increment
                    REM_SFTCNT = REM_SFTCNT + 1
                    'Me..Final of Remaining Shift Count update in MTHSUM table.
                    Rem_Mth_Sft = REM_SFTCNT + ADDSFTCNT
                End If
            Next
            da2.Dispose()
            dt2.Clear()
            dt2.Dispose()
            con.Close()
            con.Dispose()
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Clear()
        EMP_NAME.Text = ""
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

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
      
        Try

            Dim cmd As New OleDbCommand
            Dim ds As DataSet

            con = conn.RET_CONN
            If con.State <> ConnectionState.Open Then con.Open()

            Dim mth As Integer = CInt(Convert.ToDateTime(EFFECT_DATE.SelectedDate).Month.ToString())
            Dim yr As Integer = CInt(Convert.ToDateTime(EFFECT_DATE.SelectedDate).Year.ToString())
            Dim DT As Integer = CInt(Convert.ToDateTime(EFFECT_DATE.SelectedDate).Day.ToString())

            If mth = 1 Then
                mth = 12
                yr = yr - 1
            Else
                mth = mth - 1
            End If

            If con.State <> ConnectionState.Open Then con.Open()

            cmd.Connection = con

            Dim da As New OleDbDataAdapter("select TOP 1 EMP_CODE, YEAR, MONTH, SHIFTPATCODE , REMDAY , REMSFTCNT  from MTHSUM WHERE YEAR=" + yr.ToString() + " AND MONTH=" + mth.ToString() + " AND SHIFTPATCODE = '" + SHIFT_PAT_CODE.SelectedValue + "' AND EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE LEAVE_DATE > GETDATE()) ", con)
            ds = New DataSet
            da.Fill(ds)

            Dim rsc As String = 0
            Dim rd As String = 0
            If ds.Tables(0).Rows.Count > 0 Then
                'Response.Write("<script>alert('OLD dATA FOUND');</script>")
                rsc = ds.Tables(0).Rows(0)("REMSFTCNT").ToString()
                rd = ds.Tables(0).Rows(0)("REMDAY").ToString()
            Else
                'Response.Write("<script>alert('OLD dATA NOT FOUND');</script>")
                rsc = 0
                rd = 0
            End If
           
            cmd.CommandText = "UPDATE EMP_MST SET SHIFT_PAT_CODE='" + SHIFT_PAT_CODE.SelectedValue + "' WHERE EMP_CODE='" + EMP_CODE.Text.Trim() + "'"
            cmd.ExecuteNonQuery()

            cmd.CommandText = "UPDATE MTHSUM SET REMSFTCNT='" + rsc + "',REMDAY='" + rd + "', SHIFTPATCODE='" + SHIFT_PAT_CODE.SelectedValue + "' WHERE EMP_CODE='" + EMP_CODE.Text.Trim() + "' AND YEAR=" + yr.ToString() + " AND MONTH=" + mth.ToString() + " "
            cmd.ExecuteNonQuery()

            cmd.CommandText = "EXEC GEN_SCHEDULE_WITH_DATE  '" + EMP_CODE.Text.Trim + "'," + Convert.ToDateTime(EFFECT_DATE.SelectedDate).Year.ToString() + "," + Convert.ToDateTime(EFFECT_DATE.SelectedDate).Month.ToString() + ",'Y', " + Convert.ToDateTime(EFFECT_DATE.SelectedDate).Day.ToString() + " "
            cmd.ExecuteNonQuery()


            Response.Write("<script>alert('Shift patten has been changed');</script>")

            '---start---update log---
            Try
                Dim logdate As Date = Now.Date
                Dim logtime As String = Now.ToShortTimeString
                Dim loguser As String = Session("uid").ToString
                Dim logform As String = Session("page").ToString
                Dim cmd_log As New OleDbCommand
                cmd_log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','EDIT','SHIFT_PAT_CODE FOR EMP_CODE:" + EMP_CODE.Text + "','" + OLD_SHIFT_PAT_CODE.Text + "','" + SHIFT_PAT_CODE.SelectedValue + "')", con)
                cmd_log.ExecuteNonQuery()
                cmd_log.Dispose()
            Catch ex As Exception
            End Try
            '---end---update log---


            cmd.Dispose()
        Catch ex As Exception

            Response.Write("<script>alert('Error while update shift patten : " + ex.Message() + "')</script>")
        End Try
    End Sub
End Class