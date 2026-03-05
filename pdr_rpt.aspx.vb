Imports System.Data.OleDb
Imports System.Data

Partial Class pdr_rpt
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    ReadOnly conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim c1 As Integer = 0

    'Dim cmd As OleDbCommand
    'Dim d As Date
    'Dim d1 As Date

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        frm_dt.SelectedDate = Now.Date.ToString
        frm_dt.MaxValidDate = Now.Date.ToString
        to_dt.SelectedDate = Now.Date.ToString
        to_dt.MaxValidDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim LstItm As New ListItem
        Try
            'Session.LCID = 2057
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                Label1.Text = Session("MenuItem").ToString
                If Session("MenuItem").ToString = "Employee In Same Shift" Then
                    Label3.Visible = False
                    Label2.Visible = False
                    Label4.Visible = False
                    frm_dt.Visible = False
                    to_dt.Visible = False
                    Label5.Visible = True
                    Label6.Visible = True
                    cmb_month.Visible = True
                    cmb_year.Visible = True
                ElseIf Session("MenuItem").ToString = "Consoledated Summary" Then
                    Label5.Visible = True
                    Label6.Visible = True
                    cmb_month.Visible = True
                    cmb_year.Visible = True
                    Label3.Visible = False
                    Label2.Visible = False
                    Label4.Visible = False
                    frm_dt.Visible = False
                    to_dt.Visible = False
                ElseIf Session("MenuItem").ToString = "Chronic Absentism" Then
                    Label3.Visible = False
                    Label2.Visible = False
                    to_dt.Visible = False

                ElseIf Session("MenuItem").ToString = "Total Men Working Hours" Then
                    Label5.Visible = True
                    Label6.Visible = True
                    cmb_month.Visible = True
                    cmb_year.Visible = True
                    Label3.Visible = False
                    Label2.Visible = False
                    Label4.Visible = False
                    frm_dt.Visible = False
                    to_dt.Visible = False

                ElseIf Session("MenuItem").ToString = "Leave Wise Report" Then
                    Label5.Visible = True
                    Label6.Visible = True
                    cmb_month.Visible = True
                    cmb_year.Visible = True
                    Label3.Visible = False
                    Label2.Visible = False
                    Label4.Visible = False
                    frm_dt.Visible = False
                    to_dt.Visible = False
                    lbl_leave.Visible = True
                    DDL_LEAVE.Visible = True

                ElseIf Session("MenuItem").ToString = "Schedule Not Found" Then
                    Label5.Visible = True
                    Label6.Visible = True
                    cmb_month.Visible = True
                    cmb_year.Visible = True
                    Label3.Visible = False
                    Label2.Visible = False
                    Label4.Visible = False
                    frm_dt.Visible = False
                    to_dt.Visible = False
                    lbl_leave.Visible = False
                    DDL_LEAVE.Visible = False
                    EMP_TO.Enabled = False
                    EMP_FRM.Enabled = False
                    txtDisplay.Enabled = False
                    txtDisplay1.Enabled = False


                Else
                    cmb_month.Visible = False
                    cmb_year.Visible = False
                End If

                LOC_NAME.Items.Clear()
                DEPT_NMFRM.Items.Clear()
                DSG_NMFRM.Items.Clear()
                GRD_NMFRM.Items.Clear()
                CTG_NMFRM.Items.Clear()
                EMP_FRM.Items.Clear()
                SEC_NMFRM.Items.Clear()
                AREA_NMFRM.Items.Clear()
                SBU_NMFRM.Items.Clear()
                DDL_LEAVE.Items.Clear()

                LOC_NAME.Items.Add(" ")
                DEPT_NMFRM.Items.Add(" ")
                DSG_NMFRM.Items.Add(" ")
                GRD_NMFRM.Items.Add(" ")
                CTG_NMFRM.Items.Add(" ")
                EMP_FRM.Items.Add(" ")
                SEC_NMFRM.Items.Add(" ")
                AREA_NMFRM.Items.Add(" ")
                SBU_NMFRM.Items.Add(" ")
                'DDL_LEAVE.Items.Add(" ")

                Dim days As Integer = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)
                Dim years As Integer = DateTime.Now.Year
                Dim y As Integer = years
                For y = years To years - 10 Step -1
                    cmb_year.Items.Add(y.ToString)
                Next
                Dim i As Integer = 0
                da = New OleDbDataAdapter("select COMP_NAME from COMP_MST order by COMP_CODE ASC", con)
                da.Fill(ds, "COMP_MST")
                c1 = ds.Tables("COMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    CMP_NAME.Items.Add(ds.Tables("COMP_MST").Rows(i)(0).ToString)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                Dim ds1 As New DataSet
                Dim da1 As OleDbDataAdapter = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_CODE ASC", con)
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
                Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_CODE ASC", con)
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

                Dim ds4 As New DataSet
                Dim da4 As OleDbDataAdapter = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_CODE ASC", con)
                da4.Fill(ds4, "GRD_MST")
                c1 = ds4.Tables("GRD_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds4.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                    LstItm.Value = ds4.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                    GRD_NMFRM.Items.Add(LstItm)
                Next
                ds4.Clear()
                ds4.Dispose()
                da4.Dispose()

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

                Dim ds8 As New DataSet
                Dim da8 As OleDbDataAdapter = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_CODE ASC", con)
                da8.Fill(ds8, "SECT_MST")
                c1 = ds8.Tables("SECT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds8.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                    LstItm.Value = ds8.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                    SEC_NMFRM.Items.Add(LstItm)
                Next
                ds8.Clear()
                ds8.Dispose()
                da8.Dispose()

                Dim ds9 As New DataSet
                Dim da9 As OleDbDataAdapter = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_CODE ASC", con)
                da9.Fill(ds9, "AREA_MST")
                c1 = ds9.Tables("AREA_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds9.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                    LstItm.Value = ds9.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                    AREA_NMFRM.Items.Add(LstItm)
                Next
                ds9.Clear()
                ds9.Dispose()
                da9.Dispose()

                Dim ds10 As New DataSet
                Dim da10 As OleDbDataAdapter = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_CODE ASC", con)
                da10.Fill(ds10, "SBU_MST")
                c1 = ds10.Tables("SBU_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds10.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                    LstItm.Value = ds10.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                    SBU_NMFRM.Items.Add(LstItm)
                Next
                ds10.Clear()
                ds10.Dispose()
                da10.Dispose()

                Dim ds11 As New DataSet
                Dim da11 As OleDbDataAdapter = New OleDbDataAdapter("SELECT LEAVE_CODE,LEAVE_NAME FROM LEAVE_MST order by LEAVE_CODE ASC", con)
                da11.Fill(ds11, "LEAVE_MST")
                c1 = ds11.Tables("LEAVE_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds11.Tables("LEAVE_MST").Rows(i)("LEAVE_NAME").ToString
                    LstItm.Value = ds11.Tables("LEAVE_MST").Rows(i)("LEAVE_CODE").ToString
                    DDL_LEAVE.Items.Add(LstItm)
                Next
                ds11.Clear()
                ds11.Dispose()
                da11.Dispose()

                'Dim ds9 As New DataSet
                'Dim da9 As OleDbDataAdapter = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME from SHIFT_MST order by SHIFT_CODE ASC", con)
                'da9.Fill(ds9, "SHIFT_MST")
                'c1 = ds9.Tables("SHIFT_MST").Rows.Count
                'For i = 0 To c1 - 1
                '    LstItm = New ListItem
                '    LstItm.Text = ds9.Tables("SHIFT_MST").Rows(i)("SHIFT_NAME").ToString
                '    LstItm.Value = ds9.Tables("SHIFT_MST").Rows(i)("SHIFT_CODE").ToString
                '    SHIFT_NMFRM.Items.Add(LstItm)
                'Next
                'ds8.Clear()
                'ds8.Dispose()
                'da8.Dispose()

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

    Protected Sub gen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles gen.Click

        Try
            If frm_dt.SelectedDate > to_dt.SelectedDate Then
                Response.Write("<script>alert('Select Proper Date...')</script>")
                Exit Sub
            End If
            Dim whr As String = ""
            Dim whr_schedule As String = ""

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
                whr = whr + "E.EMP_CODE between '" + EMP_FRM.SelectedValue + "' and '" + EMP_TO.SelectedValue + "'"
                'whr = whr + "P.EMP_CODE between '" + EMP_FRM.SelectedValue + "' and '" + EMP_TO.SelectedValue + "'"
            End If
            'For department Checking
            If DEPT_NMFRM.SelectedItem.Text <> " " And DEPT_NMTO.SelectedItem.Text <> " " Then
                whr = whr + "and E.DEPT_CODE between '" + DEPT_NMFRM.SelectedItem.Value + "' and '" + DEPT_NMTO.SelectedItem.Value + "'"
            End If
            'for designation checking
            If DSG_NMFRM.SelectedItem.Text <> " " And DSG_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and E.DSG_CODE between '" + DSG_NMFRM.SelectedItem.Value + "' and '" + DSG_NMTO.SelectedItem.Value + "'"
            End If
            'for location checking
            If LOC_NAME.SelectedItem.Text <> " " And LOC_TO.SelectedItem.Text <> " " Then
                whr = whr + " and E.LOC_CODE between '" + LOC_NAME.SelectedItem.Value + "' and '" + LOC_TO.SelectedItem.Value + "'"
            End If
            'for grade checking
            If GRD_NMFRM.SelectedItem.Text <> " " And GRD_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and E.GRD_CODE between '" + GRD_NMFRM.SelectedItem.Value + "' and '" + GRD_NMTO.SelectedItem.Value + "'"
            End If
            ''for section checking
            'If SEC_NMFRM.SelectedItem.Text <> " " And SEC_NMTO.SelectedItem.Text <> " " Then
            '    whr = whr + " and E.SEC_CODE between '" + SEC_NMFRM.SelectedItem.Value + "' and '" + SEC_NMTO.SelectedItem.Value + "'"
            'End If
            'for category checking
            If CTG_NMFRM.SelectedItem.Text <> " " And CTG_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and E.CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and '" + CTG_NMTO.SelectedItem.Value + "'"
            End If

            'for area checking
            If AREA_NMFRM.SelectedItem.Text <> " " And AREA_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and E.AREA_CODE between '" + AREA_NMFRM.SelectedItem.Value + "' and '" + AREA_NMTO.SelectedItem.Value + "'"
            End If

            'for SBU checking
            If SBU_NMFRM.SelectedItem.Text <> " " And SBU_NMTO.SelectedItem.Text <> " " Then
                whr = whr + " and E.SBU_CODE between '" + SBU_NMFRM.SelectedItem.Value + "' and '" + SBU_NMTO.SelectedItem.Value + "'"
            End If

            'for LEAVE checking
            If Session("MenuItem").ToString = "Leave Wise Report" Then
                If DDL_LEAVE.SelectedItem.Text <> " " Then
                    whr = whr + " and (P.MUSTHALF1 = '" + DDL_LEAVE.SelectedItem.Value + "' OR MUSTHALF2= '" + DDL_LEAVE.SelectedItem.Value + "')"
                End If
            End If


            ''for shift checking
            'If SHIFT_NMFRM.SelectedItem.Text <> " " And SHIFT_NMTO.SelectedItem.Text <> " " Then
            '    whr = whr + " and E.SHIFT_CODE between '" + SHIFT_NMFRM.SelectedItem.Value + "' and '" + SHIFT_NMTO.SelectedItem.Value + "'"
            'End If
            Session("cmp") = CMP_NAME.SelectedItem.Text

            If Session("MenuItem").ToString = "Punch Data Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " AND P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("wr") = whr.ToString
                Session("page") = "punchdata_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Daily Attendance Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "All Punch Report" Then    'MIHIR
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                'Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Total Men Working Hours" Then    'MIHIR
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " and MONTH(P.PUNCHDATE)='" + cmb_month.Text + "' and YEAR(P.PUNCHDATE)='" + cmb_year.Text + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                'Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Leave Wise Report" Then    'MIHIR
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " and MONTH(P.PUNCHDATE)='" + cmb_month.Text + "' and YEAR(P.PUNCHDATE)='" + cmb_year.Text + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                'Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Schedule Not Found" Then    'MIHIR
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    'whr = whr + " and MONTH(P.PUNCHDATE)='" + cmb_month.Text + "' and YEAR(P.PUNCHDATE)='" + cmb_year.Text + "'"
                    'Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")

                    whr_schedule = " and MONTH(P.PUNCHDATE)='" + cmb_month.Text + "' and YEAR(P.PUNCHDATE)='" + cmb_year.Text + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("wr_schedule") = whr_schedule.ToString
                'Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Chronic Absentism" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> "" Then
                    whr = whr + " AND P.PUNCHDATE <= '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "cr_absent.aspx"

            ElseIf Session("MenuItem").ToString = "Daily Attendance Summary Report" Or Session("MenuItem").ToString = "Monthly Attendance Summary Report" Or Session("MenuItem").ToString = "Monthly Status Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " AND P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("wr") = whr.ToString
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Miss Punch Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("wr") = whr.ToString
                Session("page") = "misspunch_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Employee In Same Shift" Then
                'for punchdate checking
                If cmb_month.SelectedItem.Text <> " " Then
                    Dim NewMonth As Integer = cmb_month.SelectedIndex.ToString() + 1
                    Dim fday As String = "01" + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text
                    Dim days As String = DateTime.DaysInMonth(cmb_year.Text, NewMonth)
                    Dim tday As String = days.ToString + "-" + Mid(cmb_month.Text, 1, 3) + "-" + cmb_year.Text
                    whr = whr + "and p.PUNCHDATE between '" + fday.ToString + "' and '" + tday.ToString + "'"
                    Session("dt") = fday.ToString + " to " + tday.ToString
                End If
                Session("wr") = whr.ToString
                Session("page") = "emp_sameshift_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Overtime Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "overtime_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Late Come Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "latecome_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Early Going Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "earlygoing_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Absent Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Absenteeism Report" Then     'MIHIR 17-06-2015 FROM MAIL DATED 16-06-2015
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "dar_rpt.aspx"

            ElseIf Session("MenuItem").ToString = "Man-Days Lost Report" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_man_days_lost.aspx"

            ElseIf Session("MenuItem").ToString = "Leave Availed" Then
                'from_date in lv_form checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and l.from_date between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_leave_avail.aspx"

            ElseIf Session("MenuItem").ToString = "LOP's List" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and p.punchdate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    'can't any change in Session("dt").  its effect on rpt_mst
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_lop_list.aspx"

            ElseIf Session("MenuItem").ToString = "Shift Detail" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and p.punchdate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    'can't any change in Session("dt").  its effect on rpt_mst
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_shift_detail.aspx"

            ElseIf Session("MenuItem").ToString = "Seperation Report" Then
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and leave_date between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_seperation.aspx"

            ElseIf Session("MenuItem").ToString = "Consoledated Summary" Then
                Dim NewMonth As Integer = cmb_month.SelectedIndex.ToString() + 1
                'for punchdate checking
                If cmb_month.SelectedItem.Text <> " " Then
                    whr = whr + "and MONTH='" + NewMonth.ToString + "' and YEAR='" + cmb_year.Text + "'"
                    Session("dt") = cmb_month.Text + "  " + cmb_year.Text
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_consoledated.aspx"

            ElseIf Session("MenuItem").ToString = "WO Present" Then
                'for punchdate checking
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_wo_present.aspx"

            ElseIf Session("MenuItem").ToString = "Shift Calculation" Then
                'for date used in function
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_shift_calculation.aspx"

            ElseIf Session("MenuItem").ToString = "Gate Pass" Then
                'for date used in function
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_gatepass.aspx"

            ElseIf Session("MenuItem").ToString = "Global format Employee Attendance" Then
                'for date used in function
                If frm_dt.SelectedDate.ToString <> " " And to_dt.SelectedDate.ToString <> " " Then
                    whr = whr + " and P.PUNCHDATE between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "'"
                    Session("dt") = frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + " to " + to_dt.SelectedDate.ToString("dd-MMM-yyyy")
                End If
                Session("wr") = whr.ToString
                Session("page") = "rpt_global_att.aspx"

            Else
                Response.Write("<script>alert('REPORT DESIGN NOT AVAILABLE...')</script>")
                Exit Sub
            End If
            If Session("cmp").ToString.Length = 0 Or Session("cmp").ToString = " " Then
                Response.Write("<script>alert('Select Company Name')</script>")
                Exit Sub
            Else
                Dim prop As String = "directories=no,  location=no, menubar=no, scrollbars=yes, resizable=yes, addressbar=no, status=yes, toolbar=no, channelmode=yes"
                Response.Write("<script>window.open('rpt_mst.aspx','_blank','" + prop + "');</script>")
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub DEPT_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DEPT_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            DEPT_NMTO.Items.Clear()
            If DEPT_NMFRM.SelectedItem.Text <> " " Then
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

    Protected Sub LOC_NAME_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LOC_NAME.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            LOC_TO.Items.Clear()
            If LOC_NAME.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_CODE DESC", con)
                da.Fill(ds, "LOC_MST")
                c1 = ds.Tables("LOC_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("LOC_MST").Rows(i)("LOC_NAME").ToString
                    LstItm.Value = ds.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString
                    LOC_TO.Items.Add(LstItm)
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
        Dim LstItm As ListItem
        Try
            DSG_NMTO.Items.Clear()
            If DSG_NMFRM.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_CODE DESC", con)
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

    Protected Sub GRD_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GRD_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            GRD_NMTO.Items.Clear()
            If GRD_NMFRM.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_CODE DESC", con)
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

    Protected Sub EMP_FRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_FRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            EMP_TO.Items.Clear()
            If EMP_FRM.SelectedItem.Text <> " " Then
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

    Protected Sub SEC_NMFRM_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SEC_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            SEC_NMTO.Items.Clear()
            If SEC_NMFRM.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_CODE DESC", con)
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

    'Protected Sub SHIFT_NMFRM_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SHIFT_NMFRM.SelectedIndexChanged
    '    Dim LstItm As ListItem
    '    Try
    '        SEC_NMTO.Items.Clear()
    '        If SEC_NMFRM.SelectedItem.Text <> " " Then
    '            con = conn.RET_CONN()
    '            If con.State = ConnectionState.Closed Then con.Open()
    '            da = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME from SHIFT_MST order by SHIFT_CODE DESC", con)
    '            da.Fill(ds, "SHIFT_MST")
    '            c1 = ds.Tables("SHIFT_MST").Rows.Count
    '            Dim i As Integer = 0
    '            For i = 0 To c1 - 1
    '                LstItm = New ListItem
    '                LstItm.Text = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_NAME").ToString
    '                LstItm.Value = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_CODE").ToString
    '                SEC_NMTO.Items.Add(LstItm)
    '            Next
    '            ds.Clear()
    '            ds.Dispose()
    '            da.Dispose()
    '            con.Close()
    '            con.Dispose()
    '        End If
    '    Catch ex As Exception
    '        Response.Write("<script>alert('Error " + ex.Message + "')</script>")
    '    End Try
    'End Sub

    Protected Sub btn_SelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SelectAll.Click
        Try
            EMP_FRM.SelectedIndex = 1
            EMP_FRM_SelectedIndexChanged(sender, e)
            GRD_NMFRM.SelectedIndex = 1
            GRD_NMFRM_SelectedIndexChanged(sender, e)
            DSG_NMFRM.SelectedIndex = 1
            DSG_NMFRM_SelectedIndexChanged(sender, e)
            LOC_NAME.SelectedIndex = 1
            LOC_NAME_SelectedIndexChanged(sender, e)
            DEPT_NMFRM.SelectedIndex = 1
            DEPT_NMFRM_SelectedIndexChanged(sender, e)
            CTG_NMFRM.SelectedIndex = 1
            CTG_NMFRM_SelectedIndexChanged(sender, e)
            'SEC_NMFRM.SelectedIndex = 1
            'SEC_NMFRM_SelectedIndexChanged(sender, e)

            AREA_NMFRM.SelectedIndex = 1
            AREA_NMFRM_SelectedIndexChanged(sender, e)

            SBU_NMFRM.SelectedIndex = 1
            SBU_NMFRM_SelectedIndexChanged(sender, e)
            'SHIFT_NMFRM.SelectedIndex = 1
            'SHIFT_NMFRM_SelectedIndexChanged(sender, e)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub AREA_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles AREA_NMFRM.SelectedIndexChanged
        Dim LstItm As ListItem
        Try
            AREA_NMTO.Items.Clear()
            If AREA_NMFRM.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_CODE DESC", con)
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
        Dim LstItm As ListItem
        Try
            SBU_NMTO.Items.Clear()
            If SBU_NMFRM.SelectedItem.Text <> " " Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_CODE DESC", con)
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