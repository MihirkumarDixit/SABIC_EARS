Imports System.Data.OleDb
Imports System.Data
Imports System.IO ' for the StreamWriter
'Imports System.Text ' for the UnicodeEncoding
'Imports EO.Web
'Imports System.Threading.Thread ' for thread
Imports System.Environment ' for client/server directory

Partial Class Ars_Process
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da, daa As OleDbDataAdapter
    Dim ds, dss As New DataSet
    Dim cmd As New OleDbCommand
    Dim c1 As Integer = 0
    Dim d As Date
    Dim d1 As Date

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim LstItm As New ListItem
        Try
            'Session.LCID = 2057
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                DEPT_NMFRM.Items.Clear()
                CTG_NMFRM.Items.Clear()
                EMP_FRM.Items.Clear()

                DEPT_NMFRM.Items.Add(" ")
                CTG_NMFRM.Items.Add(" ")
                EMP_FRM.Items.Add(" ")
                Dim days As Integer = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)
                Dim years As Integer = DateTime.Now.Year
                Dim y As Integer = years
                For y = years To years - 10 Step -1
                    cmb_year.Items.Add(y.ToString)
                Next
                Dim i As Integer = 0
                da = New OleDbDataAdapter("select COMP_NAME from COMP_MST order by COMP_NAME ASC", con)
                da.Fill(ds, "COMP_MST")
                c1 = ds.Tables("COMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    CMP_NAME.Items.Add(ds.Tables("COMP_MST").Rows(i)(0).ToString)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                Dim ds3 As New DataSet
                Dim da3 As OleDbDataAdapter = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_CODE ASC", con)
                da3.Fill(ds3, "DEPT_MST")
                c1 = ds3.Tables("DEPT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds3.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                    LstItm.Value = ds3.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                    DEPT_NMFRM.Items.Add(LstItm)
                Next
                ds3.Clear()
                ds3.Dispose()
                da3.Dispose()

                Dim ds5 As New DataSet
                Dim da5 As OleDbDataAdapter = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_CODE ASC", con)
                da5.Fill(ds5, "CATAGORY_MST")
                c1 = ds5.Tables("CATAGORY_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds5.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                    LstItm.Value = ds5.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                    CTG_NMFRM.Items.Add(LstItm)
                Next
                ds5.Clear()
                ds5.Dispose()
                da5.Dispose()

                Dim ds6 As New DataSet
                Dim da6 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE from EMP_MST order by EMP_CODE ASC", con)
                da6.Fill(ds6, "EMP_MST")
                c1 = ds6.Tables("EMP_MST").Rows.Count
                If EMP_FRM.SelectedItem.Text <> "" Then
                    For i = 0 To c1 - 1
                        LstItm = New ListItem
                        LstItm.Text = ds6.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                        LstItm.Value = ds6.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                        EMP_FRM.Items.Add(LstItm)
                    Next
                End If
                ds6.Clear()
                ds6.Dispose()
                da6.Dispose()

                Dim ds7 As New DataSet
                Dim da7 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE from EMP_MST order by EMP_CODE DESC", con)
                da7.Fill(ds7, "EMP_MST")
                c1 = ds7.Tables("EMP_MST").Rows.Count
                EMP_TO.Items.Add(" ")
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds7.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    LstItm.Value = ds7.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    EMP_TO.Items.Add(LstItm)
                Next
                ds7.Clear()
                ds7.Dispose()
                da7.Dispose()

                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub DEPT_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DEPT_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            If DEPT_NMFRM.SelectedItem.Text = " " Then
                DEPT_NMTO.Items.Clear()
            Else
                Dim s As String = DEPT_NMFRM.SelectedItem.Text
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_CODE DESC", con)
                da.Fill(ds, "DEPT_MST")
                c1 = ds.Tables("DEPT_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                    LstItm.Value = ds.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                    DEPT_NMTO.Items.Add(LstItm)
                Next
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

    Protected Sub EMP_FRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_FRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            EMP_TO.Items.Clear()
            If EMP_FRM.SelectedItem.Text <> " " Then
                Dim s As String = EMP_FRM.SelectedItem.Text
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                da = New OleDbDataAdapter("select EMP_CODE from EMP_MST order by EMP_CODE DESC", con)
                da.Fill(ds, "EMP_MST")
                c1 = ds.Tables("EMP_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    LstItm.Value = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    EMP_TO.Items.Add(LstItm)
                Next
                txtDisplay1.Text = ""
                txtDisplay1.Text = EMP_TO.SelectedItem.Text
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
            txtDisplay.Text = ""
            txtDisplay.Text = EMP_FRM.SelectedItem.Text
        Catch EX As Exception
            Response.Write("<script>alert('Error " + EX.Message + "')</script>")
        End Try

    End Sub

    Protected Sub CTG_NMFRM_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CTG_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            CTG_NMTO.Items.Clear()
            If CTG_NMFRM.SelectedItem.Text <> " " Then
                Dim s As String = CTG_NMFRM.SelectedItem.Text
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_CODE DESC", con)
                da.Fill(ds, "CATAGORY_MST")
                c1 = ds.Tables("CATAGORY_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                    LstItm.Value = ds.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                    CTG_NMTO.Items.Add(LstItm)
                Next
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

    Protected Sub btn_SelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SelectAll.Click
        Try
            EMP_FRM.SelectedIndex = 1
            EMP_FRM_SelectedIndexChanged(sender, e)
            DEPT_NMFRM.SelectedIndex = 1
            DEPT_NMFRM_SelectedIndexChanged(sender, e)
            CTG_NMFRM.SelectedIndex = 1
            CTG_NMFRM_SelectedIndexChanged(sender, e)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gen.Click
        Try
            Dim Acmd As OleDbCommand = New OleDbCommand
            Dim whr As String = ""
            Dim i As Integer = 0
            lbl_Info.Text = ""

            'FOR Employee Checking
            If EMP_FRM.SelectedItem.Text <> " " And EMP_TO.SelectedItem.Text <> " " Then
                If txtDisplay.Text <> " " And txtDisplay1.Text <> " " Then
                    Try
                        EMP_FRM.SelectedValue = txtDisplay.Text
                        EMP_TO.SelectedValue = txtDisplay1.Text
                    Catch ex As Exception
                        Response.Write("<script>alert('Select Proper Employee Code ...!!')</script>")
                        Exit Sub
                    End Try
                End If
                whr = whr + "EMP_CODE between '" + EMP_FRM.SelectedValue + "' and '" + EMP_TO.SelectedValue + "'"
            End If
            'For department Checking
            If DEPT_NMFRM.SelectedItem.Text <> " " And DEPT_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and DEPT_CODE between '" + DEPT_NMFRM.SelectedItem.Value + "' and '" + DEPT_NMTO.SelectedItem.Value + "'"
            End If
            'for category checking
            If CTG_NMFRM.SelectedItem.Text <> " " And CTG_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and '" + CTG_NMTO.SelectedItem.Value + "'"
            End If

            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            'da = New OleDbDataAdapter("select emp_code,emp_name,comp_code,loc_code,dept_code,ctg_code,grd_code,dsg_code,shift_pat_code,sec_code from emp_mst where " + whr.ToString + " and leave_date>=to_date(add_months(TO_DATE(sysdate),-1)) order by emp_code", con)
            da = New OleDbDataAdapter("select emp_code,emp_name,comp_code,loc_code,dept_code,ctg_code,grd_code,dsg_code,shift_pat_code,sec_code from emp_mst where " + whr.ToString + " and leave_date>=getdate() order by emp_code", con)
            da.Fill(ds, "EMP_MST")
            c1 = ds.Tables("EMP_MST").Rows.Count

            Dim MM As Integer = cmb_month.SelectedIndex.ToString() + 1
            For i = 0 To c1 - 1
                Acmd = New OleDbCommand("dbo.gen_muster " + ds.Tables("EMP_MST").Rows(i)("emp_code").ToString() + " , " + cmb_year.Text + "," + MM.ToString + " ", con)
                Acmd.ExecuteNonQuery()
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            Acmd.Dispose()
            con.Close()
            con.Dispose()
            lbl_Info.Text = "ARS Process Generated Successfully..."

        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Btn_Log_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Log.Click
        Try
            'Mehul latest Test Log CSV
            Btn_Log.Enabled = False

            'Mehul... Server side code...
            Dim filename As String = "C:\Log_Web" + "\" + "Log_" + CStr(Format(DateValue(Now), "dd-MMM-yyyy")) + ".txt"
            'Create Directory
            If Dir("C:\Log_Web", vbDirectory) = "" Then
                MkDir("C:\Log_Web")
            End If
            'Delete File Log
            File.Delete(filename)

            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            Dim fday As String = "01" + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text
            Dim days As String = DateTime.DaysInMonth(cmb_year.Text, cmb_month.SelectedIndex.ToString() + 1)
            Dim tday As String = days.ToString + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text

            da = New OleDbDataAdapter("select * from user_log where logdate between '" + fday.ToString + "' and '" + tday.ToString + "' order by logdate,logtime,loguser,logaction,logform", con)
            da.Fill(ds, "LOG")

            If ds.Tables(0).Rows.Count > 0 Then
                'Mehul... Server side code make text/excel file using this code...
                Export(filename, ds.Tables("LOG"))

                'Mehul... Client side code...
                Dim pathFile As String = Environment.GetFolderPath(SpecialFolder.MyComputer) + filename
                Dim file As New System.IO.FileInfo(pathFile)
                Response.Clear()
                Response.Charset = "UTF-8"
                Response.ContentEncoding = System.Text.Encoding.UTF8
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name)
                Response.AddHeader("Content-Length", file.Length.ToString)
                'Response.ContentType = "application/text" 'Mehul...it takes log of application form also.
                Response.ContentType = "text"
                Response.WriteFile(file.FullName)
                'Response.[End]()
            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
            Btn_Log.Enabled = True
        Catch ex As Exception
            lbl_Info.Text = ""
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Public Sub Export(ByVal path As String, ByVal table As DataTable)
        Dim output As New StreamWriter(path, False, UnicodeEncoding.Default)
        Dim delim As String

        'Mehul...Write out the header row
        delim = ""
        For Each col As DataColumn In table.Columns
            output.Write(delim)
            output.Write(col.ColumnName)
            delim = ","
        Next
        output.WriteLine()

        'Mehul...write out each data row
        For Each row As DataRow In table.Rows
            delim = ""
            For Each value As Object In row.ItemArray
                output.Write(delim)
                If TypeOf value Is String Then
                    output.Write(""""c) ' thats four double quotes and a c
                    output.Write(value)

                    output.Write(""""c) ' thats four double quotes and a c
                Else
                    output.Write(value)
                End If
                delim = ","
            Next
            output.WriteLine()
        Next
        output.Close()
        'MEHUL....Log CSV testing successfully done
    End Sub

    Protected Sub Btn_Bkp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Bkp.Click
        Try
            lbl_Info.Text = ""
            Btn_Bkp.Enabled = False
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            Dim ConnStr As String = ConfigurationManager.ConnectionStrings("ConnectionString2").ConnectionString.ToString   'Mehul
            'Dim ConnStr As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString.ToString    'MIHIR on 19-June-2014

            Dim filename As String = "C:\TimeOfficeBkp\Exp_" + CStr(Format(DateValue(Now), "dd-MMM-yyyy")) + ".bak"
            'Mehul...Create Directory
            If Dir("C:\TimeOfficeBkp", vbDirectory) = "" Then
                MkDir("C:\TimeOfficeBkp")
            End If
            'Mehul...Delete File Log
            File.Delete(filename)
            Dim ExpCmd As String = "backup database " + ConnStr + " to disk = N'c:\TimeOfficeBkp\Exp_" + CStr(Format(DateValue(Now), "dd-MMM-yyyy")) + ".bak' WITH NOFORMAT, NOINIT, NAME=N'vbdesk-Full Database Backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10"
            cmd = New OleDbCommand(ExpCmd, con)
            cmd.ExecuteNonQuery()
            Btn_Bkp.Enabled = True
            con.Close()
            con.Dispose()
            lbl_Info.Text = "Backup Created Successfully..."
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class