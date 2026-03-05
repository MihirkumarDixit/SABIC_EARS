Imports System.Text
Imports System.Data.OleDb
Imports System.Data

Partial Class btnctrl
    Inherits System.Web.UI.UserControl
    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim ds As New DataSet
    Dim da As New OleDbDataAdapter
    Dim i As Integer = 0

    Public B4_SAVE As Boolean   'MIHIR

    Public Event AfterAdd()   'MIHIR
    Public Event BeforeSave()   'MIHIR
    Public Event BeforeEdit()   'MIHIR

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("page") = "tran_manualpunch.aspx" Then
                add.Enabled = False
                'find.Enabled = False 'mehul latest.........try
            End If
            If Session("page") = "tran_leave.aspx" Then
                find.Enabled = False 'mehul latest.........try
            End If
            'for first time code execute
            If Not Page.IsPostBack Then
                If Session("page") = "tran_manualpunch.aspx" Or Session("page") = "tran_leave.aspx" Then
                Else
                    datadisplay()
                End If
            End If
            If Session("uid") = "shift_incharge" And Session("page") <> "tran_manualpunch.aspx" Then
                add.Enabled = False
                edit.Enabled = False
                revers.Enabled = False
                save.Enabled = False
                del.Enabled = False
            End If
            lbl_nf.Text = ""
        Catch ex As Exception
            ' MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try
    End Sub

    Protected Sub save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles save.Click

        Try

            '--------MIHIR 10-June-2013----------
            'This code use to handle event "BeforeSave()"
            Me.B4_SAVE_STATE = True
            RaiseEvent BeforeSave()
            If Me.B4_SAVE_STATE = False Then
                Exit Sub
            End If
            '------------------------------------

            Dim tobj As Object
            Dim ar As Array = Session("listqry").Split(","c)
            Dim cnt As Integer = ar.Length
            Dim mar As Array = Session("prkey").Split(","c)
            Dim cnt1 As Integer = mar.Length
            Dim cmd As OleDbCommand = New OleDbCommand
            Dim query As String = ""
            Dim str As String = ""
            Dim st As String = ""
            Dim Null As String = ""
            Dim wh1 As String = ""
            Dim w As String = ""
            Dim msg As Integer
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            'For Log purpose
            '---------------------------------------------------------------------
            'ADD Record-----------------------------------------------------------
            '---------------------------------------------------------------------
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            If addedit.Text = "add" Then
                '-------------------------
                'INSERT query-------------
                '-------------------------
                query = "insert into " + Session("teb") + "("
                For i = 0 To (cnt - 1)
                    If i < (cnt - 1) Then
                        str = str + ar(i) + ","
                    Else
                        str = str + ar(i)
                    End If
                Next i
                query = query + str + ")values('"
                str = ""
                For i = 0 To cnt - 1
                    tobj = Parent.FindControl(ar(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        '    Case "DROPDOWNLIST"
                        '        tobj.selectedvalue = ""
                        '    Case "CHECKBOX"
                        '        tobj.checked = False
                        '    Case "RADIOBUTTON"
                        '        tobj.checked = False
                        'End Select
                    Else
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                If tobj.SelectedDate Is Nothing Then
                                    '----START--'IF CONDITION ADD BY MIHIR ON 23/04/2014 TO HANDLE LEAVE DATE.----
                                    If Session("page") <> "mst_emp.aspx" Then
                                        Dim Sd2 As Date = Date.Now.ToString
                                        wh1 = Sd2.ToString("dd-MMM-yyyy")
                                    End If
                                    '----END-----------------------------------------------------------

                                    'Dim Sd2 As Date = Date.Now.ToString
                                    'wh1 = Sd2.ToString("dd-MMM-yyyy")
                                Else
                                    'Below code is CONFIRM in L&T Banglore
                                    Dim d As Date = tobj.SelectedDateString.ToString
                                    wh1 = d.ToString("dd-MMM-yyyy")
                                    'CONFORM code end
                                End If
                                If i < (cnt - 1) Then
                                    str = str + wh1 + "','"
                                Else
                                    str = str + wh1
                                End If

                            Case "TEXTBOX"
                                If i < (cnt - 1) Then
                                    str = str + tobj.text + "','"
                                    'str = str + tobj.text.ToUpper + "','"       '.ToUpper added by MIHIR on 22-April-2014
                                Else
                                    str = str + tobj.text
                                    'str = str + tobj.text.ToUpper               '.ToUpper added by MIHIR on 22-April-2014
                                End If
                            Case "DROPDOWNLIST"
                                Try
                                    If i < (cnt - 1) Then
                                        str = str + tobj.selectedvalue + "','"
                                    Else
                                        str = str + tobj.selectedvalue
                                    End If
                                Catch ex As Exception
                                End Try
                            Case "CHECKBOX"
                                If i < (cnt - 1) Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                        str = str + IIf(tobj.checked, "Y", "N") + "','"
                                    End If
                                Else
                                    If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                        str = str + IIf(tobj.checked, "Y", "N")
                                    End If
                                End If
                            Case "RADIOBUTTON"
                                If i < (cnt - 1) Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                        str = str + IIf(tobj.checked, "Y", "N") + "','"
                                    End If
                                Else
                                    If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                        str = str + IIf(tobj.checked, "Y", "N")
                                    End If
                                End If
                        End Select
                    End If
                    'for log_update
                    If i < 2 Then tmp_str = tmp_str + ar(i) + ","
                    If i = 1 Then tmp_v = "'" + str + "'"
                    'for log_update
                Next
                'for log_update
                If i > 2 Then tmp_v = Mid(tmp_v, 1, Len(tmp_v) - 1)
                'for log_update

                query = query + str + "')"
                'query complete here

                'Insert data using above query
                Try
                    'MEHUL
                    con = conn.RET_CONN()
                    If con.State = ConnectionState.Closed Then con.Open()

                    cmd = New OleDbCommand(query, con)
                    msg = cmd.ExecuteNonQuery()
                    Disable()
                    'Disable_Control()
                    If msg > 0 Then
                        'USER_LOG ...mehul
                        'After Insert - NEW DATA
                        Log_query = ""
                        Dim tmp_AA As Array = tmp_str.Split(","c)
                        Dim tmp_BB As Array = tmp_v.Split(","c)
                        Dim tmp_CC As String = ""
                        Dim tmp_j As String = " and "
                        For i = 0 To 1
                            If i = 1 Then tmp_j = ""
                            tmp_CC = tmp_CC + (tmp_AA(i) + "=" + tmp_BB(i)) + tmp_j
                        Next
                        Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + tmp_CC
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
                        Session("KEYFIELD") = Session("listqry").ToString
                        Session("LOGACTION") = "add"
                        Call Log_Update()
                        'USER_LOG
                        lbl_nf.Text = "Record is saved"
                    Else
                        lbl_nf.Text = "Data NOT saved"
                    End If
                    con.Close()
                    add.Enabled = True
                    edit.Enabled = True
                    save.Enabled = False
                    revers.Enabled = False
                    del.Enabled = True
                    find.Enabled = True
                    list.Enabled = True
                    exit1.Enabled = True
                Catch ex As Exception
                    If InStr(ex.Message.ToString.Trim, "Violation of PRIMARY KEY constraint") > 0 Then
                        lbl_nf.Text = "Record already exists !!"
                    End If

                    For i = 0 To cnt - 1

                        tobj = Parent.FindControl(ar(i))
                        If i = 0 Then
                            If tobj.text = "" Then
                                add.Enabled = False
                                edit.Enabled = False
                                del.Enabled = False
                                find.Enabled = False
                                save.Enabled = True
                                revers.Enabled = True
                                list.Enabled = False
                                exit1.Enabled = False
                            Else
                                If InStr(ex.Message.ToString.Trim, "Violation of PRIMARY KEY constraint") > 0 Then
                                    lbl_nf.Text = "Record already exists !!"
                                Else
                                    'lbl_nf.Text = "This Record already Exist in Database,Enter Proper Record.."
                                    lbl_nf.Text = "Data Not Save,Some Problem Occured .."
                                    add.Enabled = False
                                    edit.Enabled = False
                                    del.Enabled = False
                                    find.Enabled = False
                                    save.Enabled = True
                                    revers.Enabled = True
                                    list.Enabled = False
                                    exit1.Enabled = False
                                End If
                            End If
                        End If
                    Next
                End Try
            End If

            '-------------------------------------------------------------------------
            'EDIT---------------------------------------------------------------------
            '-------------------------------------------------------------------------
            If addedit.Text = "edit" Then
                Dim s As String = ""
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                '------------------------
                'UPDATE query
                '------------------------
                query = "update " + Session("teb") + " set "
                For i = 1 To (cnt - 1)
                    tobj = Parent.FindControl(ar(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        '    Case "DROPDOWNLIST"
                        '        tobj.selectedvalue = ""
                        '    Case "CHECKBOX"
                        '        tobj.checked = False
                        '    Case "RADIOBUTTON"
                        '        tobj.checked = False
                        'End Select
                    Else
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                'Dim a As Array
                                If tobj.SelectedDate Is Nothing Then
                                    'wh1 = Date.Now.ToString
                                    '----START--'IF CONDITION ADD BY MIHIR ON 23/04/2014 TO HANDLE LEAVE DATE.----
                                    If Session("page") <> "mst_emp.aspx" Then
                                        Dim Sd2 As Date = Date.Now.ToString
                                        wh1 = Sd2.ToString("dd-MMM-yyyy")
                                    End If
                                    '----END-----------------------------------------------------------

                                    'Dim Sd2 As Date = Date.Now.ToString
                                    'wh1 = Sd2.ToString("dd-MMM-yyyy")
                                Else
                                    'MEHUL
                                    'Below code is CONFIRM in L&T Banglore
                                    Dim d As Date = tobj.SelectedDateString.ToString
                                    wh1 = d.ToString("dd-MMM-yyyy") '      Format(d, "dd-MMM-yyyy")
                                    'CONFIRM code end
                                End If

                                If i < (cnt - 1) Then
                                    str = str + ar(i) + "='" + wh1 + "',"
                                Else
                                    str = str + ar(i) + "='" + wh1
                                End If
                            Case "TEXTBOX"
                                If i < (cnt - 1) Then
                                    str = str + ar(i) + "='" + tobj.text + "',"
                                    'str = str + ar(i) + "='" + tobj.text.ToUpper + "',"         '.ToUpper added by MIHIR on 22-April-2014
                                Else
                                    str = str + ar(i) + "='" + tobj.text
                                    'str = str + ar(i) + "='" + tobj.text.ToUpper                 '.ToUpper added by MIHIR on 22-April-2014
                                End If
                            Case "DROPDOWNLIST"
                                Try
                                    If i < (cnt - 1) Then
                                        str = str + ar(i) + "='" + tobj.selectedvalue + "',"
                                    Else
                                        str = str + ar(i) + "='" + tobj.selectedvalue
                                    End If
                                Catch ex As Exception
                                End Try
                            Case "CHECKBOX"
                                If i < (cnt - 1) Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                        str = str + ar(i) + "='" + IIf(tobj.checked, "Y", "N") + "',"
                                    End If
                                Else
                                    If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                        str = str + ar(i) + "='" + IIf(tobj.checked, "Y", "N")
                                    End If
                                End If
                            Case "RADIOBUTTON"
                                If i < (cnt - 1) Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                        str = str + ar(i) + "='" + IIf(tobj.checked, "Y", "N") + "',"
                                    End If
                                Else
                                    If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                        str = str + ar(i) + "='" + IIf(tobj.checked, "Y", "N")
                                    End If
                                End If
                        End Select
                    End If
                Next i

                query = query + str
                'MANENT=Y for Tran_Manualpunch form
                If Session("page") = "tran_manualpunch.aspx" Then query = query + "',MANENT='Y"

                'Add Where condition------MEHUL------
                str = ""
                For i = 0 To cnt1 - 1
                    tobj = Parent.FindControl(mar(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "BASICDATEPICKER"
                        '        tobj.NullDateText = ""
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        'End Select
                    Else
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                Dim d As Date = tobj.SelectedDateString.ToString
                                Dim wh As String = d.ToString("dd-MMM-yyyy")
                                If i < (cnt1 - 1) Then
                                    str = str + wh + ","
                                Else
                                    str = str + wh
                                End If
                            Case "TEXTBOX"
                                If i < (cnt1 - 1) Then
                                    str = str + tobj.text + ","
                                Else
                                    str = str + tobj.text
                                End If
                        End Select
                    End If
                Next
                Dim war As Array = str.Split(","c)

                str = ""
                If cnt1 > 1 Then
                    For i = 0 To cnt1 - 1
                        If i < cnt1 - 1 Then
                            str = str + ar(i) + "='" + war(i) + "' and "
                        Else
                            str = str + ar(i) + "='" + war(i) + "'"
                        End If
                    Next
                    query = query + "' where " + str

                ElseIf cnt1 = 1 Then
                    query = query + "' where " + ar(0) + "='" + war(0) + "'"
                End If
                'MEHUL

                'USER_LOG ...mehul
                'Before Update - OLD DATA
                If cnt1 > 1 Then
                    Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + str
                ElseIf cnt1 = 1 Then
                    Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + ar(0) + "='" + war(0) + "'"
                End If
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
                'USER_LOG

                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                cmd = New OleDbCommand(query, con)
                Try
                    msg = cmd.ExecuteNonQuery()
                    Disable()
                    'Disable_Control()
                    If msg > 0 Then
                        'USER_LOG ...mehul
                        'After Update - NEW DATA
                        Log_query = ""
                        If cnt1 > 1 Then
                            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + str
                        ElseIf cnt1 = 1 Then
                            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + ar(0) + "='" + war(0) + "'"
                        End If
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
                        Session("KEYFIELD") = Session("listqry").ToString
                        Session("LOGACTION") = "edit"
                        Call Log_Update()
                        'USER_LOG
                        lbl_nf.Text = "Your Updation is Saved"
                    Else
                        lbl_nf.Text = "Data NOT saved"
                    End If
                Catch ex As Exception
                    lbl_nf.Text = "Data NOT saved"
                End Try
                con.Close()
                con.Dispose()
                If Session("page") = "mst_leave.aspx" Then
                    For Each c As Control In Parent.Controls 'LOOP THROUG ALL CONTROLS 
                        If c.GetType() Is GetType(ListBox) Then
                            CType(c, ListBox).Enabled = False
                        ElseIf c.GetType Is GetType(Button) Then
                            CType(c, Button).Enabled = False
                        End If
                    Next
                End If
                'Response.Redirect(Session("page"))
                add.Enabled = True
                edit.Enabled = True
                save.Enabled = False
                revers.Enabled = False
                del.Enabled = True
                find.Enabled = True
                list.Enabled = True
                exit1.Enabled = True
            End If
            If Session("page") = "tran_manualpunch.aspx" Then 'mehu
                add.Enabled = False
                'find.Enabled = False
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(TextBox) Then
                        If CType(c, TextBox).ID = "EMP_CODE" Then
                            CType(c, TextBox).Enabled = True
                            Exit For
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            ' MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            'MEHUL TRY TO PUT LABEL HERE...........
            lbl_nf.Text = ex.Message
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

            Dim Ary_N As Array
            If Session("LOGACTION") = "edit" Then
                Ary_N = Session("NEWVALUE").split(","c)
                Ary_O = Session("OLDVALUE").split(","c)
                For l = 0 To Ary_len - 1
                    If Ary_O(l) <> Ary_N(l) Or UCase(Ary_K(l)) = Session("prkey").ToString.ToUpper Then
                        Final_O = Final_O + Ary_O(l) + ","
                        Final_K = Final_K + Ary_K(l) + ","
                        Final_N = Final_N + Ary_N(l) + ","
                    End If
                Next
            ElseIf Session("LOGACTION") = "delete" Then
                Ary_O = Session("OLDVALUE").split(","c)
                For l = 0 To Ary_len - 1
                    Final_O = Final_O + Ary_O(l) + ","
                    Final_K = Final_K + Ary_K(l) + ","
                Next
                Final_N = ""
            ElseIf Session("LOGACTION") = "add" Then
                Ary_N = Session("NEWVALUE").split(","c)
                For l = 0 To Ary_len - 1
                    Final_K = Final_K + Ary_K(l) + ","
                    Final_N = Final_N + Ary_N(l) + ","
                Next
                Final_O = ""
            End If
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Protected Sub del_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles del.Click

        Try
            Dim tobj As Object
            Dim ar As Array = Session("listqry").Split(","c)
            Dim cmd As OleDbCommand = New OleDbCommand
            Dim cnt As Integer = ar.Length
            Dim mar As Array = Session("prkey").Split(","c)
            Dim cnt1 As Integer = mar.Length
            Dim str As String = ""
            For i = 0 To cnt1 - 1
                tobj = Parent.FindControl(ar(i))
                If tobj Is Nothing Then
                    'Select Case tobj.GetType.Name.ToUpper
                    '    Case "TEXTBOX"
                    '        tobj.text = ""
                    '    Case "DROPDOWNLIST"
                    '        tobj.selectedvalue = ""
                    '    Case "CHECKBOX"
                    '        tobj.checked = False
                    '    Case "RADIOBUTTON"
                    '        tobj.checked = False
                    'End Select
                Else
                    Select Case tobj.GetType.Name.ToUpper
                        Case "DATEPICKER"
                            Dim wh As String
                            wh = tobj.selectedDate.ToString
                            Dim a As Array = wh.Split("/"c)
                            Dim d As Date = New Date(a(2).ToString.Substring(0, 4), a(1).ToString, a(0).ToString)
                            wh = Format(d, "dd/MMM/yyyy")
                            If i < (cnt1 - 1) Then
                                str = str + wh + ","
                            Else
                                str = str + wh
                            End If
                        Case "TEXTBOX"
                            If i < (cnt1 - 1) Then
                                str = str + tobj.text + ","
                            Else
                                str = str + tobj.text
                            End If
                        Case "DROPDOWNLIST"
                            Try
                                If i < (cnt - 1) Then
                                    str = str + tobj.selectedvalue + "','"
                                Else
                                    str = str + tobj.selectedvalue
                                End If
                            Catch ex As Exception
                            End Try
                        Case "CHECKBOX"
                            If i < (cnt - 1) Then
                                str = str + tobj.selectedvalue + "','"
                            Else
                                str = str + tobj.selectedvalue
                            End If
                        Case "RADIOBUTTON"
                            If i < (cnt - 1) Then
                                str = str + tobj.selectedvalue + "','"
                            Else
                                str = str + tobj.selectedvalue
                            End If
                    End Select
                End If
            Next
            Dim war As Array = str.Split(","c)
            'mehul added latest this

            If cnt1 > 1 Then
                str = ""
                For i = 0 To cnt1 - 1
                    If i < cnt1 - 1 Then
                        str = str + ar(i) + "='" + war(i) + "' and "
                    Else
                        str = str + ar(i) + "='" + war(i) + "'"
                    End If
                Next
                str = " where " + str
            ElseIf cnt1 = 1 Then
                str = " where " + ar(0) + "='" + war(0) + "'"
            End If
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            'USER_LOG ...mehul
            'Before Update - OLD DATA
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            If cnt1 > 1 Then
                Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + str
            ElseIf cnt1 = 1 Then
                Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where " + ar(0) + "='" + war(0) + "'"
            End If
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
            'USER_LOG

            cmd = New OleDbCommand("delete from " + Session("teb") + str + " ", con)
            Dim r As Integer
            Try
                r = cmd.ExecuteNonQuery()
            Catch ex As Exception
            End Try
            If (r > 0) Then
                Session("KEYFIELD") = Session("listqry").ToString
                Session("LOGACTION") = "delete"
                Call Log_Update()
                lbl_nf.Text = "Record is Deleted"
                Call Refresh_Page()
            Else
                lbl_nf.Text = "Record Not Deleted"
            End If
            'here....mehul
            Session("listqry") = ""

            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            ' MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try

    End Sub

    Private Sub add_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles add.Click
        Try
            lbl_nf.Text = ""
            Call Refresh_Page()
            Dim tobj As Object
            Dim ar As Array = Session("listqry").Split(","c)
            Dim mar As Array = Session("prkey").Split(","c)
            Dim cnt As Integer = ar.Length
            Dim ct As Integer = mar.Length

            Dim str As String = ""
            For i = 0 To ct - 1
                tobj = Parent.FindControl(mar(i))

                If i = 0 Then
                    tobj.focus()
                End If

                If tobj Is Nothing Then
                    'Select Case tobj.GetType.Name.ToUpper
                    '    Case "TEXTBOX"
                    '        tobj.text = ""
                    'End Select
                Else
                    Select Case tobj.GetType.Name.ToUpper
                        Case "DATEPICKER"
                            If i < (cnt - 1) Then
                                str = str + tobj.Selecteddate.ToString
                            Else
                                str = str + tobj.Selecteddate.ToString
                            End If
                        Case "TEXTBOX"
                            If i < (cnt - 1) Then
                                str = str + tobj.text.ToUpper
                            Else
                                str = str + tobj.text.ToUpper
                            End If
                    End Select
                End If
            Next
            Session("comp") = str
            'Response.Write("<script>alert('" + str + "')</script>")
            For i = 0 To cnt - 1
                tobj = Parent.FindControl(ar(i))
                If tobj IsNot Nothing Then
                    Select Case tobj.GetType.Name.ToUpper
                        Case "DATEPICKER"
                            tobj.SelectedDate = Date.Now.ToString
                            tobj.enabled = True
                        Case "TEXTBOX"
                            tobj.text = ""
                            tobj.enabled = True
                        Case "DROPDOWNLIST"
                            Try
                                'Disable dropdownlist on click of ADD button
                                If Session("page") = "mst_company.aspx" Then
                                    If tobj.id = "LB1" Or tobj.id = "LWB1" Then
                                        tobj.SelectedIndex = 0
                                        tobj.enabled = True
                                    Else
                                        tobj.SelectedIndex = 0
                                        tobj.enabled = False
                                    End If
                                Else
                                    tobj.SelectedIndex = 0
                                    tobj.enabled = True
                                End If
                            Catch ex As Exception
                            End Try
                        Case "CHECKBOX"
                            tobj.enabled = True
                            tobj.checked = False
                        Case "RADIOBUTTON"
                            tobj.enabled = True
                            tobj.checked = False
                    End Select
                End If
            Next
            If Session("page") = "mst_leave.aspx" Then
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(ListBox) Then
                        CType(c, ListBox).Enabled = True
                    ElseIf c.GetType Is GetType(Button) Then
                        CType(c, Button).Enabled = True
                    End If
                Next
            End If
            addedit.Text = "add"
            add.Enabled = False
            edit.Enabled = False
            del.Enabled = False
            find.Enabled = False
            save.Enabled = True
            revers.Enabled = True
            list.Enabled = False
            exit1.Enabled = False
        Catch ex As Exception
            ' MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try

    End Sub

    Protected Sub revers_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles revers.Click

        Try
            If addedit.Text = "edit" Then
                lbl_nf.Text = ""
                Dim j As Integer = 0
                Dim tobj As Object
                Dim ar As Array = Session("listqry").Split(","c)
                Dim cnt As Integer = ar.Length
                For i = 0 To cnt - 1
                    tobj = Parent.FindControl(ar(i))
                    If tobj IsNot Nothing Then
                        Select Case tobj.GetType.Name.ToUpper
                            'Case "BASICDATEPICKER"
                            '    If tobj.enabled = False Then
                            '        tobj.enabled = True
                            '    Else
                            '        tobj.enabled = False
                            '    End If
                            Case "DATEPICKER"
                                If tobj.enabled = False Then
                                    tobj.enabled = True
                                Else
                                    tobj.enabled = False
                                End If
                            Case "TEXTBOX"
                                If Session("page") = "tran_manualpunch.aspx" Then
                                    If tobj.id = "EMP_NAME" Or tobj.id = "REMARK" Or tobj.id = "ERRORCODE" Then
                                        tobj.enabled = False
                                    End If
                                Else
                                    If tobj.enabled = True Then
                                        tobj.enabled = False
                                    Else
                                        tobj.enabled = True
                                    End If
                                End If
                            Case "DROPDOWNLIST"
                                Try
                                    If Session("page") = "tran_manualpunch.aspx" Then
                                        If tobj.id = "HALF1AUTH" Or tobj.id = "HALF2AUTH" Or tobj.id = "SCHSHIFT" Then
                                            tobj.enabled = False
                                        End If
                                    Else
                                        If tobj.enabled = True Then
                                            tobj.enabled = False
                                        Else
                                            tobj.enabled = True
                                        End If
                                    End If
                                Catch ex As Exception
                                End Try
                            Case "CHECKBOX"
                                If tobj.enabled = True Then
                                    tobj.enabled = False
                                Else
                                    tobj.enabled = True
                                End If
                            Case "RADIOBUTTON"
                                If tobj.enabled = True Then
                                    tobj.enabled = False
                                    tobj.checked = True
                                Else
                                    tobj.enabled = True
                                    tobj.checked = True
                                End If
                        End Select
                    End If
                Next

            End If

            If addedit.Text = "add" Then
                Response.Redirect(Session("page"), False)
                'this is for refreshing all control and go to page directly...
            End If

            add.Enabled = True
            edit.Enabled = True
            save.Enabled = False
            revers.Enabled = False
            del.Enabled = True
            find.Enabled = True
            list.Enabled = True
            exit1.Enabled = True
            If Session("page") = "tran_manualpunch.aspx" Then
                add.Enabled = False
                find.Enabled = False
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(TextBox) Then
                        If CType(c, TextBox).ID = "EMP_CODE" Or CType(c, TextBox).ID = "EMP_NAME" Then
                            CType(c, TextBox).Enabled = True
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            ' MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try

    End Sub

    Protected Sub datadisplay()

        Try
            Session.LCID = 2057
            'On Find Button Click
            If Session("type") = "find" Then

                lbl_nf.Text = ""
                Dim tobj As Object
                Dim ar As Array = Session("listqry").Split(","c)
                Dim r As Array = Session("prkey").Split(","c)
                Dim c As Integer = r.Length
                Dim cnt As Integer = ar.Length
                con = conn.RET_CONN()
                Dim str As String = ""
                For i = 0 To c - 1
                    tobj = Parent.FindControl(r(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "BASICDATEPICKER"
                        '        tobj.NullDateText = ""
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        'End Select
                    Else
                        Select Case tobj.GetType.Name.ToUpper
                            'Case "BASICDATEPICKER"
                            '    Dim a As Array = tobj.SelectedDate.ToShortDateString.Split("/"c)
                            '    Dim d As Date = New Date(a(2).ToString.Substring(0, 4), a(1).ToString, a(0).ToString)
                            '    If i < (cnt - 1) Then
                            '        str = str + Format(d, "dd-MMM-yyyy") + "','"
                            '    Else
                            '        str = str + Format(d, "dd-MMM-yyyy")
                            '    End If
                            Case "DATEPICKER"
                                Dim a As Array = tobj.SelectedDate.ToShortDateString.Split("/"c)
                                Dim d As Date = New Date(a(2).ToString.Substring(0, 4), a(1).ToString, a(0).ToString)
                                If i < (cnt - 1) Then
                                    str = str + Format(d, "dd/MMM/yyyy") + "','"
                                Else
                                    str = str + Format(d, "dd/MMM/yyyy")
                                End If
                            Case "TEXTBOX"
                                If i < (cnt - 1) Then
                                    str = str + tobj.text + "','"
                                Else
                                    str = str + tobj.text
                                End If
                        End Select
                    End If
                Next
                Dim mar As Array = str.Split(","c)
                Dim ds As New DataSet
                Dim da As OleDbDataAdapter
                'NEW ONE MEH
                If Session("page") = "tran_manualpunch.aspx" Then
                    da = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + mar(0) + " and " + ar(1) + "=" + mar(1), con)
                Else
                    da = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + mar(0), con)
                End If
                '
                'Dim da As OleDbDataAdapter = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + mar(0), con)
                da.Fill(ds, Session("teb"))
                'Response.Write(ds.Tables(Session("teb")).Rows(0)(ar(0)).ToString)

                Dim ct As Integer = 0
                ct = ds.Tables(Session("teb")).Rows.Count
                ' Response.Write(Session("teb"))
                ' Response.End()
                Dim j As Integer = 0
                If ct <> 0 Then
                    For j = 0 To ct - 1
                        If ds.Tables(Session("teb")).Rows(j)(ar(0)).ToString <> mar(0) Then
                            'Response.Write(ds.Tables(Session("teb")).Rows(j)(ar(0)).ToString)
                            For i = 0 To cnt - 1
                                tobj = Parent.FindControl(ar(i))
                                If tobj Is Nothing Then
                                    'Select Case tobj.GetType.Name.ToUpper
                                    '    Case "TEXTBOX"
                                    '        tobj.text = ""
                                    '    Case "DROPDOWNLIST"
                                    '        tobj.selectedvalue = ""
                                    '    Case "CHECKBOX"
                                    '        tobj.checked = False
                                    '    Case "RADIOBUTTON"
                                    '        tobj.checked = False
                                    'End Select
                                Else
                                    Select Case tobj.GetType.Name.ToUpper
                                        Case "DATEPICKER"

                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                'tobj.NullDateText = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                                'Dim a1 As Array = CDate(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString).ToString("dd/MM/yyyy").Split("/"c)
                                                'Dim d1 As Date = New Date(a1(2).ToString.Substring(0, 4), a1(1).ToString, a1(0).ToString)
                                                '            EO.Web.Calendar.StringToDate("22/jan/2012")
                                                '            PUNCHDATE.PickerFormat = ("dd/mm/yyyy")
                                                Dim d1 As Date = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                                'tobj.PickerFormat = ("dd-MMM-yyyy")
                                                tobj.PickerFormat = ("dd/MM/yyyy")
                                                tobj.SelectedDateString = d1.ToString("dd/MM/yyyy")
                                                'tobj.PickerFormat = "mm/dd/yyyy"
                                                'tobj.SelectedDate = CDate(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString).ToString("dd/MM/yyyy")
                                            Else
                                                'tobj.SelectedDate = System.DBNull.Value
                                                tobj.SelectedDate = Date.Now.ToString("dd/MM/yyyy")
                                            End If
                                        Case "TEXTBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                tobj.text = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                            Else
                                                tobj.text = ""
                                            End If
                                        Case "DROPDOWNLIST"
                                            Try
                                                If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                    tobj.selectedvalue = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                                Else
                                                    tobj.selectedvalue = ""
                                                End If
                                            Catch ex As Exception
                                            End Try
                                        Case "CHECKBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                        Case "RADIOBUTTON"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                    End Select
                                End If
                            Next
                        End If
                    Next
                Else
                    lbl_nf.Text = "No data Found"
                    For i = 0 To cnt - 1
                        tobj = Parent.FindControl(ar(i))

                        If i = 0 Then
                            tobj.text = ""
                            tobj.focus()
                        End If
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                'tobj.SelectedDate = System.DBNull.Value
                                tobj.PickerFormat = ("dd/MM/yyyy")
                                tobj.SelectedDate = Date.Now.ToString("dd/MM/yyyy")
                            Case "TEXTBOX"
                                tobj.text = ""
                            Case "CHECKBOX"
                                tobj.checked = False
                            Case "RADIOBUTTON"
                                tobj.checked = False
                        End Select
                    Next
                End If
                con.Close()
                Session("type") = ""

            ElseIf Session("type") = "delete" Then

                lbl_nf.Text = ""
                Dim tobj As Object
                Dim ar As Array = Session("listqry").Split(","c)
                Dim r As Array = Session("prkey").Split(","c)
                Dim c As Integer = r.Length
                Dim cnt As Integer = ar.Length
                con = conn.RET_CONN()
                Dim str As String = ""
                For i = 0 To c - 1
                    tobj = Parent.FindControl(r(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        'End Select
                    Else

                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                Dim a As Array = tobj.SelectedDate.ToString.Split("/"c)  'MEHUL NEW UPDATED
                                Dim d As Date = New Date(a(2).ToString.Substring(0, 4), a(1).ToString, a(0).ToString)
                                If i < (c - 1) Then
                                    str = str + Format(d, "dd/MMM/yyyy") + "','"
                                Else
                                    str = str + Format(d, "dd/MMM/yyyy")
                                End If
                            Case "TEXTBOX"
                                If i < (c - 1) Then
                                    str = str + tobj.text.ToUpper + "','"
                                Else
                                    str = str + tobj.text.ToUpper
                                End If
                        End Select
                    End If
                Next
                Dim mar As Array = str.Split(","c)
                Dim ds As New DataSet
                Dim da As OleDbDataAdapter = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + mar(0) + " and " + ar(1) + "=" + mar(1) + "'", con)
                da.Fill(ds, Session("teb"))
                Dim ct As Integer = 0
                ct = ds.Tables(Session("teb")).Rows.Count
                Dim j As Integer = 0
                If ct <> 0 Then
                    For j = 0 To ct - 1
                        If ds.Tables(Session("teb")).Rows(j)(ar(0)).ToString <> mar(0) Then
                            For i = 0 To cnt - 1
                                tobj = Parent.FindControl(ar(i))
                                If tobj Is Nothing Then
                                    'Select Case tobj.GetType.Name.ToUpper
                                    '    Case "TEXTBOX"
                                    '        tobj.text = ""
                                    '    Case "DROPDOWNLIST"
                                    '        tobj.selectedvalue = ""
                                    '    Case "CHECKBOX"
                                    '        tobj.checked = False
                                    '    Case "RADIOBUTTON"
                                    '        tobj.checked = False
                                    'End Select
                                Else
                                    'MEHUL STRAT...
                                    Select Case tobj.GetType.Name.ToUpper
                                        Case "DATEPICKER"
                                            tobj.PickerFormat = ("dd/MM/yyyy")
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                tobj.SelectedDate = CDate(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString).ToString("dd/MM/yyyy")
                                            Else
                                                'tobj.SelectedDate = System.DBNull.Value
                                                tobj.SelectedDate = Date.Now.ToString("dd/MM/yyyy")
                                            End If
                                        Case "TEXTBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                tobj.text = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                            Else
                                                tobj.text = ""
                                            End If
                                        Case "DROPDOWNLIST"
                                            Try
                                                If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                    tobj.selectedvalue.text = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                                Else
                                                    tobj.selectedvalue.text = ""
                                                End If
                                            Catch ex As Exception
                                            End Try
                                        Case "CHECKBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                        Case "RADIOBUTTON"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                    End Select
                                End If
                            Next
                        End If
                    Next
                    'END MEHUL
                Else
                    lbl_nf.Text = "Record Does not Exist"
                    For i = 0 To cnt - 1
                        tobj = Parent.FindControl(ar(i))
                        If i = 0 Then
                            tobj.focus()
                        End If
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                'tobj.SelectedDate = System.DBNull.Value
                                tobj.SelectedDate = Date.Now.ToString
                            Case "TEXTBOX"
                                tobj.text = ""
                            Case "CHECKBOX"
                                tobj.checked = False
                            Case "RADIOBUTTON"
                                tobj.checked = False
                        End Select
                    Next
                End If
                con.Close()
                Session("type") = ""
            ElseIf Session("type") = "display" Then

                'From List Page Display data
                lbl_nf.Text = ""
                Dim tobj As Object
                Dim ar As Array = Session("listqry").Split(","c)
                Dim cnt As Integer = ar.Length
                Dim r As Array = Session("prkey").Split(","c)
                Dim c As Integer = r.Length
                con = conn.RET_CONN()
                Dim str As String = ""

                Dim ds As New DataSet
                Dim da As OleDbDataAdapter

                If c > 1 Then
                    Dim a As Array = Session("Where").Split(","c)

                    If a.Length > 1 Then
                        If a(1).ToString.IndexOf("/"c) > 0 Then
                            Dim b As Array = a(1).Split("/"c)
                            Dim d As Date = New Date(b(2).ToString.Substring(0, 4), b(1).ToString, b(0).ToString)
                            a(1) = Format(d, "dd/MMM/yyyy")
                        End If
                        da = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + a(0) + "'and " + ar(1) + "='" + a(1) + "'", con)
                        da.Fill(ds, Session("teb"))
                    Else
                        If a(0).ToString.IndexOf("/"c) > 0 Then
                            Dim b As Array = a(0).Split("/"c)
                            Dim d As Date = New Date(b(2).ToString.Substring(0, 4), b(1).ToString, b(0).ToString)
                            a(0) = Format(d, "dd/MMM/yyyy")
                        End If
                        da = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + a(0) + "'", con)
                        da.Fill(ds, Session("teb"))
                    End If
                Else
                    Dim a As Array = CStr(Session("Where")).Split(","c)
                    If a.Length = 1 Then
                        If a(0).ToString.IndexOf("/"c) > 0 Then
                            Dim b As Array = a(0).Split("/"c)
                            Dim d As Date = New Date(b(2).ToString.Substring(0, 4), b(1).ToString, b(0).ToString)
                            a(0) = Format(d, "dd/MMM/yyyy")
                        End If
                        da = New OleDbDataAdapter("select " + Session("listqry") + " from " + Session("teb") + " where " + ar(0) + "='" + a(0) + "'", con)
                        da.Fill(ds, Session("teb"))
                    End If
                End If
                'da.Fill(ds, Session("teb"))
                Dim ct As Integer = 0
                ct = ds.Tables(Session("teb")).Rows.Count
                Dim j As Integer = 0
                If ct <> 0 Then
                    For j = 0 To ct - 1
                        If ds.Tables(Session("teb")).Rows(j)(ar(0)).ToString = Session("cmp") Then
                            For i = 0 To cnt - 1
                                tobj = Parent.FindControl(ar(i))

                                If tobj Is Nothing Then
                                    'Select Case tobj.GetType.Name.ToUpper
                                    '    Case "BASICDATEPICKER"
                                    '        tobj.NullDateText = ""
                                    '    Case "TEXTBOX"
                                    '        tobj.text = ""
                                    '    Case "DROPDOWNLIST"
                                    '        tobj.selectedvalue = ""
                                    '    Case "CHECKBOX"
                                    '        tobj.checked = False
                                    '    Case "RADIOBUTTON"
                                    '        tobj.checked = False
                                    'End Select
                                Else
                                    Select Case tobj.GetType.Name.ToUpper
                                        Case "DATEPICKER"
                                            tobj.PickerFormat = ("dd/MM/yyyy")
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                tobj.SelectedDate = CDate(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString).ToString("dd/MM/yyyy")
                                            Else
                                                'tobj.Selecteddate = System.DBNull.Value
                                                tobj.SelectedDate = Date.Now.ToString("dd/MM/yyyy")
                                            End If
                                        Case "TEXTBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                tobj.text = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                            Else
                                                tobj.text = ""
                                            End If
                                        Case "DROPDOWNLIST"
                                            Try
                                                If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                    tobj.selectedvalue = ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString
                                                Else
                                                    tobj.selectedvalue = ""
                                                End If
                                            Catch ex As Exception
                                            End Try
                                        Case "CHECKBOX"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                        Case "RADIOBUTTON"
                                            If ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString IsNot System.DBNull.Value.ToString Then
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            Else
                                                If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                                    tobj.checked = IIf(ds.Tables(Session("teb")).Rows(0)(ar(i)).ToString = "Y", True, False)
                                                End If
                                            End If
                                    End Select
                                End If
                            Next
                        End If
                    Next
                End If
                con.Close()
                Session("type") = ""

            Else
                'First Time Page Load
                Dim tobj As Object
                Dim ar As Array = Session("listqry").Split(","c)
                Dim cnt As Integer = ar.Length
                Dim whrcond As String = ""
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                'latest change by me... ORACLE [where rownum='1'] / SQL SERVER [TOP 1] for remove lode time
                da = New OleDbDataAdapter("select TOP 1 " + Session("listqry") + " from " + Session("teb") + " order by " + ar(0), con)
                da.Fill(ds, Session("teb"))
                Dim ct As Integer = 0
                ct = ds.Tables(Session("teb")).Rows.Count
                If ct = 0 Then
                    Exit Sub
                End If
                Dim dr() As DataRow
                dr = ds.Tables(Session("teb")).Select
                For i = 0 To cnt - 1
                    tobj = Parent.FindControl(ar(i))
                    If tobj Is Nothing Then
                        'Select Case tobj.GetType.Name.ToUpper
                        '    Case "BASICDATEPICKER"
                        '        tobj.NullDateText = ""
                        '    Case "TEXTBOX"
                        '        tobj.text = ""
                        '    Case "DROPDOWNLIST"
                        '        tobj.selectedvalue = ""
                        '    Case "CHECKBOX"
                        '        tobj.checked = False
                        '    Case "RADIOBUTTON"
                        '        tobj.checked = False
                        'End Select
                    Else
                        Select Case tobj.GetType.Name.ToUpper
                            Case "DATEPICKER"
                                tobj.PickerFormat = ("dd/MM/yyyy")
                                If dr(0).Item(tobj.id).ToString IsNot System.DBNull.Value.ToString Then
                                    tobj.SelectedDate = CDate(dr(0).Item(tobj.id).ToString).ToString("dd/MM/yyyy")
                                Else
                                    'tobj.selecteddate = System.DBNull.Value
                                    tobj.SelectedDate = Date.Now.ToString("dd/MM/yyyy")
                                End If
                            Case "TEXTBOX"
                                If dr(0).Item(tobj.id).ToString IsNot System.DBNull.Value.ToString Then
                                    tobj.text = dr(0).Item(tobj.id).ToString
                                Else
                                    tobj.text = ""
                                End If
                            Case "DROPDOWNLIST"
                                Try
                                    If dr(0).Item(tobj.id).ToString IsNot System.DBNull.Value.ToString Then
                                        tobj.SelectedValue = dr(0).Item(tobj.id).ToString
                                    Else
                                        tobj.SelectedValue = ""
                                    End If
                                Catch ex As Exception
                                    'mehul
                                End Try
                            Case "CHECKBOX"
                                If dr(0).Item(tobj.id).ToString IsNot System.DBNull.Value.ToString Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "CHECKBOX") Then
                                        tobj.checked = IIf(dr(0).Item(tobj.id).ToString = "Y", True, False)
                                    Else
                                        tobj.checked = False
                                    End If
                                Else
                                    tobj.checked = False
                                End If
                            Case "RADIOBUTTON"
                                If dr(0).Item(tobj.id).ToString IsNot System.DBNull.Value.ToString Then
                                    If (tobj.GetType.Name.ToString.ToUpper = "RADIOBUTTON") Then
                                        tobj.checked = IIf(dr(0).Item(tobj.id).ToString = "Y", True, False)
                                    Else
                                        tobj.checked = False
                                    End If
                                End If
                        End Select
                    End If
                Next
                con.Close()
            End If
        Catch ex As Exception
            'MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "');</script>")
            lbl_nf.Text = ex.Message
        End Try

    End Sub

    Protected Sub find_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles find.Click
        Session("type") = "find"
        datadisplay()
        Session("Where") = ""
    End Sub

    Protected Sub edit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles edit.Click

        Try
            lbl_nf.Text = ""
            Dim j As Integer = 0
            Dim tobj As Object
            Dim ar As Array = Session("listqry").Split(","c)
            Dim cnt As Integer = ar.Length
            For i = 0 To cnt - 1
                tobj = Parent.FindControl(ar(i))
                If tobj IsNot Nothing Then
                    Select Case tobj.GetType.Name.ToUpper
                        Case "DATEPICKER"
                            If tobj.enabled = False Then
                                tobj.enabled = True
                            Else
                                tobj.enabled = False
                            End If
                        Case "TEXTBOX"
                            If Session("page") = "tran_manualpunch.aspx" Then
                                If tobj.id = "EMP_NAME" Or tobj.id = "HALF1AUTH" Or tobj.id = "HALF2AUTH" Or tobj.id = "REMARK" Or tobj.id = "ERRORCODE" Then
                                    tobj.enabled = True
                                End If
                                If tobj.id = "PUNCH1" Or tobj.id = "PUNCH2" Or tobj.id = "PUNCH3" Or tobj.id = "PUNCH4" Or tobj.id = "PUNCH5" Or tobj.id = "PUNCH6" Then
                                    tobj.enabled = True
                                End If

                                If tobj.id = "DA1" Or tobj.id = "DA2" Or tobj.id = "DA3" Or tobj.id = "DA4" Or tobj.id = "DA5" Or tobj.id = "DA6" Then
                                    tobj.enabled = True
                                End If
                            Else
                                If tobj.enabled = False Then
                                    tobj.enabled = True
                                Else
                                    tobj.enabled = False
                                End If
                            End If
                        Case "DROPDOWNLIST"
                            Try
                                If Session("page") = "tran_manualpunch.aspx" Then
                                    If tobj.id = "HALF1AUTH" Or tobj.id = "HALF2AUTH" Or tobj.id = "SCHSHIFT" Then
                                        tobj.enabled = True
                                    End If
                                    'If tobj.id = "PUNCH1" Or tobj.id = "PUNCH2" Or tobj.id = "PUNCH3" Or tobj.id = "PUNCH4" Or tobj.id = "PUNCH5" Or tobj.id = "PUNCH6" Then
                                    '    tobj.enabled = True
                                    'End If
                                    'If tobj.id = "DA1" Or tobj.id = "DA2" Or tobj.id = "DA3" Or tobj.id = "DA4" Or tobj.id = "DA5" Or tobj.id = "DA6" Then
                                    '    tobj.enabled = True
                                    'End If
                                Else
                                    If tobj.enabled = False Then
                                        tobj.enabled = True
                                    Else
                                        tobj.enabled = False
                                    End If
                                End If
                            Catch ex As Exception
                            End Try
                        Case "CHECKBOX"
                            If tobj.enabled = False Then
                                tobj.enabled = True
                            Else
                                tobj.enabled = False
                            End If
                        Case "RADIOBUTTON"
                            If tobj.enabled = False Then
                                tobj.enabled = True
                                'tobj.checked = False
                            Else
                                tobj.enabled = False
                                'tobj.checked = False
                            End If
                    End Select
                End If
            Next

            If Session("page") = "mst_leave.aspx" Then
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(ListBox) Then
                        CType(c, ListBox).Enabled = True
                    ElseIf c.GetType Is GetType(Button) Then
                        CType(c, Button).Enabled = True
                    End If
                Next
            End If
            If Session("page") = "tran_leave.aspx" Then
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(TextBox) Then
                        If CType(c, TextBox).ID = "FRM_NO" Or CType(c, TextBox).ID = "POSTED" Then
                            CType(c, TextBox).Enabled = False
                        End If
                    ElseIf c.GetType Is GetType(EO.Web.DatePicker) Then
                        If CType(c, EO.Web.DatePicker).ID = "APPL_DATE" Then
                            CType(c, EO.Web.DatePicker).Enabled = False
                        End If
                    End If
                Next
            End If
            'NEW ONE MEH
            If Session("page") = "tran_manualpunch.aspx" Then
                'Session("type") = "find"
                'datadisplay()
                For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                    If c.GetType() Is GetType(TextBox) Then
                        CType(c, TextBox).Enabled = True
                        If CType(c, TextBox).ID = "EMP_CODE" Or CType(c, TextBox).ID = "EMP_NAME" Then
                            CType(c, TextBox).Enabled = False
                        End If
                    ElseIf c.GetType Is GetType(EO.Web.DatePicker) Then
                        CType(c, EO.Web.DatePicker).Enabled = False
                    ElseIf c.GetType() Is GetType(DropDownList) Then
                        CType(c, DropDownList).Enabled = True
                    End If
                Next
            End If
            '
            addedit.Text = "edit"
            add.Enabled = False
            edit.Enabled = False
            save.Enabled = True
            revers.Enabled = True
            del.Enabled = False
            find.Enabled = False
            list.Enabled = False
            exit1.Enabled = False
        Catch ex As Exception
            '  MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try

    End Sub

    Protected Sub list_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles list.Click
        Try
            Response.Redirect("list.aspx")
            'Session("type") = "find"
            'datadisplay()
            'Session("Where") = ""
        Catch ex As Exception
            lbl_nf.Text = ex.Message
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Try
            Session("Where") = ""
            If Session("utype") = "S" Then
                Response.Redirect("Menu.aspx")
            ElseIf Session("utype") = "D" Then
                Response.Redirect("Department_User.aspx")
            ElseIf Session("utype") = "E" Then
                Response.Redirect("Emp_User.aspx")
            Else
                Response.Redirect("Menu.aspx")
            End If
            'Response.Redirect("Menu.aspx")
        Catch ex As Exception
            lbl_nf.Text = ex.Message
        End Try
    End Sub

    Protected Sub Disable()
        'THIS FUNCIOTION IS NOT USED BY MEHUL I MADE NEW FUNCTION DISABLE_CONTROL
        Try
            lbl_nf.Text = ""
            Dim j As Integer = 0
            Dim tobj As Object
            Dim ar As Array = Session("listqry").Split(","c)
            Dim cnt As Integer = ar.Length

            For i = 1 To cnt - 1
                tobj = Parent.FindControl(ar(i))
                If tobj IsNot Nothing Then
                    Select Case tobj.GetType.Name.ToUpper
                        Case "DATEPICKER"
                            If tobj.enabled = True Then
                                tobj.enabled = False
                            Else
                                tobj.enabled = True
                            End If
                        Case "TEXTBOX"
                            If tobj.enabled = True Then
                                tobj.enabled = False
                            Else
                                tobj.enabled = True
                            End If
                        Case "DROPDOWNLIST"
                            If tobj.enabled = True Then
                                tobj.enabled = False
                            Else
                                tobj.enabled = False
                            End If
                        Case "CHECKBOX"
                            If tobj.enabled = True Then
                                tobj.enabled = False
                            Else
                                tobj.enabled = True
                            End If
                        Case "RADIOBUTTON"
                            If tobj.enabled = True Then
                                tobj.enabled = False
                            Else
                                tobj.enabled = True
                            End If
                    End Select
                End If
            Next
        Catch ex As Exception
            'MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error...")
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try
    End Sub

    Private Sub Disable_Control()
        'MEHUL DISABLE ALL CONTROL after Save operations...
        Try
            For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                If c.GetType() Is GetType(TextBox) Then
                    If CType(c, TextBox).Enabled = True Then
                        CType(c, TextBox).Enabled = False
                    Else
                        CType(c, TextBox).Enabled = True
                    End If
                ElseIf c.GetType Is GetType(DropDownList) Then
                    If CType(c, DropDownList).Enabled = True Then
                        CType(c, DropDownList).Enabled = False
                    Else
                        CType(c, DropDownList).Enabled = True
                    End If
                ElseIf c.GetType Is GetType(CheckBox) Then
                    If CType(c, CheckBox).Enabled = True Then
                        CType(c, CheckBox).Enabled = False
                    Else
                        CType(c, CheckBox).Enabled = True
                    End If
                ElseIf c.GetType Is GetType(RadioButton) Then
                    If CType(c, RadioButton).Enabled = True Then
                        CType(c, RadioButton).Enabled = False
                    Else
                        CType(c, RadioButton).Enabled = True
                    End If
                ElseIf c.GetType Is GetType(EO.Web.DatePicker) Then
                    If CType(c, EO.Web.DatePicker).Enabled = True Then
                        CType(c, EO.Web.DatePicker).Enabled = False
                    Else
                        CType(c, EO.Web.DatePicker).Enabled = True
                    End If
                End If
            Next

        Catch ex As Exception
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try
        'end mehul
    End Sub

    Private Sub Refresh_Page()
        'MEHUL refresh ALL CONTROL for not CONTINUOUS delete other records....Exception handling here.....
        Try
            For Each c As Control In Parent.Controls 'LOOP THROUGHN ALL CONTROLS 
                If c.GetType() Is GetType(TextBox) Then 'IF ITS A TEXTBOX THEN EMPTY IT 
                    CType(c, TextBox).Text = ""
                    CType(c, TextBox).Enabled = True
                ElseIf c.GetType Is GetType(DropDownList) Then 'ELSE IF ITS A DROPDOWN LIST SET SELECTED VALUE TO -1
                    Try
                        CType(c, DropDownList).SelectedIndex = 0
                    Catch ex As Exception
                    End Try
                ElseIf c.GetType Is GetType(CheckBox) Then 'ELSE IF ITS A CheckBox LIST SET SELECTED VALUE TO -1     
                    CType(c, CheckBox).Checked = False
                ElseIf c.GetType Is GetType(RadioButton) Then 'ELSE IF ITS A RadioButton LIST SET SELECTED VALUE TO -1     
                    CType(c, RadioButton).Checked = False
                ElseIf c.GetType Is GetType(EO.Web.DatePicker) Then 'ELSE IF ITS A DatePicker LIST SET SELECTED VALUE TO -1     
                    CType(c, EO.Web.DatePicker).SelectedDate = Now.Date.ToString
                End If
            Next
        Catch ex As Exception
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
            lbl_nf.Text = ex.Message
        End Try
        'end mehul
    End Sub
    Public Property B4_SAVE_STATE() As Boolean
        'USER DEFINED PROPERTY
        'GET & SET BEFORE SAVE EVENT IS EXECUTED SUCCESSFULLY OR NOT
        Get
            Return B4_SAVE
        End Get
        Set(ByVal value As Boolean)
            B4_SAVE = value
        End Set
    End Property
End Class