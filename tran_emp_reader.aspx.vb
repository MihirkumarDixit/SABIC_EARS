Imports System.Data.OleDb
Imports System.Data

Partial Class tran_emp_reader
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da, da1 As OleDbDataAdapter
    Dim ds, ds1 As New DataSet
    Dim cmd, cmd2, cmd3, cmd_Chk, cmd_Chk2, cmd_Chk3, cmd_Cnt As OleDbCommand
    Dim c, i As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "emp_rdr_alloc"
                Session("listqry") = "emp_code,rdrloc_code,allowed"
                Session("prkey") = "EMP_CODE"
                Session("list") = "emp_code,rdrloc_code,allowed"
                Session("page") = "tran_emp_reader.aspx"
            End If
            Label1.Text = ""
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub btn_Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Save.Click
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            Dim str As String = ""
            If ListBox1.Items.Count > 0 Then
                For i = 0 To ListBox1.Items.Count - 1
                    cmd_Chk = New OleDbCommand("select count(*) from rdrloc_mst r,emp_rdr_alloc e where r.rdrloc_code=e.rdrloc_code and emp_code='" + txt_Staffno.Text + "' and r.rdrloc_code='" + Mid(ListBox1.Items(i).Text, 1, InStr(ListBox1.Items(i).Text, " =") - 1) + "' and e.allowed='Y' order by r.rdrloc_name", con)
                    Dim cnt_Chk As Integer = cmd_Chk.ExecuteScalar()
                    If cnt_Chk = 1 Then
                        str = "update emp_rdr_alloc set allowed='N' where rdrloc_code='" + Mid(ListBox1.Items(i).Text, 1, InStr(ListBox1.Items(i).Text, " =") - 1) + "' and emp_code='" + txt_Staffno.Text + "'"
                        'before update Log
                        Call Log_before_Update(txt_Staffno.Text, Mid(ListBox1.Items(i).Text, 1, InStr(ListBox1.Items(i).Text, " =") - 1))
                        '
                        cmd = New OleDbCommand(str, con)
                        cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(txt_Staffno.Text, Mid(ListBox1.Items(i).Text, 1, InStr(ListBox1.Items(i).Text, " =") - 1))
                        '
                        Label1.Text = "Data Saved Successfully..."
                        cmd.Dispose()
                    End If
                    cmd_Chk.Dispose()
                Next
            End If
            str = ""
            If ListBox2.Items.Count > 0 Then
                For i = 0 To ListBox2.Items.Count - 1
                    cmd_Chk2 = New OleDbCommand("select count(*) from rdrloc_mst r,emp_rdr_alloc e where r.rdrloc_code=e.rdrloc_code and emp_code='" + txt_Staffno.Text + "' and r.rdrloc_code='" + Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1) + "' and e.allowed='N' order by r.rdrloc_name", con)
                    Dim cnt_Chk2 As Integer = cmd_Chk2.ExecuteScalar()
                    If cnt_Chk2 = 1 Then
                        str = "update emp_rdr_alloc set allowed='Y' where rdrloc_code='" + Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1) + "' and emp_code='" + txt_Staffno.Text + "'"
                        'before update Log
                        Call Log_before_Update(txt_Staffno.Text, Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1))
                        '
                        cmd2 = New OleDbCommand(str, con)
                        cmd2.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(txt_Staffno.Text, Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1))
                        '
                        Label1.Text = "Data Saved Successfully..."
                        cmd2.Dispose()
                    End If
                    cmd_Chk3 = New OleDbCommand("select count(*) from rdrloc_mst r,emp_rdr_alloc e where r.rdrloc_code=e.rdrloc_code and emp_code='" + txt_Staffno.Text + "' and r.rdrloc_code='" + Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1) + "' order by r.rdrloc_name", con)
                    Dim cnt_Chk3 As Integer = cmd_Chk3.ExecuteScalar()
                    If cnt_Chk3 = 0 Then
                        str = "insert into emp_rdr_alloc(emp_code,rdrloc_code,allowed) values('" + txt_Staffno.Text + "','" + Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1) + "','Y')"
                        'before update Log
                        Call Log_before_Update(txt_Staffno.Text, Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1))
                        '
                        cmd3 = New OleDbCommand(str, con)
                        cmd3.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(txt_Staffno.Text, Mid(ListBox2.Items(i).Text, 1, InStr(ListBox2.Items(i).Text, " =") - 1))
                        '
                        Label1.Text = "Data Saved Successfully..."
                        cmd3.Dispose()
                    End If
                    cmd_Chk2.Dispose()
                    cmd_Chk3.Dispose()
                Next
            End If
            con.Close()
            con.Dispose()
        Catch ex As Exception
            'Label1.Text = "Data NOT Saved, Check Employee Code ..."
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub btn_Generate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Generate.Click
        Try
            ListBox1.Items.Clear()
            ListBox2.Items.Clear()
            con = conn.RET_CONN
            If con.State = ConnectionState.Closed Then con.Open()

            cmd_Cnt = New OleDbCommand("select count(*) from emp_mst where emp_code='" + txt_Staffno.Text + "'", con)
            If cmd_Cnt.ExecuteScalar() = 0 Then
                Label1.Text = "Employee Code NOT found..."
                Exit Sub
            End If

            da = New OleDbDataAdapter("select r.rdrloc_name,r.rdrloc_code,e.allowed from rdrloc_mst r,emp_rdr_alloc e where r.rdrloc_code=e.rdrloc_code and emp_code='" + txt_Staffno.Text + "' and e.allowed='Y' order by r.rdrloc_name", con)
            da.Fill(ds, "rdrloc_mst")
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    ListBox2.Items.Add(ds.Tables(0).Rows(i)(1).ToString + " = " + ds.Tables(0).Rows(i)(0).ToString)
                Next
            End If

            da1 = New OleDbDataAdapter("select rdrloc_name,rdrloc_code from rdrloc_mst where rdrloc_code not in(select r.rdrloc_code from rdrloc_mst r,emp_rdr_alloc e where r.rdrloc_code=e.rdrloc_code and emp_code='" + txt_Staffno.Text + "' and e.allowed='Y') order by rdrloc_name", con)
            da1.Fill(ds1, "rdrloc_mst")
            If ds1.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds1.Tables(0).Rows.Count - 1
                    ListBox1.Items.Add(ds1.Tables(0).Rows(i)(1).ToString + " = " + ds1.Tables(0).Rows(i)(0).ToString)
                Next
            End If

            cmd_Cnt.Dispose()
            da.Dispose()
            ds.Clear()
            ds.Dispose()
            da1.Dispose()
            ds1.Clear()
            ds1.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If ListBox1.Items.Count > 0 And ListBox1.SelectedIndex >= 0 Then
            ListBox2.Items.Add(ListBox1.Items(ListBox1.SelectedIndex))
            ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
            ListBox1.ClearSelection()
            ListBox2.ClearSelection()
        End If
    End Sub

    Protected Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ListBox2.Items.Count > 0 And ListBox2.SelectedIndex >= 0 Then
            ListBox1.Items.Add(ListBox2.Items(ListBox2.SelectedIndex))
            ListBox2.Items.RemoveAt(ListBox2.SelectedIndex)
            ListBox1.ClearSelection()
            ListBox2.ClearSelection()
        End If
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
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and rdrloc_code='" + str.ToString + "'"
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
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and rdrloc_code='" + str.ToString + "'"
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
                Final_O = Final_O + Ary_O(l) + ","
                Final_K = Final_K + Ary_K(l) + ","
                Final_N = Final_N + Ary_N(l) + ","
            Next
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

End Class