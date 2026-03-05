Imports System.Data
Imports System.Data.OleDb
Imports System.Environment ' for client/server directory

Partial Class tran_leave
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim ds, ds1, ds2, ds3, ds4, ds5, ds6, ds7, ds8, ds9, ds10, ds11, ds12, ds13 As New DataSet
    Dim da, da1, da2, da3, da4, da5, da6, da7, da8, da9, da10, da11, da12, da13 As New OleDbDataAdapter
    Dim cmd, cmd2, cmd3, cmd4, cmd5, cmd6 As New OleDbCommand
    Private Tran_Leave As Boolean = False

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        APPL_DATE.Text = Now.Date.ToString("dd-MMM-yyyy")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "LV_FORM"
                Session("listqry") = "EMP_CODE,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,HALF,SANCTIONED,POSTED,REMARK"
                Session("prkey") = "FRM_NO,EMP_CODE"
                Session("list") = "FRM_NO,EMP_CODE,convert(char,APPL_DATE,103) as APPL_DATE,convert(char,FROM_DATE,103) as FROM_DATE,convert(char,TO_DATE,103) as TO_DATE,LEAVE_CODE,HALF,APPLIED,SANCTIONED"
                Session("page") = "tran_leave.aspx"
            End If
            'MEHUL
            Session("list_emp_code") = EMP_CODE.Text
            If Not IsPostBack Then
                Call Clear()
                Call Fill_Leave_Code()
                Call Fill_Data()

                'Call Leave_Balance()
            End If
            Call Leave_Balance() '28/5/2012
            Call effective_balance()
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Leave_Code()
        Dim i As Integer = 0
        LEAVE_CODE.Items.Clear()
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        '---SELECT LEAVE CODE FROM LEAVE MASTER---MEHUL---
        'da8 = New OleDbDataAdapter("SELECT LEAVE_CODE,LEAVE_NAME FROM LEAVE_MST ORDER BY LEAVE_CODE", con)
        '---SELECT LEAVE CODE FROM LEAVE MASTER AND COMPANY MASTER---MIHIR---17-JULY-2015---
        da8 = New OleDbDataAdapter("SELECT LEAVE_CODE,LEAVE_NAME FROM LEAVE_MST WHERE LEAVE_CODE IN " + _
                                    "(SELECT LB1 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LB1) >0  " + _
                                    "UNION " + _
                                    "SELECT LB2  AS LEAVE_CODE FROM COMP_MST WHERE LEN(LB2) >0  " + _
                                    "UNION " + _
                                    "SELECT LB3 AS LEAVE_CODE FROM COMP_MST  WHERE LEN(LB3) >0 " + _
                                    "UNION " + _
                                    "SELECT LB4 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LB4) >0  " + _
                                    "UNION " + _
                                    "SELECT LB5 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LB5) >0  " + _
                                    "UNION " + _
                                    "SELECT LB6 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LB6) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB1 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB1) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB2 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB2) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB3 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB3) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB4 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB4) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB5 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB5) >0  " + _
                                    "UNION " + _
                                    "SELECT LWB6 AS LEAVE_CODE FROM COMP_MST WHERE LEN(LWB6) >0  ) " + _
                                    "ORDER BY LEAVE_CODE ", con)
        da8.Fill(ds8, "LEAVE_MST")
        LEAVE_CODE.Items.Add("")
        If ds8.Tables(0).Rows.Count > 0 Then
            For i = 0 To ds8.Tables(0).Rows.Count - 1
                LEAVE_CODE.Items.Add(ds8.Tables("LEAVE_MST").Rows(i)("LEAVE_CODE").ToString)
            Next
        End If
        ds8.Clear()
        ds8.Dispose()
        da8.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub Fill_Data()
        Dim str As String = ""
        'MEHUL TESTING START
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        If Session("page") = "tran_leave.aspx" And Session("list_page") = "false" And Session("Where") <> "" Then
            Dim a As Array = CStr(Session("Where")).Split(","c)
            'str = "select L.EMP_CODE AS EMP_CODE,EMP_NAME,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,POSTED,HALF,REMARK,SANCTIONED from LV_FORM L,EMP_MST E where L.emp_code=E.emp_code and FRM_NO='" + a(0) + "' and L.EMP_CODE='" + a(1) + "' AND SANCTIONED IN('P','N') order by L.EMP_CODE,APPL_DATE"
            str = "select L.EMP_CODE AS EMP_CODE,EMP_NAME,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,POSTED,HALF,REMARK,SANCTIONED from LV_FORM L,EMP_MST E where L.emp_code=E.emp_code and FRM_NO='" + a(0) + "' and L.EMP_CODE='" + a(1) + "' order by L.EMP_CODE,APPL_DATE"
        ElseIf EMP_CODE.Text <> "" Then
            str = "select L.EMP_CODE AS EMP_CODE,EMP_NAME,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,POSTED,HALF,REMARK,SANCTIONED from LV_FORM L,EMP_MST E where L.emp_code=E.emp_code and L.EMP_CODE='" + EMP_CODE.Text + "' AND SANCTIONED IN('P','N') order by L.EMP_CODE,APPL_DATE desc"
        Else
            str = "select top 1 L.EMP_CODE AS EMP_CODE,EMP_NAME,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,POSTED,HALF,REMARK,SANCTIONED from LV_FORM L,EMP_MST E where L.emp_code=E.emp_code AND SANCTIONED IN('P','N') order by L.EMP_CODE,APPL_DATE"
        End If
        da = New OleDbDataAdapter(str, con)
        da.Fill(ds, "LV_FORM")
        If ds.Tables(0).Rows.Count = 0 Then
            Label32.Text = "No Record Found"
            EMP_CODE.Text = "0"
            Exit Sub
        End If
        Dim Appl_Dt As Date
        EMP_CODE.Text = ds.Tables(0).Rows(0)("EMP_CODE").ToString
        EMP_NAME.Text = IIf(ds.Tables(0).Rows(0)("EMP_NAME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("EMP_NAME").ToString)
        Appl_Dt = IIf(ds.Tables(0).Rows(0)("APPL_DATE").ToString Is DBNull.Value, Now.Date.ToString, ds.Tables(0).Rows(0)("APPL_DATE").ToString)
        APPL_DATE.Text = Appl_Dt.ToString("dd-MMM-yyyy")
        FROM_DATE.SelectedDate = IIf(ds.Tables(0).Rows(0)("FROM_DATE").ToString Is DBNull.Value, Now.Date.ToString, ds.Tables(0).Rows(0)("FROM_DATE").ToString)
        TO_DATE.SelectedDate = IIf(ds.Tables(0).Rows(0)("TO_DATE").ToString Is DBNull.Value, Now.Date.ToString, ds.Tables(0).Rows(0)("TO_DATE").ToString)
        LEAVE_CODE.SelectedValue = IIf(ds.Tables(0).Rows(0)("LEAVE_CODE").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("LEAVE_CODE").ToString)

        FRM_NO.Text = IIf(ds.Tables(0).Rows(0)("FRM_NO").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("FRM_NO").ToString)
        APPLIED.Text = IIf(ds.Tables(0).Rows(0)("APPLIED").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("APPLIED").ToString)
        POSTED.Text = IIf(ds.Tables(0).Rows(0)("POSTED").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("POSTED").ToString)
        HALF.SelectedIndex = CInt(IIf(ds.Tables(0).Rows(0)("HALF").ToString Is DBNull.Value, 0, ds.Tables(0).Rows(0)("HALF").ToString))
        SANCTIONED.Checked = IIf(ds.Tables(0).Rows(0)("SANCTIONED").ToString = "Y", True, False)
        REMARK.Text = IIf(ds.Tables(0).Rows(0)("REMARK").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("REMARK").ToString)

        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'MEHUL END SUCCESSFULL WORKING THIS CODE
    End Sub

    Private Sub Leave_Balance()
        Dim str As String = ""
        'MEHUL
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        str = "select emp_code,c.comp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6,isnull(lb1,'')as lb1,isnull(lb2,'')as lb2,isnull(lb3,'')as lb3,isnull(lb4,'')as lb4,isnull(lb5,'')as lb5,isnull(lb6,'')as lb6,isnull(lwb1,'')as lwb1,isnull(lwb2,'')as lwb2,isnull(lwb3,'')as lwb3,isnull(lwb4,'')as lwb4,isnull(lwb5,'')as lwb5,isnull(lwb6,'')as lwb6 from emp_mst e,comp_mst c where c.comp_code=e.comp_code and emp_code='" + EMP_CODE.Text + "'"
        da7 = New OleDbDataAdapter(str, con)
        da7.Fill(ds7, "emp_mst")
        If ds7.Tables(0).Rows.Count > 0 Then
            LB1.Text = ds7.Tables(0).Rows(0)("lb1").ToString
            LB2.Text = ds7.Tables(0).Rows(0)("lb2").ToString
            LB3.Text = ds7.Tables(0).Rows(0)("lb3").ToString
            LB4.Text = ds7.Tables(0).Rows(0)("lb4").ToString
            LB5.Text = ds7.Tables(0).Rows(0)("lb5").ToString
            LB6.Text = ds7.Tables(0).Rows(0)("lb6").ToString

            BL1.Text = ds7.Tables(0).Rows(0)("bl1").ToString
            BL2.Text = ds7.Tables(0).Rows(0)("bl2").ToString
            BL3.Text = ds7.Tables(0).Rows(0)("bl3").ToString
            BL4.Text = ds7.Tables(0).Rows(0)("bl4").ToString
            BL5.Text = ds7.Tables(0).Rows(0)("bl5").ToString
            BL6.Text = ds7.Tables(0).Rows(0)("bl6").ToString

            'LWB1.Text = ds7.Tables(0).Rows(0)("lwb1").ToString
            'LWB2.Text = ds7.Tables(0).Rows(0)("lwb2").ToString
            'LWB3.Text = ds7.Tables(0).Rows(0)("lwb3").ToString
            'LWB4.Text = ds7.Tables(0).Rows(0)("lwb4").ToString
            'LWB5.Text = ds7.Tables(0).Rows(0)("lwb5").ToString
            'LWB6.Text = ds7.Tables(0).Rows(0)("lwb6").ToString
        Else
            LB1.Text = ""
            LB2.Text = ""
            LB3.Text = ""
            LB4.Text = ""
            LB5.Text = ""
            LB6.Text = ""

            BL1.Text = ""
            BL2.Text = ""
            BL3.Text = ""
            BL4.Text = ""
            BL5.Text = ""
            BL6.Text = ""

            'LWB1.Text = ""
            'LWB2.Text = ""
            'LWB3.Text = ""
            'LWB4.Text = ""
            'LWB5.Text = ""
            'LWB6.Text = ""
        End If
        ds7.Clear()
        ds7.Dispose()
        da7.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub Days_Count()
        APPLIED.Text = ""
        If FROM_DATE.SelectedDate <= TO_DATE.SelectedDate Then
            Dim Difference = DateDiff(DateInterval.Day, FROM_DATE.SelectedDate, TO_DATE.SelectedDate)
            APPLIED.Text = Difference + 1
        End If
        If HALF.SelectedValue <> 0 Then
            APPLIED.Text = APPLIED.Text / 2
        End If
    End Sub

    Private Sub Clear()
        'EMP_CODE.Text = ""
        EMP_NAME.Text = ""
        APPL_DATE.Text = Now.Date.ToString("dd-MMM-yyyy")
        FROM_DATE.SelectedDate = Now.Date.ToString
        TO_DATE.SelectedDate = Now.Date.ToString
        LEAVE_CODE.SelectedIndex = 0
        HALF.SelectedIndex = 0

        FRM_NO.Text = ""
        APPLIED.Text = ""
        POSTED.Text = ""
        SANCTIONED.Checked = False
        REMARK.Text = ""

        Label32.Text = ""
    End Sub

    Protected Sub HALF_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HALF.SelectedIndexChanged
        Call Days_Count()
        Call Punch_Details()
    End Sub

    Private Sub Punch_Details()
        'MEHUL
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        Dim dt As Date = FROM_DATE.SelectedDate
        da10 = New OleDbDataAdapter("select emp_code,convert(char,punchdate,106) as punchdate,isnull(punch1,'-') as punch1,isnull(punch2,'-') as punch2,isnull(punch3,'-') as punch3,isnull(punch4,'-') as punch4,isnull(punch5,'-') as punch5,isnull(punch6,'-') as punch6 from punchrecord where emp_code='" + EMP_CODE.Text + "' and punchdate='" + dt.ToString("dd-MMM-yyyy") + "'", con)
        da10.Fill(ds10, "punchrecord")
        If ds10.Tables(0).Rows.Count > 0 Then
            O_PunchDate.Text = ds10.Tables(0).Rows(0)("punchdate").ToString
            O_Punch1.Text = ds10.Tables(0).Rows(0)("punch1").ToString
            O_Punch2.Text = ds10.Tables(0).Rows(0)("punch2").ToString
            O_Punch3.Text = ds10.Tables(0).Rows(0)("punch3").ToString
            O_Punch4.Text = ds10.Tables(0).Rows(0)("punch4").ToString
            O_Punch5.Text = ds10.Tables(0).Rows(0)("punch5").ToString
            O_Punch6.Text = ds10.Tables(0).Rows(0)("punch6").ToString
        Else
            O_PunchDate.Text = ""
            O_Punch1.Text = ""
            O_Punch2.Text = ""
            O_Punch3.Text = ""
            O_Punch4.Text = ""
            O_Punch5.Text = ""
            O_Punch6.Text = ""
        End If
        ds10.Clear()
        ds10.Dispose()
        da10.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub TO_DATE_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TO_DATE.SelectionChanged
        'FROM_DATE.MinValidDate = "01-01-0001".ToString
        'FROM_DATE.MaxValidDate = "31-12-9999".ToString
        'FROM_DATE.MinValidDate = ("01-Jan-" + TO_DATE.SelectedDate.Year.ToString + "").ToString
        'FROM_DATE.MaxValidDate = ("31-Dec-" + TO_DATE.SelectedDate.Year.ToString + "").ToString
        Call Days_Count()
    End Sub

    Protected Sub LEAVE_CODE_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LEAVE_CODE.SelectedIndexChanged
        Call Days_Count()
    End Sub

    Protected Sub FROM_DATE_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FROM_DATE.SelectionChanged
        TO_DATE.Enabled = True
        Dim dt1 As Date = FROM_DATE.SelectedDate.ToString
        TO_DATE.SelectedDate = dt1.ToString("dd-MMM-yyyy")
        TO_DATE.MinValidDate = dt1.ToString("dd-MMM-yyyy")
        Dim dt As Date = ("31-Dec-" + FROM_DATE.SelectedDate.Year.ToString + "").ToString
        TO_DATE.MaxValidDate = dt.ToString("dd-MMM-yyyy")
        Call Days_Count()
        Call Punch_Details()
    End Sub

    Protected Sub Find1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Find1.Click
        Try
            If EMP_CODE.Text <> "" Then
                Call Clear()
                Call Fill_Data()
                Call Leave_Balance()
            Else
                EMP_CODE.Text = ""
                Label32.Text = "No Record Found"
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub List1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles List1.Click
        Response.Redirect("list.aspx")
    End Sub

    Protected Sub exit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit1.Click
        Session("club_lst") = ""
        Response.Redirect("Menu.aspx")
    End Sub

    Private Sub Refresh_Page()
        EMP_CODE.Text = ""
        EMP_NAME.Text = ""
        APPL_DATE.Text = Now.Date.ToString("dd-MMM-yyyy")
        FROM_DATE.SelectedDate = Now.Date.ToString
        TO_DATE.SelectedDate = Now.Date.ToString
        LEAVE_CODE.SelectedIndex = 0
        HALF.SelectedIndex = 0

        FRM_NO.Text = ""
        APPLIED.Text = ""
        POSTED.Text = ""
        SANCTIONED.Checked = False
        REMARK.Text = ""
        Label32.Text = ""
        Call Enable()
    End Sub

    Private Sub Enable()
        FROM_DATE.Enabled = True
        'TO_DATE.Enabled = True
        LEAVE_CODE.Enabled = True
        HALF.Enabled = True
        SANCTIONED.Enabled = True
        REMARK.Enabled = True
        Save.Enabled = True
    End Sub

    Private Sub Leave()
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        cmd = New OleDbCommand("Select max(CONVERT(NUMERIC(10), frm_no)) from LV_FORM where EMP_CODE='" + EMP_CODE.Text + "'", con)
        Dim fc As String = IIf(cmd.ExecuteScalar() Is DBNull.Value, "0", cmd.ExecuteScalar())
        FRM_NO.Text = (CInt(fc) + 1).ToString
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save.Click
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim Str As String = ""
        Save.Enabled = False
        Revert.Enabled = False
        Add.Enabled = True
        Edit.Enabled = True
        Find1.Enabled = True
        exit1.Enabled = True
        If LEAVE_CODE.Text = "" Then
            Label32.Text = "Please Enter LeaveCode"
            Save.Enabled = True
            Exit Sub
        End If

        Try
            'MEHUL
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'Code for Testing SCHEDULE GEN. or not ???, if not generated then exit from SAVE
            Dim temp1 As Date = FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy")
            Dim temp2 As Date = TO_DATE.SelectedDate.ToString("dd-MMM-yyyy")

            '---Start---Check From_Date is Bigger than To_Date---
            If temp1 > temp2 Then
                Label32.Text = "'FROM DATE' CAN'T BE GRATER THAN 'TO DATE' !"
                Exit Sub
            End If
            '---End---Check From_Date is Bigger than To_Date---


            '---Start----------Check available balance-------------------------------
            Dim count_str As String = ""
            count_str = "select emp_code,c.comp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6,isnull(lb1,'')as lb1,isnull(lb2,'')as lb2,isnull(lb3,'')as lb3,isnull(lb4,'')as lb4,isnull(lb5,'')as lb5,isnull(lb6,'')as lb6,isnull(lwb1,'')as lwb1,isnull(lwb2,'')as lwb2,isnull(lwb3,'')as lwb3,isnull(lwb4,'')as lwb4,isnull(lwb5,'')as lwb5,isnull(lwb6,'')as lwb6 from emp_mst e,comp_mst c where c.comp_code=e.comp_code and emp_code='" + EMP_CODE.Text + "'"
            da11 = New OleDbDataAdapter(count_str, con)
            da11.Fill(ds11, "emp_bal")
            If ds11.Tables("emp_bal").Rows.Count = 1 Then
                For k As Integer = 1 To 6
                    If LEAVE_CODE.SelectedValue = ds11.Tables("emp_bal").Rows(0)("lb" + k.ToString).ToString.Trim Then
                        AVAILABLE_BALANCE.Text = ""
                        AVAILABLE_BALANCE.Text = IIf(ds11.Tables("emp_bal").Rows(0)("bl" + k.ToString).ToString.Trim <> "", ds11.Tables("emp_bal").Rows(0)("bl" + k.ToString).ToString.Trim, "0")
                    ElseIf LEAVE_CODE.SelectedValue = ds11.Tables("emp_bal").Rows(0)("lwb" + k.ToString).ToString.Trim Then
                        AVAILABLE_BALANCE.Text = ""
                        AVAILABLE_BALANCE.Text = "LWB"
                    End If
                Next
            End If
            If APPLIED.Text <> "" And LEAVE_CODE.Text <> "" And AVAILABLE_BALANCE.Text <> "LWB" Then
                If CDbl(APPLIED.Text) > CDbl(AVAILABLE_BALANCE.Text) Then
                    Label32.Text = "Applied leaves are more than available leave.."
                    Exit Sub
                End If
            End If
            '---End----------Check available balance-------------------------------


            '---Start---Check Effective balance---check function effective_balance()---
            If LEAVE_CODE.SelectedValue = LB1.Text Then
                If CDbl(APPLIED.Text) > CInt(Label43.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            ElseIf LEAVE_CODE.SelectedValue = LB2.Text Then
                If CDbl(APPLIED.Text) > CDbl(Label44.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            ElseIf LEAVE_CODE.SelectedValue = LB3.Text Then
                If CDbl(APPLIED.Text) > CDbl(Label45.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            ElseIf LEAVE_CODE.SelectedValue = LB3.Text Then
                If CDbl(APPLIED.Text) > CDbl(Label46.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            ElseIf LEAVE_CODE.SelectedValue = LB3.Text Then
                If CDbl(APPLIED.Text) > CDbl(Label47.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            ElseIf LEAVE_CODE.SelectedValue = LB3.Text Then
                If CDbl(APPLIED.Text) > CDbl(Label48.Text) Then
                    Label32.Text = "Leave NOT Applicable"
                    Exit Sub
                End If
            End If
            '---End---Check Effective balance-------------------------------


            Dim td As Integer = DateDiff(DateInterval.Day, temp1, temp2) + 1
            cmd6 = New OleDbCommand("select count(*) from punchrecord where emp_code='" + EMP_CODE.Text + "' and punchdate between '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "'", con)
            Dim Sch_Chk As Integer = cmd6.ExecuteScalar
            If CInt(Sch_Chk) <> CInt(td) And SkipRule.Checked = False Then
                Label32.Text = "Error :: " + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + " to " + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + " Check Schedule Generated ? then Save..."
                Find1.Enabled = False
                Add.Enabled = False
                Edit.Enabled = False
                Save.Enabled = False
                Revert.Enabled = False
                List1.Enabled = False
                exit1.Enabled = True
                Exit Sub
            End If

            'Max. Min. LEAVE calculation
            da = New OleDbDataAdapter("select leave_code,leave_max,leave_min,pr_equ,ab_equ,lv_equ,wo_club,wo_cover,ph_club,ph_cover,club,club_lst,lwb from LEAVE_MST where leave_code='" + LEAVE_CODE.SelectedItem.Text + "'", con)
            da.Fill(ds, "LEAVE_MST")
            If ds.Tables(0).Rows.Count > 0 And SkipRule.Checked = False Then
                Dim Max_Lv As Double = CDbl(IIf(ds.Tables("LEAVE_MST").Rows(0)("leave_max").ToString = "", 0, ds.Tables("LEAVE_MST").Rows(0)("leave_max").ToString))
                Dim Min_Lv As Double = CDbl(IIf(ds.Tables("LEAVE_MST").Rows(0)("leave_min").ToString = "", 0, ds.Tables("LEAVE_MST").Rows(0)("leave_min").ToString))
                If CDbl(Max_Lv) < CDbl(APPLIED.Text) Then
                    Label32.Text = "Error :: " + LEAVE_CODE.SelectedItem.Text + " Applied Max:- " + Max_Lv.ToString + " , Min:- " + Min_Lv.ToString + ""
                    Save.Enabled = True
                    Exit Sub
                End If
                If CDbl(Min_Lv) > CDbl(APPLIED.Text) Then
                    Label32.Text = "Error :: " + LEAVE_CODE.SelectedItem.Text + " Applied Max:- " + Max_Lv.ToString + " , Min:- " + Min_Lv.ToString + ""
                    Save.Enabled = True
                    Exit Sub
                End If
            End If
            If SkipRule.Checked = True Then
                GoTo LeaveRules
            End If
            'Leave already applied or not checking here...
            j = 0
            'cmd = New OleDbCommand("select count(*) from lv_form where emp_code='" + EMP_CODE.Text + "' and sanctioned in ('Y','P') and ('" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' between from_date and to_date or '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' between from_date and to_date)", con)
            cmd = New OleDbCommand("select count(*) from lv_form where emp_code='" + EMP_CODE.Text + "' and sanctioned in ('Y','P') and ('" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' between from_date and to_date or '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' between from_date and to_date) AND (half = '" + HALF.Text + "')", con)     '11-JUL-2025
            j = cmd.ExecuteScalar()
            If j > 0 Then
                Label32.Text = "Leave Already Applied for this period..."
                Save.Enabled = True
                Exit Sub
            End If

            'LT - Leave for only 1 in one year cheking here...
            j = 0
            If LEAVE_CODE.SelectedItem.Text = "LT" Then
                Dim Current_Year = CDate(FROM_DATE.SelectedDate.ToString).Year
                cmd = New OleDbCommand("select count(*) from lv_form where emp_code='" + EMP_CODE.Text + "' and sanctioned='Y' and leave_code='LT' and from_date between '01-jan-" + Current_Year.ToString + "' and '31-dec-" + Current_Year.ToString + "'", con)
                j = cmd.ExecuteScalar()
                If j >= 1 Then
                    Label32.Text = "Max. 1 Leave Form allowed for LT - Leave during 1 year..."
                    Save.Enabled = True
                    Exit Sub
                End If
            End If



            'If punch available then neglate that leave form for full day leave only...

            'Pending---punch available but any leave code having treated as present then system should allow. like Oon duty type leave code
            j = 0
            If HALF.SelectedIndex = 0 Then
                'cmd = New OleDbCommand("select count(*) from punchrecord where punch1 is not null and emp_code='" + EMP_CODE.Text + "' and punchdate between '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "'", con)        'mEHUL

                cmd = New OleDbCommand("select count(*) from punchrecord where LEN(PUNCH1)>1 and emp_code='" + EMP_CODE.Text + "' and punchdate between '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "'", con)         'MIHIR
                j = cmd.ExecuteScalar()
                If j > 0 Then
                    Label32.Text = "As punch is already available, leave cannot be applied..."
                    Save.Enabled = True
                    Exit Sub
                End If
            Else
                '---Start---If there is only a single punch recorded, leave should not be applied.---16-Jul-2025---
                cmd = New OleDbCommand("SELECT COUNT(*) FROM PUNCHRECORD WHERE PUNCH1 IS NOT NULL AND (PUNCH2 = '' OR PUNCH2 IS NULL) AND (PUNCH3 = '' OR PUNCH3 IS NULL) AND (PUNCH4 = '' OR PUNCH4 IS NULL) AND (PUNCH5 = '' OR PUNCH5 IS NULL) AND EMP_CODE = '" + EMP_CODE.Text + "' AND PUNCHDATE BETWEEN '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "'", con)         'MIHIR
                j = cmd.ExecuteScalar()
                If j > 0 Then
                    Label32.Text = "As one punch is available, leave cannot be applied..."
                    Save.Enabled = True
                    Exit Sub
                End If
                '---End---If there is only a single punch recorded, leave should not be applied.---16-Jul-2025---

                '---Start---If a user applies for leave for the first half and the first half is marked as PR, the leave request should not be allowed. The same rule applies to the second half as well.---16-Jul-2025---
                Dim whr_str As String = ""
                Select Case HALF.Text
                    Case "1"
                        whr_str = " AND MUSTHALF1 = 'PR'"
                    Case "2"
                        whr_str = " AND MUSTHALF2 = 'PR'"
                End Select

                cmd = New OleDbCommand("select count(*) from punchrecord where emp_code='" + EMP_CODE.Text + "' and punchdate between '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' " + whr_str + "", con)         'MIHIR
                j = cmd.ExecuteScalar()
                If j > 0 Then
                    Label32.Text = $"The status has already been marked as 'Present' for {HALF.Text} half."
                    Save.Enabled = True
                    Exit Sub
                End If
                '---End---If a user applies for leave for the first half and the first half is marked as PR, the leave request should not be allowed. The same rule applies to the second half as well.---16-Jul-2025---

            End If

            'Club Leave Checking here....
            Session("club_lst") = ds.Tables("LEAVE_MST").Rows(0)("club_lst").ToString
            If Leave_Club_Logic() = False And SkipRule.Checked = False Then
                'here this Leave can not be club with punchrecord posted leave.....
                'so stop other calculation and FINALLY EXIT FROM SAVING THIS LEAVE
                Label32.Text = "'" + LEAVE_CODE.SelectedItem.Text + "' - this leave Can't be club"
                Save.Enabled = True
                Exit Sub
            End If
LeaveRules:
            'Leave Type checking here.................Check LEAVE without Pay / Not ??
            If ds.Tables(0).Rows.Count > 0 Then
                If ds.Tables(0).Rows(0)("ab_equ").ToString = "Y" Then
                    If ds.Tables(0).Rows(0)("club").ToString = "Y" Then
                        'Club Leave logic NOT apply here. calculate LEAVE TRANSACTION directly for all LEAVE
                        Call Leave_Transaction2()
                    ElseIf ds.Tables(0).Rows(0)("club").ToString = "N" Then
                        'Club Leave logic apply here then calculate LEAVE TRANSACTION
                        Call Leave_Transaction2()
                    End If
                ElseIf ds.Tables(0).Rows(0)("pr_equ").ToString = "Y" Then
                    'Leave Treated as Present - effect generate in PUNCHRECORD only
                    Tran_Leave = True
                ElseIf ds.Tables(0).Rows(0)("lwb").ToString = "Y" Then
                    'Leave without Balance - bal of leave cannot be calculate here... just effect generate in punchrecord only
                    Tran_Leave = True
                End If
            End If
            '
            'check below code test it...........IMP
            'put it after all calculation made....MEHUL COMMENT
            If con.State = ConnectionState.Closed Then con.Open()

            If Session("tran_leave_session") = "edit" Then
                'before update Log
                Call Log_before_Update(EMP_CODE.Text, FRM_NO.Text)
                '
                Str = "update LV_FORM set FROM_DATE='" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "',TO_DATE='" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "',LEAVE_CODE='" + LEAVE_CODE.SelectedItem.Text + "',APPLIED='" + APPLIED.Text + "',HALF='" + HALF.Text + "',SANCTIONED='" + IIf(SANCTIONED.Checked = True, "Y", "P") + "',POSTED='" + POSTED.Text + "',REMARK='" + REMARK.Text + "' where EMP_CODE='" + EMP_CODE.Text + "' and FRM_NO='" + FRM_NO.Text + "'"
            ElseIf Session("tran_leave_session") = "add" Then
                Str = "insert into LV_FORM(EMP_CODE,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,HALF,SANCTIONED,REMARK) values('" + EMP_CODE.Text + "','" + FRM_NO.Text + "','" + APPL_DATE.Text + "','" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "','" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "','" + LEAVE_CODE.SelectedItem.Text + "','" + APPLIED.Text + "','" + HALF.SelectedItem.Value + "','" + IIf(SANCTIONED.Checked = True, "Y", "P") + "','" + REMARK.Text + "')"
            End If
            cmd = New OleDbCommand(Str, con)
            i = cmd.ExecuteNonQuery()
            If Session("tran_leave_session") = "edit" Then
                'after update Log
                Call Log_after_Update(EMP_CODE.Text, FRM_NO.Text)
                '
            ElseIf Session("tran_leave_session") = "add" Then
                'after update Log
                Call Log_Update2()
                '
            End If
            '....MEHUL COMMENT END
            If i > 0 Then
                Call Clear()
                Label32.Text = "Data has been saved successfully."
            Else
                Label32.Text = "Data not saved..."
            End If
            cmd.Dispose()
            cmd6.Dispose()
            con.Close()
            con.Dispose()
            '26/03/2012
            EMP_CODE.Text = "0"
            '
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Function Leave_Club_Logic() As Boolean
        'This function check Selected Leave will be not club with other then return FALSE and stop further process...
        If con.State = ConnectionState.Closed Then con.Open()
        Dim a As Array = CStr(Session("club_lst")).Split(","c)
        da4 = New OleDbDataAdapter("select emp_code,punchdate,musthalf1,musthalf2,schshift,schstatus from punchrecord where emp_code='" + EMP_CODE.Text + "' and (punchdate='" + FROM_DATE.SelectedDate.AddDays(-1).ToString("dd-MMM-yyyy") + "' OR punchdate='" + TO_DATE.SelectedDate.AddDays(+1).ToString("dd-MMM-yyyy") + "')", con)
        da4.Fill(ds4, "punchrecord")
        Dim cnt = ds4.Tables(0).Rows.Count
        If ds4.Tables(0).Rows.Count > 0 Then
            For j As Integer = 0 To cnt - 1
                For i As Integer = 0 To a.Length - 1
                    If HALF.SelectedValue = 0 Or HALF.SelectedValue = 1 Then
                        If ds4.Tables("punchrecord").Rows(j)("musthalf2").ToString = a(i).ToString And ds4.Tables("punchrecord").Rows(j)("musthalf2").ToString <> "" Then
                            'this leave cannot be club with Selected LEAVE ...... sorry data not be saved...
                            Leave_Club_Logic = False
                            Exit Function
                        End If
                    ElseIf HALF.SelectedValue = 2 Then
                        If ds4.Tables("punchrecord").Rows(j)("musthalf1").ToString = a(i).ToString And ds4.Tables("punchrecord").Rows(j)("musthalf1").ToString <> "" Then
                            'this leave cannot be club with Selected LEAVE ...... sorry data not be saved...
                            Leave_Club_Logic = False
                            Exit Function
                        End If
                    End If
                Next
            Next
        End If
        ds4.Clear()
        ds4.Dispose()
        da4.Dispose()
        con.Close()
        Leave_Club_Logic = True
    End Function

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
        'Check Current Leave is cover WO - PH 
        da5 = New OleDbDataAdapter("select leave_code,wo_club,wo_cover,ph_club,ph_cover from LEAVE_MST where leave_code='" + LEAVE_CODE.SelectedItem.Text + "'", con)
        da5.Fill(ds5, "LEAVE_MST")

        'Count WO - PH if LEAVE can cover WO - PH
        da6 = New OleDbDataAdapter("select emp_code,punchdate,musthalf1,musthalf2,schshift,schstatus from punchrecord where emp_code='" + EMP_CODE.Text + "' and punchdate between '" + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and (schstatus='WO' or schstatus='PH')", con)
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

    Private Sub Leave_Transaction2()
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim Str As String = ""
        Dim Wo_Cnt As Double = 0
        Dim Ph_Cnt As Double = 0
        Dim Posted_Cnt As Double = 0
        Try
            '1.) LEAVE calculation and checking leave.
            '2.) applied leave - balance leave = current leave save in EMP_MST
            '3.) Also cheking COMP_CODE for lb1 = bl1 , lb2 = bl2 , etc...
            If con.State = ConnectionState.Closed Then con.Open()
            da1 = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6,comp_code from emp_mst where emp_code='" + EMP_CODE.Text + "'", con)
            da1.Fill(ds1, "EMP_MST")
            If ds1.Tables(0).Rows.Count > 0 Then
                Dim bal1 As Double = ds1.Tables("EMP_MST").Rows(0)("bl1").ToString
                Dim bal2 As Double = ds1.Tables("EMP_MST").Rows(0)("bl2").ToString
                Dim bal3 As Double = ds1.Tables("EMP_MST").Rows(0)("bl3").ToString
                Dim bal4 As Double = ds1.Tables("EMP_MST").Rows(0)("bl4").ToString
                Dim bal5 As Double = ds1.Tables("EMP_MST").Rows(0)("bl5").ToString
                Dim bal6 As Double = ds1.Tables("EMP_MST").Rows(0)("bl6").ToString

                Str = "select comp_code,isnull(lb1,'') as lb1,isnull(lb2,'') as lb2,isnull(lb3,'') as lb3,isnull(lb4,'') as lb4,isnull(lb5,'') as lb5,isnull(lb6,'') as lb6,isnull(lwb1,'') as lwb1,isnull(lwb2,'') as lwb2,isnull(lwb3,'') as lwb3,isnull(lwb4,'') as lwb4,isnull(lwb5,'') as lwb5,isnull(lwb6,'') as lwb6 from comp_mst where comp_code='" + ds1.Tables("EMP_MST").Rows(0)("comp_code").ToString + "'"
                da2 = New OleDbDataAdapter(Str, con)
                da2.Fill(ds2, "COMP_MST")
                If ds2.Tables(0).Rows.Count > 0 Then
                    Wo_Cnt = CDbl(Leave_WoPh_Logic.Count)
                    Ph_Cnt = CDbl(Leave_WoPh_Logic.Count2)
                    Posted_Cnt = CDbl(APPLIED.Text) - (Wo_Cnt + Ph_Cnt)
                    If ds2.Tables("COMP_MST").Rows(0)("lb1").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal1 = CDbl(bal1) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                        'this balance is call posted leave balance
                        'applied are more than posted, so please upadate posted leave count in out LV_FORM table for accurate calculation
                    ElseIf ds2.Tables("COMP_MST").Rows(0)("lb2").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal2 = CDbl(bal2) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                    ElseIf ds2.Tables("COMP_MST").Rows(0)("lb3").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal3 = CDbl(bal3) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                    ElseIf ds2.Tables("COMP_MST").Rows(0)("lb4").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal4 = CDbl(bal4) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                    ElseIf ds2.Tables("COMP_MST").Rows(0)("lb5").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal5 = CDbl(bal5) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                    ElseIf ds2.Tables("COMP_MST").Rows(0)("lb6").ToString = LEAVE_CODE.SelectedItem.Text Then
                        bal6 = CDbl(bal6) - CDbl(Posted_Cnt)
                        Tran_Leave = True
                    End If
                End If
            End If
            con.Close()
        Catch ex As Exception
            Response.Write("<script>alert('Error In Leave_Transaction2 -  " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Add.Click
        Call Clear()
        EMP_CODE.Text = ""
        FROM_DATE.Enabled = True
        'TO_DATE.Enabled = True
        LEAVE_CODE.Enabled = True
        HALF.Enabled = True
        SANCTIONED.Enabled = True
        REMARK.Enabled = True

        Save.Enabled = True
        Edit.Enabled = False
        Find1.Enabled = False
        Revert.Enabled = True
        Session("tran_leave_session") = "add"
        EMP_CODE.Focus()
    End Sub

    Protected Sub EMP_CODE_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EMP_CODE.TextChanged
        Try
            If Session("tran_leave_session") = "add" Then
                Call Leave()
                Call Employee_Name()
                'Call Punch_Details()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Employee_Name()
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        If EMP_CODE.Text <> "" Then
            da9 = New OleDbDataAdapter("select emp_code,emp_name from EMP_MST where emp_code='" + EMP_CODE.Text + "'", con)
            da9.Fill(ds9, "EMP_MST")
            If ds9.Tables(0).Rows.Count > 0 Then
                EMP_NAME.Text = ds9.Tables("EMP_MST").Rows(0)("emp_name").ToString
            End If
        End If
        ds9.Clear()
        ds9.Dispose()
        da9.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Edit.Click
        If SANCTIONED.Checked = False Then
            Call Enable()
            Save.Enabled = True
            Add.Enabled = False
            Find1.Enabled = False
            Revert.Enabled = True
            List1.Enabled = False
            exit1.Enabled = False
            Session("tran_leave_session") = "edit"
        Else
            Label32.Text = "Sanctioned Leave can't be Re-Editable..."
        End If
    End Sub

    Protected Sub Revert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Revert.Click
        Save.Enabled = False
        Add.Enabled = True
        Find1.Enabled = True
        Edit.Enabled = True
        Revert.Enabled = False
        List1.Enabled = True
        exit1.Enabled = True
    End Sub

    Protected Sub WO_List_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WO_List.Click
        Try
            Session("wo_emp") = IIf(EMP_CODE.Text = "", "0", EMP_CODE.Text).ToString
            Session("wo_frmdt") = FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy")
            Response.Redirect("List_Wo.aspx", False)
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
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
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and FRM_NO='" + str2.ToString + "'"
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
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and FRM_NO='" + str2.ToString + "'"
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
                If Ary_O(l) <> Ary_N(l) Or UCase(Ary_K(l)) = "EMP_CODE" Or UCase(Ary_K(l)) = "FRM_NO" Then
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

    Private Sub Log_Update2()
        Try
            Dim l As Integer = 0
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString
            Dim Final_O As String = ""
            Dim Final_N As String = ""
            Dim Final_K As String = ""
            Session("LOGACTION") = "edit"
            Final_K = "EMP_CODE,FRM_NO,APPL_DATE,FROM_DATE,TO_DATE,LEAVE_CODE,APPLIED,HALF,SANCTIONED,POSTED,REMARK"
            Final_N = "" + EMP_CODE.Text + "," + FRM_NO.Text + "," + APPL_DATE.Text + "," + FROM_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "," + TO_DATE.SelectedDate.ToString("dd-MMM-yyyy") + "," + LEAVE_CODE.SelectedItem.Text + "," + APPLIED.Text + "," + HALF.SelectedItem.Value + "," + IIf(SANCTIONED.Checked = True, "Y", "P") + "," + POSTED.Text + "," + REMARK.Text + ""
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Protected Sub LeaveRules_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveRules.Click
        'Mehul... Server side code...
        Dim file As New System.IO.FileInfo(HttpContext.Current.Request.PhysicalApplicationPath + "images\saibaba.jpg")
        Response.Clear()
        Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name)
        Response.AddHeader("Content-Length", file.Length.ToString)
        Response.ContentType = "image"
        Response.WriteFile(file.FullName)
    End Sub

    Private Sub effective_balance()
        Dim str As String = ""
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        str = "SELECT distinct l.EMP_CODE, isnull(sum(l1.APPLIED) ,'0') AS 'LB1',isnull(sum(l2.APPLIED), '0') as 'LB2',isnull(sum(l3.APPLIED),'0') as 'LB3',isnull(sum(l4.APPLIED) , '0') as 'LB4',isnull(sum(l5.APPLIED), '0') as 'LB5',isnull(sum(l6.APPLIED) ,'0') as 'LB6' FROM LV_FORM l left JOIN LV_FORM l1 ON l.EMP_CODE = l1.EMP_CODE and l1.LEAVE_CODE = (select lb1 from COMP_MST) and l1.LEAVE_CODE = l.LEAVE_CODE and l1.SANCTIONED ='P' and l.FRM_NO = l1.FRM_NO left JOIN LV_FORM l2 ON l.EMP_CODE = l2.EMP_CODE and l2.LEAVE_CODE = (select lb2 from COMP_MST) and l2.LEAVE_CODE = l.LEAVE_CODE and  l2.SANCTIONED ='P' and l.FRM_NO = l2.FRM_NO  left JOIN LV_FORM l3 ON l.EMP_CODE = l3.EMP_CODE and l3.LEAVE_CODE = (select lb3 from COMP_MST) and l3.LEAVE_CODE = l.LEAVE_CODE and l3.SANCTIONED ='P' and l.FRM_NO = l3.FRM_NO left JOIN LV_FORM l4 ON l.EMP_CODE = l4.EMP_CODE and l4.LEAVE_CODE = (select lb4 from COMP_MST) and l4.LEAVE_CODE = l.LEAVE_CODE and l4.SANCTIONED ='P' and l.FRM_NO = l4.FRM_NO left JOIN LV_FORM l5 ON l.EMP_CODE = l5.EMP_CODE and l5.LEAVE_CODE = (select lb5 from COMP_MST) and l5.LEAVE_CODE = l.LEAVE_CODE and l5.SANCTIONED ='P' and l.FRM_NO = l5.FRM_NO left JOIN LV_FORM l6 ON l.EMP_CODE = l6.EMP_CODE and l6.LEAVE_CODE = (select lb6 from COMP_MST) and l6.LEAVE_CODE = l.LEAVE_CODE and l6.SANCTIONED ='P' and l.FRM_NO = l6.FRM_NO where l.SANCTIONED ='P' and l.EMP_CODE = '" + EMP_CODE.Text.Trim + "' group by l.EMP_CODE Order by l.EMP_CODE  desc "
        da13 = New OleDbDataAdapter(str, con)
        da13.Fill(ds13, "LV_FORM")
        If ds13.Tables("LV_FORM").Rows.Count > 0 Then
            Label36.Text = ds13.Tables("LV_FORM").Rows(0)("LB1").ToString
            Label43.Text = CDbl(BL1.Text.Trim) - CDbl(Label36.Text.Trim)
            Label37.Text = ds13.Tables("LV_FORM").Rows(0)("LB2").ToString
            Label44.Text = CDbl(BL2.Text.Trim) - CDbl(Label37.Text.Trim)
            Label38.Text = ds13.Tables("LV_FORM").Rows(0)("LB3").ToString
            Label45.Text = CDbl(BL3.Text.Trim) - CDbl(Label38.Text.Trim)
            Label39.Text = ds13.Tables("LV_FORM").Rows(0)("LB4").ToString
            Label46.Text = CDbl(BL4.Text.Trim) - CDbl(Label39.Text.Trim)
            Label40.Text = ds13.Tables("LV_FORM").Rows(0)("LB5").ToString
            Label47.Text = CDbl(BL5.Text.Trim) - CDbl(Label40.Text.Trim)
            Label41.Text = ds13.Tables("LV_FORM").Rows(0)("LB6").ToString
            Label48.Text = CDbl(BL6.Text.Trim) - CDbl(Label41.Text.Trim)
        Else
            Label36.Text = "0.0"
            Label43.Text = CDbl(BL1.Text.Trim) - CDbl(Label36.Text.Trim)
            Label37.Text = "0.0"
            Label44.Text = CDbl(BL2.Text.Trim) - CDbl(Label37.Text.Trim)
            Label38.Text = "0.0"
            Label45.Text = CDbl(BL3.Text.Trim) - CDbl(Label38.Text.Trim)
            Label39.Text = "0.0"
            Label46.Text = CDbl(BL4.Text.Trim) - CDbl(Label39.Text.Trim)
            Label40.Text = "0.0"
            Label47.Text = CDbl(BL5.Text.Trim) - CDbl(Label40.Text.Trim)
            Label41.Text = "0.0"
            Label48.Text = CDbl(BL6.Text.Trim) - CDbl(Label41.Text.Trim)
        End If
        ds13.Clear()
        ds13.Dispose()
        da13.Dispose()
        con.Close()
        con.Dispose()
    End Sub
End Class