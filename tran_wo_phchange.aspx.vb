Imports System.Data.OleDb
Imports System.Data

Partial Class tran_wo_phchange
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As OleDbCommand
    Dim cmd1 As OleDbCommand
    Dim c1 As Integer = 0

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
        OFFDATE.SelectedDate = Now.Date.ToString
        CHANGEDATE.SelectedDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "punchrecord"
                Session("listqry") = "emp_code,punchdate,schstatus,schsft,schshift,shift_code,phwo,half1,half2,musthalf1,musthalf2"
                Session("prkey") = "EMP_CODE"
                Session("list") = "emp_code,punchdate,schstatus,schsft,schshift,shift_code,phwo,half1,half2,musthalf1,musthalf2"
                Session("page") = "tran_wo_phchange.aspx"
            End If

            If Session("utype") = "S" Then
                ALL.Enabled = True
                SELRNG.Enabled = True
                Manual.Enabled = True
            ElseIf Session("utype") = "D" Then
                ALL.Enabled = False
                SELRNG.Enabled = False
                Manual.Enabled = False
                ALL.Checked = False
                SELEMP.Checked = True
                If Not IsPostBack Then
                    RadioButton5_CheckedChanged(sender, e)
                End If

            End If

        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub RadioButton3_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ALL.CheckedChanged
        Try
            Label1.Text = ""
            MultiView1.Visible = False
            blank()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub RadioButton4_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SELRNG.CheckedChanged
        Try
            Label1.Text = ""
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 0
            blank()
            ld()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub RadioButton5_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SELEMP.CheckedChanged
        Try
            Label1.Text = ""
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 1
            Call GV_Fill()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Manual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Manual.CheckedChanged
        Try
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub GV_Fill()
        'mehul
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        If Session("utype") = "S" Then
            da = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME FROM EMP_MST order by EMP_CODE asc", con)
        ElseIf Session("utype") = "D" Then
            da = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME FROM EMP_MST where officer1 = '" + Session("USER_NAME") + "' or officer2='" + Session("USER_NAME") + "' order by EMP_CODE asc", con)
        End If

        'da = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME FROM EMP_MST order by EMP_CODE asc", con)
        da.Fill(ds, "EMP_MST")
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            GV.DataBind()
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'end mehul
    End Sub

    Protected Sub Change1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Change1.Click
        Dim whr As String = ""
        Dim i, j, k, l As Long
        Dim Str As String = ""
        Dim Str1 As String = ""
        Dim Dt_Off, Dt_Change As Date
        Label1.Text = ""
        Try
            'MEHUL START
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            Dt_Off = OFFDATE.SelectedDate.ToString
            Dt_Change = CHANGEDATE.SelectedDate.ToString

            If ALL.Checked = True Then

                Dim da1, da2 As New OleDbDataAdapter
                Dim ds1, ds2 As New DataSet
                If Session("utype") = "S" Then

                    da1 = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where PUNCHDATE='" + Dt_Off.ToString("dd-MMM-yyyy") + "' order by EMP_CODE", con)
                    'Dim ds1 As New DataSet
                    da1.Fill(ds1, "PUNCHRECORD")
                    k = ds1.Tables("PUNCHRECORD").Rows.Count

                    da2 = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' order by EMP_CODE", con)
                    'Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")

                ElseIf Session("utype") = "D" Then

                    da1 = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where PUNCHDATE='" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE in ( select emp_code from emp_mst where officer1 = '" + Session("USER_NAME") + "' or officer2='" + Session("USER_NAME") + "' ) order by EMP_CODE", con)
                    'Dim ds1 As New DataSet
                    da1.Fill(ds1, "PUNCHRECORD")
                    k = ds1.Tables("PUNCHRECORD").Rows.Count

                    da2 = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE in ( select emp_code from emp_mst where officer1 = '" + Session("USER_NAME") + "' or officer2='" + Session("USER_NAME") + "' )  order by EMP_CODE", con)
                    'Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")

                End If


                'Dim da1 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where PUNCHDATE='" + Dt_Off.ToString("dd-MMM-yyyy") + "' order by EMP_CODE", con)
                'Dim ds1 As New DataSet
                'da1.Fill(ds1, "PUNCHRECORD")
                'k = ds1.Tables("PUNCHRECORD").Rows.Count

                'Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' order by EMP_CODE", con)
                'Dim ds2 As New DataSet
                'da2.Fill(ds2, "PUNCHRECORD")

                If WO.Checked = True Then
                    For l = 0 To k - 1
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT = '' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString + "'"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE") + "'"
                        'before update Log
                        Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd = New OleDbCommand(Str, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        'before update Log
                        Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd1 = New OleDbCommand(Str1, con)
                        j += cmd1.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                    Next
                ElseIf PH.Checked = True Then
                    For l = 0 To k - 1
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y',SCHSHIFT = '' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString + "'"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString + "'"
                        'before update Log
                        Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd = New OleDbCommand(Str, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        'before update Log
                        Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd1 = New OleDbCommand(Str1, con)
                        j += cmd1.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                    Next
                End If
                ds1.Clear()
                ds1.Dispose()
                da1.Dispose()
                ds2.Clear()
                ds2.Dispose()
                da2.Dispose()

            ElseIf SELRNG.Checked = True Then

                If DEPT_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + "and DEPT_CODE between '" + DEPT_NMFRM.SelectedItem.Value + "' and '" + DEPT_NMTO.SelectedItem.Value + "'"
                End If

                If DSG_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and DSG_CODE between '" + DSG_NMFRM.SelectedItem.Value + "' and '" + DSG_NMTO.SelectedItem.Value + "'"
                End If

                If CTG_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and '" + CTG_NMTO.SelectedItem.Value + "'"
                End If

                'If SEC_NMFRM.SelectedItem.Text <> " " Then
                '    whr = whr + " and SECT_CODE between '" + SEC_NMFRM.SelectedItem.Value + "' and '" + SEC_NMTO.SelectedItem.Value + "'"
                'End If

                If AREA_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and AREA_CODE between '" + AREA_NMFRM.SelectedItem.Value + "' and '" + AREA_NMTO.SelectedItem.Value + "'"
                End If

                If SBU_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and SBU_CODE between '" + SBU_NMFRM.SelectedItem.Value + "' and '" + SBU_NMTO.SelectedItem.Value + "'"
                End If

                If GRD_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and GRD_CODE between '" + GRD_NMFRM.SelectedItem.Value + "' and '" + GRD_NMTO.SelectedItem.Value + "'"
                End If

                Dim da1 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where PUNCHDATE='" + Dt_Off.ToString("dd-MMM-yyyy") + "' " + whr.ToString + " order by EMP_CODE", con)
                Dim ds1 As New DataSet
                da1.Fill(ds1, "PUNCHRECORD")
                k = ds1.Tables("PUNCHRECORD").Rows.Count

                Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' " + whr.ToString + " order by EMP_CODE", con)
                Dim ds2 As New DataSet
                da2.Fill(ds2, "PUNCHRECORD")

                If WO.Checked = True Then
                    For l = 0 To k - 1
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT = '' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString + "'" + whr.ToString
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL, SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString + "'" + whr.ToString
                        'before update Log
                        Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd = New OleDbCommand(Str, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        'before update Log
                        Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd1 = New OleDbCommand(Str1, con)
                        j += cmd1.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                    Next
                ElseIf PH.Checked = True Then
                    For l = 0 To k - 1
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y',SCHSHIFT = '' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + ds2.Tables(0).Rows(l)("EMP_CODE").ToString + "'" + whr.ToString
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL, SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + ds2.Tables(0).Rows(l)("EMP_CODE").ToString + "'" + whr.ToString
                        'before update Log
                        Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd = New OleDbCommand(Str, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        'before update Log
                        Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                        cmd1 = New OleDbCommand(Str1, con)
                        j += cmd1.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), ds2.Tables("PUNCHRECORD").Rows(l)("EMP_CODE").ToString)
                        '
                    Next
                End If
                ds1.Clear()
                ds1.Dispose()
                da1.Dispose()
                ds2.Clear()
                ds2.Dispose()
                da2.Dispose()

            ElseIf SELEMP.Checked = True Then

                For Each row As GridViewRow In GV.Rows
                    Dim cb As CheckBox = row.FindControl("chk")

                    If cb IsNot Nothing AndAlso cb.Checked Then

                        Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + row.Cells(1).Text + "'", con)
                        Dim ds2 As New DataSet

                        da2.Fill(ds2, "PUNCHRECORD")
                        If WO.Checked = True Then
                            Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + row.Cells(1).Text + "'"
                            Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL, SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(0)("SCHSHIFT").ToString + "',SCHSFT = '" + ds2.Tables("PUNCHRECORD").Rows(0)("SCHSHIFT").ToString + "',MANENT='Y'  WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + row.Cells(1).Text + "'"
                        ElseIf PH.Checked = True Then
                            Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + row.Cells(1).Text + "'"
                            Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + row.Cells(1).Text + "'"
                        End If
                        'before update Log
                        Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), row.Cells(1).Text)
                        '
                        cmd = New OleDbCommand(Str, con)
                        i += cmd.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), row.Cells(1).Text)
                        '
                        'before update Log
                        Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), row.Cells(1).Text)
                        '
                        cmd1 = New OleDbCommand(Str1, con)
                        j += cmd1.ExecuteNonQuery()
                        'before after Log
                        Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), row.Cells(1).Text)
                        '
                        row.Cells(1).ForeColor = Drawing.Color.Blue
                        row.Cells(2).ForeColor = Drawing.Color.Blue
                        ds2.Clear()
                        ds2.Dispose()
                        da2.Dispose()
                    End If
                    cb.Checked = False
                Next

            ElseIf Manual.Checked = True Then

                If txt_EmpCode1.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode1.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode1.Text + "'  AND '" + txt_EmpCode1.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode1.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode1.Text + "' AND '" + txt_EmpCode1.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode1.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode1.Text + "' AND '" + txt_EmpCode1.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode1.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode1.Text + "' AND '" + txt_EmpCode1.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode1.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode1.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode1.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode1.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode1.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode1.Text = ""
                End If

                If txt_EmpCode2.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode2.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode2.Text + "'  AND '" + txt_EmpCode2.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode2.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode2.Text + "' AND '" + txt_EmpCode2.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode2.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode2.Text + "' AND '" + txt_EmpCode2.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode2.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode2.Text + "' AND '" + txt_EmpCode2.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode2.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode2.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode2.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode2.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode2.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode2.Text = ""
                End If

                If txt_EmpCode3.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode3.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode3.Text + "'  AND '" + txt_EmpCode3.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode3.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode3.Text + "' AND '" + txt_EmpCode3.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode3.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode3.Text + "' AND '" + txt_EmpCode3.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode3.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode3.Text + "' AND '" + txt_EmpCode3.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode3.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode3.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode3.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode3.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode3.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode3.Text = ""
                End If

                If txt_EmpCode4.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode4.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode4.Text + "'  AND '" + txt_EmpCode4.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode4.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode4.Text + "' AND '" + txt_EmpCode4.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode4.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode4.Text + "' AND '" + txt_EmpCode4.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode4.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode4.Text + "' AND '" + txt_EmpCode4.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode4.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode4.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode4.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode4.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode4.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode4.Text = ""
                End If

                If txt_EmpCode5.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode5.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode5.Text + "'  AND '" + txt_EmpCode5.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode5.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode5.Text + "' AND '" + txt_EmpCode5.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode5.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode5.Text + "' AND '" + txt_EmpCode5.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode5.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode5.Text + "' AND '" + txt_EmpCode5.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode5.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode5.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode5.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode5.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode5.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode5.Text = ""
                End If

                If txt_EmpCode6.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode6.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode6.Text + "'  AND '" + txt_EmpCode6.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode6.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode6.Text + "' AND '" + txt_EmpCode6.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode6.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode6.Text + "' AND '" + txt_EmpCode6.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode6.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode6.Text + "' AND '" + txt_EmpCode6.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode6.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode6.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode6.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode6.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode6.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode6.Text = ""
                End If

                If txt_EmpCode7.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode7.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode7.Text + "'  AND '" + txt_EmpCode7.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode7.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode7.Text + "' AND '" + txt_EmpCode7.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode7.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode7.Text + "' AND '" + txt_EmpCode7.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode7.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode7.Text + "' AND '" + txt_EmpCode7.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode7.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode7.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode7.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode7.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode7.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode7.Text = ""
                End If

                If txt_EmpCode8.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode8.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode8.Text + "'  AND '" + txt_EmpCode8.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode8.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode8.Text + "' AND '" + txt_EmpCode8.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode8.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode8.Text + "' AND '" + txt_EmpCode8.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode8.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode8.Text + "' AND '" + txt_EmpCode8.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode8.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode8.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode8.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode8.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode8.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode8.Text = ""
                End If

                If txt_EmpCode9.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode9.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode9.Text + "'  AND '" + txt_EmpCode9.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode9.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode9.Text + "' AND '" + txt_EmpCode9.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode9.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode9.Text + "' AND '" + txt_EmpCode9.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode9.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode9.Text + "' AND '" + txt_EmpCode9.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode9.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode9.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode9.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode9.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode9.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode9.Text = ""
                End If

                If txt_EmpCode10.Text <> "" Then
                    Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select EMP_CODE,isnull(SCHSHIFT,'') as SCHSHIFT from PUNCHRECORD where PUNCHDATE='" + Dt_Change.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode10.Text + "'", con)
                    Dim ds2 As New DataSet
                    da2.Fill(ds2, "PUNCHRECORD")
                    If WO.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='WO',SCHSTAT='WO',HALF1='WO',HALF2='WO',MUSTHALF1='WO',MUSTHALF2='WO',PHWO = 'Y',SCHSHIFT=NULL,SCHSFT=NULL WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode10.Text + "'  AND '" + txt_EmpCode10.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode10.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode10.Text + "' AND '" + txt_EmpCode10.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode10.Text + "')"
                    ElseIf PH.Checked = True Then
                        Str = "update PUNCHRECORD set SCHSTATUS='PH',SCHSTAT='PH',HALF1='PH',HALF2='PH',MUSTHALF1='PH',MUSTHALF2='PH',PHWO = 'Y' WHERE PUNCHDATE = '" + Dt_Change.ToString("dd-MMM-yyyy") + "' and (SCHSTATUS is null or SCHSTATUS='') and EMP_CODE = '" + txt_EmpCode10.Text + "' AND '" + txt_EmpCode10.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode10.Text + "')"
                        Str1 = "update PUNCHRECORD set SCHSTATUS=NULL,SCHSTAT=NULL,PHWO=NULL,SCHSFT='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SHIFT_CODE='" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',SCHSHIFT = '" + ds2.Tables("PUNCHRECORD").Rows(l)("SCHSHIFT").ToString + "',MANENT='Y' WHERE PUNCHDATE = '" + Dt_Off.ToString("dd-MMM-yyyy") + "' and EMP_CODE = '" + txt_EmpCode10.Text + "' AND '" + txt_EmpCode10.Text + "' in (select emp_code from emp_mst where emp_code='" + txt_EmpCode10.Text + "')"
                    End If
                    'before update Log
                    Call Log_before_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode10.Text)
                    '
                    cmd = New OleDbCommand(Str, con)
                    i += cmd.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Change.ToString("dd-MMM-yyyy"), txt_EmpCode10.Text)
                    '
                    'before update Log
                    Call Log_before_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode10.Text)
                    '
                    cmd1 = New OleDbCommand(Str1, con)
                    j += cmd1.ExecuteNonQuery()
                    'before after Log
                    Call Log_after_Update(Dt_Off.ToString("dd-MMM-yyyy"), txt_EmpCode10.Text)
                    '
                    ds2.Clear()
                    ds2.Dispose()
                    da2.Dispose()
                    If i > 0 Or j > 0 Then txt_EmpCode10.Text = ""
                End If

            End If
            If i > 0 Or j > 0 Then
                Label1.Text = "Change Successfully Done ..."
            Else
                Label1.Text = "Data NOT Saved ..."
            End If

            cmd.Dispose()
            cmd1.Dispose()
            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub ld()
        'MEHUL START
        Dim LstItm As New ListItem
        Dim i As Integer = 0
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            CMP_NAME.Items.Add(" ")
            LOC_NAME.Items.Add(" ")
            DEPT_NMFRM.Items.Add(" ")
            DSG_NMFRM.Items.Add(" ")
            CTG_NMFRM.Items.Add(" ")
            SEC_NMFRM.Items.Add(" ")
            GRD_NMFRM.Items.Add(" ")
            AREA_NMFRM.Items.Add(" ")
            SBU_NMFRM.Items.Add(" ")

            da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST order by COMP_NAME asc", con)
            da.Fill(ds, "COMP_MST")
            c1 = ds.Tables("COMP_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds.Tables("COMP_MST").Rows(i)("COMP_NAME").ToString
                LstItm.Value = ds.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString
                CMP_NAME.Items.Add(LstItm)
            Next
            ds.Clear()
            ds.Dispose()
            da.Dispose()

            Dim ds1 As New DataSet
            Dim da1 As OleDbDataAdapter = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_NAME ASC", con)
            da1.Fill(ds1, "LOC_MST")
            c1 = ds1.Tables("LOC_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds1.Tables("LOC_MST").Rows(i)("LOC_NAME").ToString
                LstItm.Value = ds1.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString
                LOC_NAME.Items.Add(LstItm)
            Next
            ds1.Clear()
            ds1.Dispose()
            da1.Dispose()

            Dim ds2 As New DataSet
            Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_NAME ASC", con)
            da2.Fill(ds2, "DSG_MST")
            c1 = ds2.Tables("DSG_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds2.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                LstItm.Value = ds2.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                DSG_NMFRM.Items.Add(LstItm)
            Next
            ds2.Clear()
            ds2.Dispose()
            da2.Dispose()

            Dim ds3 As New DataSet
            Dim da3 As OleDbDataAdapter = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_NAME ASC", con)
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

            Dim ds4 As New DataSet
            Dim da4 As OleDbDataAdapter = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_NAME ASC", con)
            da4.Fill(ds4, "CATAGORY_MST")
            c1 = ds4.Tables("CATAGORY_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds4.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                LstItm.Value = ds4.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                CTG_NMFRM.Items.Add(LstItm)
            Next
            ds4.Clear()
            ds4.Dispose()
            da4.Dispose()

            Dim ds5 As New DataSet
            Dim da5 As OleDbDataAdapter = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_NAME ASC", con)
            da5.Fill(ds5, "SECT_MST")
            c1 = ds5.Tables("SECT_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds5.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                LstItm.Value = ds5.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                SEC_NMFRM.Items.Add(LstItm)
            Next
            ds5.Clear()
            ds5.Dispose()
            da5.Dispose()

            Dim ds6 As New DataSet
            Dim da6 As OleDbDataAdapter = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_NAME ASC", con)
            da6.Fill(ds6, "GRD_MST")
            c1 = ds6.Tables("GRD_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds6.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                LstItm.Value = ds6.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                GRD_NMFRM.Items.Add(LstItm)
            Next
            ds6.Clear()
            ds6.Dispose()
            da6.Dispose()


            Dim ds7 As New DataSet
            Dim da7 As OleDbDataAdapter = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_NAME ASC", con)
            da7.Fill(ds7, "AREA_MST")
            c1 = ds7.Tables("AREA_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds7.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                LstItm.Value = ds7.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                AREA_NMFRM.Items.Add(LstItm)
            Next
            ds7.Clear()
            ds7.Dispose()
            da7.Dispose()

            Dim ds8 As New DataSet
            Dim da8 As OleDbDataAdapter = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_NAME ASC", con)
            da8.Fill(ds8, "SBU_MST")
            c1 = ds8.Tables("SBU_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds8.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                LstItm.Value = ds8.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                SBU_NMFRM.Items.Add(LstItm)
            Next
            ds8.Clear()
            ds8.Dispose()
            da8.Dispose()


            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub DEPT_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DEPT_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            DEPT_NMTO.Items.Clear()
            If DEPT_NMFRM.SelectedItem.Text = " " Then
                DEPT_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST where DEPT_CODE between'" + DEPT_NMFRM.SelectedItem.Value + "' and 'select DEPT_CODE from DEPT_MST order by DEPT_NAME asc' order by DEPT_NAME desc", con)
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

    Protected Sub DSG_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DSG_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            DSG_NMTO.Items.Clear()
            If DSG_NMFRM.SelectedItem.Text = " " Then
                DSG_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If

                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST where DSG_CODE between '" + DSG_NMFRM.SelectedItem.Value + "' and 'select DSG_CODE from DSG_MST order by DSG_NAME asc' order by DSG_NAME desc", con)
                da.Fill(ds, "DSG_MST")
                c1 = ds.Tables("DSG_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                    LstItm.Value = ds.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                    DSG_NMTO.Items.Add(LstItm)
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

    Protected Sub CTG_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CTG_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            CTG_NMTO.Items.Clear()
            If CTG_NMFRM.SelectedItem.Text = " " Then
                CTG_NMTO.Items.Clear()
            Else
                Dim s As String = CTG_NMFRM.SelectedItem.Text
                con = conn.RET_CONN()
                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST where CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and 'select CTG_CODE from CATAGORY_MST order by CTG_NAME asc' order by CTG_NAME desc", con)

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

    Protected Sub SEC_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SEC_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            SEC_NMTO.Items.Clear()
            If SEC_NMFRM.SelectedItem.Text = " " Then
                SEC_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST where SECT_CODE between '" + SEC_NMFRM.SelectedItem.Value + "' and 'select SECT_CODE from SECT_MST order by SECT_NAME asc' order by SECT_NAME desc", con)
                da.Fill(ds, "SECT_MST")
                c1 = ds.Tables("SECT_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                    LstItm.Value = ds.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                    SEC_NMTO.Items.Add(LstItm)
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

    Protected Sub GRD_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GRD_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            GRD_NMTO.Items.Clear()
            If GRD_NMFRM.SelectedItem.Text = " " Then
                GRD_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If

                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST where GRD_CODE between'" + GRD_NMFRM.SelectedItem.Value + "' and 'select GRD_CODE from GRD_MST order by GRD_NAME asc' order by GRD_NAME desc", con)
                da.Fill(ds, "GRD_MST")
                c1 = ds.Tables("GRD_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                    LstItm.Value = ds.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                    GRD_NMTO.Items.Add(LstItm)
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

    Protected Sub blank()
        CMP_NAME.Items.Clear()
        LOC_NAME.Items.Clear()
        DEPT_NMFRM.Items.Clear()
        DEPT_NMTO.Items.Clear()
        DSG_NMFRM.Items.Clear()
        DSG_NMTO.Items.Clear()
        CTG_NMFRM.Items.Clear()
        CTG_NMTO.Items.Clear()
        SEC_NMFRM.Items.Clear()
        SEC_NMTO.Items.Clear()
        GRD_NMFRM.Items.Clear()
        GRD_NMTO.Items.Clear()
        AREA_NMFRM.Items.Clear()
        AREA_NMTO.Items.Clear()
        SBU_NMFRM.Items.Clear()
        SBU_NMTO.Items.Clear()
    End Sub

    Private Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV.PageIndexChanging
        'MEHUL START
        Label1.Text = ""
        GV.PageIndex = e.NewPageIndex
        Call GV_Fill()
        'MEHUL END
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

    Private Sub AREA_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles AREA_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            AREA_NMTO.Items.Clear()
            If AREA_NMFRM.SelectedItem.Text = " " Then
                AREA_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST where AREA_CODE between '" + AREA_NMFRM.SelectedItem.Value + "' and (select top 1 AREA_CODE from AREA_MST order by AREA_CODE DESC) order by AREA_CODE desc", con)
                da.Fill(ds, "AREA_MST")
                c1 = ds.Tables("AREA_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                    LstItm.Value = ds.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                    AREA_NMTO.Items.Add(LstItm)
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

    Private Sub SBU_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SBU_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            SBU_NMTO.Items.Clear()
            If SBU_NMFRM.SelectedItem.Text = " " Then
                SBU_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST where SBU_CODE between '" + SBU_NMFRM.SelectedItem.Value + "' and (select top 1 SBU_CODE from SBU_MST order by SBU_CODE DESC) order by SBU_CODE desc", con)
                da.Fill(ds, "SBU_MST")
                c1 = ds.Tables("SBU_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                    LstItm.Value = ds.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                    SBU_NMTO.Items.Add(LstItm)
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
End Class