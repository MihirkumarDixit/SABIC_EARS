Imports System.Data.OleDb
Imports System.Data


Partial Class tran_emp_updt
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim da1 As New OleDbDataAdapter
    Dim ds1 As New DataSet
    Dim cmd, cmd2, cmd3 As OleDbCommand

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        START_DATE.SelectedDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                If Not Page.IsPostBack Then
                    KEYVAL.Items.Add("Select any")
                    KEYVAL.Items.Add("LOCATION")
                    KEYVAL.Items.Add("COMPANY")
                    KEYVAL.Items.Add("DEPARTMENT")
                    KEYVAL.Items.Add("DESIGNATION")
                    KEYVAL.Items.Add("CATEGORY")
                    KEYVAL.Items.Add("GRADE")
                    'KEYVAL.Items.Add("SECTION")
                    KEYVAL.Items.Add("AREA")
                    KEYVAL.Items.Add("SBU")
                End If
                Session("teb") = "emp_mst"
                Session("listqry") = "emp_code,loc_code,comp_code,dept_code,dsg_code,ctg_code,grd_code,sect_code"
                Session("prkey") = "EMP_CODE"
                Session("list") = "emp_code,loc_code,comp_code,dept_code,dsg_code,ctg_code,grd_code,sect_code"
                Session("page") = "tran_emp_updt.aspx"
            End If
            'Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub pgload()
        Dim i As Integer = 0
        Dim c As Integer = 0
        Try
            OLDVAL.Items.Clear()
            NEWVAL.Items.Clear()
            OLDVAL.Enabled = False
            con = conn.RET_CONN
            If con.State = ConnectionState.Closed Then con.Open()

            If KEYVAL.SelectedItem.Text = "LOCATION" Then
                da = New OleDbDataAdapter("select LOC_CODE from LOC_MST where LOC_CODE in (SELECT LOC_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "LOC_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_NAME ASC", con)
                da1.Fill(ds1, "LOC_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "COMPANY" Then
                da = New OleDbDataAdapter("select COMP_CODE from COMP_MST where COMP_CODE in (SELECT COMP_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "COMP_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST order by COMP_NAME ASC", con)
                da1.Fill(ds1, "COMP_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "DEPARTMENT" Then
                da = New OleDbDataAdapter("select DEPT_CODE from DEPT_MST where DEPT_CODE in (SELECT DEPT_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "DEPT_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_NAME ASC", con)
                da1.Fill(ds1, "DEPT_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "DESIGNATION" Then
                da = New OleDbDataAdapter("select DSG_CODE from DSG_MST where DSG_CODE in (SELECT DSG_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "DSG_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_NAME ASC", con)
                da1.Fill(ds1, "DSG_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "CATEGORY" Then
                da = New OleDbDataAdapter("select CTG_CODE from CATAGORY_MST where CTG_CODE in (SELECT CTG_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "CATAGORY_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST ORDER BY CTG_NAME ASC", con)
                da1.Fill(ds1, "CATAGORY_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "GRADE" Then
                da = New OleDbDataAdapter("select GRD_CODE from GRD_MST where GRD_CODE in (SELECT GRD_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "GRD_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_NAME ASC", con)
                da1.Fill(ds1, "GRD_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "SECTION" Then
                da = New OleDbDataAdapter("select SECT_CODE from SECT_MST where SECT_CODE in (SELECT SECT_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "SECT_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST ORDER BY SECT_NAME ASC", con)
                da1.Fill(ds1, "SECT_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "AREA" Then
                da = New OleDbDataAdapter("select AREA_CODE from AREA_MST where AREA_CODE in (SELECT AREA_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "AREA_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST ORDER BY AREA_NAME ASC", con)
                da1.Fill(ds1, "AREA_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString)
                Next

            ElseIf KEYVAL.SelectedItem.Text = "SBU" Then
                da = New OleDbDataAdapter("select SBU_CODE from SBU_MST where SBU_CODE in (SELECT SBU_CODE FROM EMP_MST WHERE EMP_CODE = '" + EMP_CODE.Text + "')", con)
                da.Fill(ds, "SBU_MST")
                OLDVAL.Items.Add(ds.Tables(0).Rows(0)(0).ToString)

                da1 = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST ORDER BY SBU_NAME ASC", con)
                da1.Fill(ds1, "SBU_MST")
                c = ds1.Tables(0).Rows.Count
                For i = 0 To c - 1
                    NEWVAL.Items.Add(ds1.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString)
                Next

            End If



            ds.Clear()
            ds.Dispose()
            da.Dispose()
            ds1.Clear()
            ds1.Dispose()
            da1.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Label1.Text = "Enter the Employee Code."
        End Try
    End Sub

    Protected Sub KEYVAL_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles KEYVAL.SelectedIndexChanged
        Label1.Text = ""
        pgload()
    End Sub

    Protected Sub EMP_CODE_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_CODE.TextChanged
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            EMP_NAME.Text = ""
            da = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST where EMP_CODE ='" + EMP_CODE.Text + "'", con)
            da.Fill(ds, "EMP_MST")
            If ds.Tables(0).Rows.Count > 0 Then
                EMP_NAME.Text = ds.Tables("EMP_MST").Rows(0)("EMP_NAME").ToString
                Label1.Text = ""
            Else
                Label1.Text = "No Record Found"
            End If
        Catch ex As Exception
            'Label1.Text = "No Record Found"
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save.Click
        Dim i As Integer = 0
        Dim Key_Val As String = ""
        'Dim dt As Date
        Dim Str2, Str3 As String
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'MEHUL
            'If START_DATE.SelectedDate.Date < System.DateTime.Today.Date Then
            'dt = Date.Now.Date
            'Else
            Dim dt As Date = START_DATE.SelectedDate.ToString
            'End If
            If KEYVAL.SelectedItem.Text = "LOCATION" Then
                Key_Val = "LOC"
                Str2 = "update EMP_MST set loc_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set loc_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "COMPANY" Then
                Key_Val = "COMP"
                Str2 = "update EMP_MST set comp_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set comp_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "DEPARTMENT" Then
                Key_Val = "DEPT"
                Str2 = "update EMP_MST set dept_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set dept_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "DESIGNATION" Then
                Key_Val = "DSG"
                Str2 = "update EMP_MST set dsg_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set dsg_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "CATEGORY" Then
                Key_Val = "CTG"
                Str2 = "update EMP_MST set ctg_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set ctg_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "GRADE" Then
                Key_Val = "GRD"
                Str2 = "update EMP_MST set grd_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set grd_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "SECTION" Then
                Key_Val = "SECT"
                Str2 = "update EMP_MST set sec_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set sec_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "AREA" Then
                Key_Val = "AREA"
                Str2 = "update EMP_MST set AREA_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set AREA_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            ElseIf KEYVAL.SelectedItem.Text = "SBU" Then
                Key_Val = "SBU"
                Str2 = "update EMP_MST set SBU_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "'"
                Str3 = "update PUNCHRECORD set SBU_code='" + NEWVAL.SelectedItem.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE>='" + dt.ToString("dd-MMM-yyyy") + "'"
            Else
                Label1.Text = "Select Change Value Please..."
                Exit Sub
            End If

            cmd = New OleDbCommand("insert into EMP_TRAN(EMP_CODE,START_DATE,OLDVAL,NEWVAL,KEYVAL) values ('" + EMP_CODE.Text + "','" + dt.ToString("dd-MMM-yyyy") + "','" + OLDVAL.SelectedItem.Text + "','" + NEWVAL.SelectedItem.Value + "','" + Key_Val.ToString + "')", con)
            cmd2 = New OleDbCommand(Str2, con)
            cmd3 = New OleDbCommand(Str3, con)
            Try
                i = cmd.ExecuteNonQuery()
                i += cmd2.ExecuteNonQuery()
                i += cmd3.ExecuteNonQuery()
            Catch ex As Exception
            End Try
            If i > 0 Then
                Label1.Text = "Your Updation save Successfully"
            End If

            'USER_LOG ...mehul
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','edit','" + Key_Val.ToString + "','" + OLDVAL.SelectedItem.Text + "','" + NEWVAL.SelectedItem.Value + "')", con)
            Try
                Cmd_Log.ExecuteNonQuery()
            Catch ex As Exception
            End Try
            Cmd_Log.Dispose()
            'USER_LOG ...mehul

            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub Revert_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Revert.Click
        Try
            EMP_CODE.Text = ""
            EMP_NAME.Text = ""
            START_DATE.SelectedDate = Date.Now.ToString
            KEYVAL.SelectedItem.Text = "Select Any"
            OLDVAL.SelectedIndex = 0
            NEWVAL.SelectedIndex = 0
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        Response.Redirect("Menu.aspx")
    End Sub

End Class
