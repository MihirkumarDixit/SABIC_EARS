Imports System.Text
Imports System.Data.OleDb
Imports System.Data

Partial Class tran_ot_authrization
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds As New DataSet
    Dim da As OleDbDataAdapter
    Dim cmd As New OleDbCommand

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        'Response.Redirect("Menu.aspx")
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

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        FRMDATE.SelectedDate = Now.Date.ToString
        TODATE.SelectedDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "punchrecord"
                Session("listqry") = "emp_code,punchdate,overtime,otreason,overtimeauthdt,otauth"
                Session("prkey") = "EMP_CODE"
                Session("list") = "emp_code,punchdate,overtime,otreason,overtimeauthdt,otauth"
                Session("page") = "tran_ot_authrization.aspx"
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub GV_Fill()
        'mehul
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()

        If Session("utype") = "S" Then
            da = New OleDbDataAdapter("SELECT EMP_CODE,PUNCH1,case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end punch2,convert(char,PUNCHDATE,106) as PUNCHDATE,OVERSTAY,OVERTIME,OTREASON FROM PUNCHRECORD WHERE PUNCHDATE between '" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND '" + TODATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND EMP_CODE = '" + EMP_CODE.Text + "' AND (overstay IS NOT NULL or overstay<>'')", con)
        ElseIf Session("utype") = "D" Then
            da = New OleDbDataAdapter("SELECT EMP_CODE,PUNCH1,case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end punch2,convert(char,PUNCHDATE,106) as PUNCHDATE,OVERSTAY,OVERTIME,OTREASON FROM PUNCHRECORD WHERE PUNCHDATE between '" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND '" + TODATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND EMP_CODE = '" + EMP_CODE.Text + "' AND (overstay IS NOT NULL or overstay<>'') AND EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE officer1 = '" + Session("USER_NAME") + "' or officer2='" + Session("USER_NAME") + "'  ) ", con)
        End If

        ' da = New OleDbDataAdapter("SELECT EMP_CODE,PUNCH1,case when punch6<>'' then punch6 when punch5<>'' AND punch6 is null then punch5 when punch4<>'' AND punch5='' then punch4 when punch3<>'' AND punch4='' then punch3 when punch2<>'' AND punch3='' then punch2 end punch2,convert(char,PUNCHDATE,106) as PUNCHDATE,OVERSTAY,OVERTIME,OTREASON FROM PUNCHRECORD WHERE PUNCHDATE between '" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND '" + TODATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND EMP_CODE = '" + EMP_CODE.Text + "' AND (overstay IS NOT NULL or overstay<>'')", con)

        da.Fill(ds, "PUNCHRECORD")
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            Label1.Text = ""
        Else
            GV.DataSource = Nothing
            Label1.Text = "No Record Found"
        End If
        GV.DataBind()
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'end mehul
    End Sub

    Protected Sub Find1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Find1.Click
        Try
            MultiView1.ActiveViewIndex = 0
            Call GV_Fill()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub EMP_CODE_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_CODE.TextChanged
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            EMP_NAME.Text = ""

            da = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST where EMP_CODE ='" + EMP_CODE.Text + "'", con)
            da.Fill(ds, "EMP_MST")
            If ds.Tables(0).Rows.Count > 0 Then
                EMP_NAME.Text = ds.Tables("EMP_MST").Rows(0)("EMP_NAME").ToString
                Label1.Text = ""
            Else
                EMP_NAME.Text = ""
                Label1.Text = "No Record Found"
            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Save1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save1.Click
        'MEHUL RUN
        Dim i As Integer = 0
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            Dim dt As Date = Now.Date
            For Each row As GridViewRow In GV.Rows
                Dim cb As CheckBox = row.FindControl("chkentry")
                If cb IsNot Nothing AndAlso cb.Checked Then
                    Dim v1 As TextBox = row.FindControl("txtotauth")
                    Dim v2 As DropDownList = row.FindControl("otreas")
                    Dim v3 As TextBox = row.FindControl("txtotre")
                    Dim dt2 As Date = row.Cells(3).Text
                    'before update Log
                    Call Log_before_Update(dt2.ToString("dd-MMM-yyyy"), row.Cells(0).Text)
                    '
                    If v3.Text = "" Then
                        'Response.Write("<script>alert('Give Reason for OT')</script>")
                        GoTo next_record    'for skip record in which OT reason not define
                    Else
                        Dim qrystr As String = "update PUNCHRECORD set OVERTIME = '" + v1.Text + "',OTREASON= '" + v3.Text + "',OVERTIMEAUTHDT='" + dt.ToString("dd-MMM-yyyy") + "',OTAUTH='Y' WHERE PUNCHDATE = '" + dt2.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + row.Cells(0).Text + "'"
                        cmd = New OleDbCommand(qrystr, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(dt2.ToString("dd-MMM-yyyy"), row.Cells(0).Text)
                        '
                    End If

                End If
next_record:
            Next
            If i > 0 Then
                Label1.Text = "OverTime Authorized Successfully Done"
            Else
                Label1.Text = "No OverTime Authorized"
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV.PageIndexChanging
        'mehul start
        Label1.Text = ""
        GV.PageIndex = e.NewPageIndex
        Call GV_Fill()
        'mehul end
    End Sub

    Private Sub Log_before_Update(ByVal str As String, ByVal str2 As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            'For Log purpose
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where  PUNCHDATE = '" + str.ToString + "' and EMP_CODE = '" + str2.ToString + "'"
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

    Private Sub Log_after_Update(ByVal str As String, ByVal str2 As String)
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
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where  PUNCHDATE = '" + str.ToString + "' and EMP_CODE = '" + str2.ToString + "'"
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
                If Ary_O(l) <> Ary_N(l) Or UCase(Ary_K(l)) = Session("prkey").ToString.ToUpper Or UCase(Ary_K(l)) = "PUNCHDATE" Then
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