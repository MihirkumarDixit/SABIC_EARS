Imports System.Data.OleDb
Imports System.Data
Imports System.Text

Partial Class tran_scheduledit
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds, ds2 As New DataSet
    Dim da, da2 As New OleDbDataAdapter
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                'MEHUL...
                Session("teb") = "punchrecord"
                Session("listqry") = "emp_code,punchdate,schshift,schstatus"
                Session("prkey") = "EMP_CODE"
                Session("list") = "emp_code,punchdate,schshift,schstatus"
                Session("page") = "tran_scheduledit.aspx"
                If Not IsPostBack Then
                    For i As Integer = CInt(Now.Date.Year) - 1 To CInt(Now.Date.Year) + 4
                        YEAR.Items.Add(i)
                    Next
                    YEAR.SelectedValue = Now.Date.Year.ToString
                    MONTH.SelectedValue = Now.Date.Month.ToString
                    con = conn.RET_CONN()
                    If con.State = ConnectionState.Closed Then con.Open()
                    da = New OleDbDataAdapter("select SHIFT_CODE from SHIFT_MST order by SHIFT_CODE", con)
                    da.Fill(ds, "SHIFT_MST")
                    For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                        DLA1.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA2.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA3.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA4.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA5.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA6.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA7.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA8.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA9.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA10.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA11.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA12.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA13.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA14.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA15.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA16.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA17.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA18.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA19.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA20.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA21.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA22.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA23.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA24.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA25.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA26.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA27.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA28.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA29.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA30.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                        DLA31.Items.Add(ds.Tables(0).Rows(i)("SHIFT_CODE").ToString)
                    Next
                    ds.Clear()
                    ds.Dispose()
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                End If
            End If
            Label32.Text = ""
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub Find1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Find1.Click
        Dim dt As String = "", s As String = ""
        Dim d As Date
        Dim i As Integer = 0,c As Integer = 0
        Try
            lbl_dis()
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            '---Start---27-Feb-2026---Check for schedule available or not---
            Using da As New OleDbDataAdapter("select isnull(SCHSHIFT,'') as SCHSHIFT,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where EMP_CODE = ? and month(punchdate) = ? and year(punchdate) = ?", con)

                da.SelectCommand.Parameters.AddWithValue("?", EMP_CODE.Text.Trim())
                da.SelectCommand.Parameters.AddWithValue("?", MONTH.SelectedValue.ToString())
                da.SelectCommand.Parameters.AddWithValue("?", YEAR.SelectedValue.ToString())

                Using ds As New DataSet()
                    da.Fill(ds)

                    If Not ds.Tables(0).Rows.Count > 0 Then

                        Call Clear_Control()
                        Call Disable_Control()
                        Edit1.Enabled = False
                        Label32.Text = "No schedule Found for Employee: " + EMP_CODE.Text.Trim()
                        Exit Sub
                    End If
                End Using
            End Using
            '---End---27-Feb-2026---Check for schedule available or not---

            If MONTH.SelectedValue = "02".ToString Then
                If ((YEAR.SelectedValue.ToString Mod 4 = 0) And (YEAR.SelectedValue.ToString Mod 100 <> 0)) Or (YEAR.SelectedValue.ToString Mod 400 = 0) Then
                    c = 29
                Else
                    c = 28
                End If
            Else
                If MONTH.SelectedValue = "04".ToString Or MONTH.SelectedValue = "06".ToString Or MONTH.SelectedValue = "09".ToString Or MONTH.SelectedValue = "11".ToString Then
                    c = 30
                Else
                    c = 31
                End If
            End If
            Try
                For i = 1 To c
                    If i <= 9 Then
                        d = New Date(YEAR.SelectedValue, MONTH.SelectedValue, "0" + i.ToString)
                        s = "0" + i.ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                    Else
                        d = New Date(YEAR.SelectedValue, MONTH.SelectedValue, i.ToString)
                        s = i.ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                    End If
                    dt = ""
                    ds2.Clear()
                    dt = Format(d, "dd-MMM-yyyy")
                    da2 = New OleDbDataAdapter("select isnull(SCHSHIFT,'') as SCHSHIFT,isnull(SCHSTATUS,'') as SCHSTATUS from PUNCHRECORD where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE='" + dt.ToString + "'", con)
                    da2.Fill(ds2, "PUNCHRECORD")

                    If (ds2.Tables("PUNCHRECORD").Rows.Count > 0) Then  'Add if block to skip in case of no suchedule available for specific date. i.e any employee joind on 3ed on any month in that case without if block give error and not fill for other dates.

                        Select Case s
                            Case "01".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA1.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB1.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "02".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA2.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB2.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "03".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA3.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB3.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "04".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA4.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB4.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "05".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA5.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB5.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "06".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA6.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB6.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "07".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA7.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB7.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "08".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA8.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB8.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "09".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA9.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB9.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "10".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA10.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB10.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "11".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA11.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB11.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "12".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA12.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB12.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "13".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA13.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB13.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "14".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA14.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB14.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "15".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA15.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB15.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "16".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA16.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB16.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "17".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA17.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB17.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "18".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA18.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB18.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "19".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA19.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB19.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "20".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA20.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB20.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "21".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA21.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB21.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "22".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA22.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB22.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "23".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA23.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB23.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "24".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA24.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB24.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "25".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA25.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB25.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "26".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA26.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB26.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "27".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA27.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB27.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "28".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA28.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB28.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "29".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA29.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB29.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "30".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA30.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB30.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                            Case "31".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                                DLA31.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSHIFT").ToString)
                                DLB31.SelectedValue = Trim(ds2.Tables(0).Rows(0)("SCHSTATUS").ToString)
                        End Select
                    End If
                    'dt = ""
                    'ds2.Clear()
                Next
                Label32.Text = ""
                Edit1.Enabled = True

            Catch ex As Exception
                Call Clear_Control()
                Call Disable_Control()
                Edit1.Enabled = False
                Label32.Text = "No Record Found"
            End Try
            ds2.Clear()
            ds2.Dispose()
            da2.Dispose()
            con.Close()
            con.Dispose()
            chk()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub lbl_dis()
        Label1.Visible = True
        Label2.Visible = True
        Label3.Visible = True
        Label4.Visible = True
        Label5.Visible = True
        Label6.Visible = True
        Label7.Visible = True
        Label8.Visible = True
        Label9.Visible = True
        Label10.Visible = True
        Label11.Visible = True
        Label12.Visible = True
        Label13.Visible = True
        Label14.Visible = True
        Label15.Visible = True
        Label16.Visible = True
        Label17.Visible = True
        Label18.Visible = True
        Label19.Visible = True
        Label20.Visible = True
        Label21.Visible = True
        Label29.Visible = True
        Label30.Visible = True
        Label31.Visible = True
        Label22.Visible = True
        Label23.Visible = True
        Label24.Visible = True
        Label25.Visible = True
        Label26.Visible = True
        Label27.Visible = True
        Label28.Visible = True
    End Sub

    Protected Sub chk()
        'Dim lp As Integer = YEAR.SelectedItem.Text.ToString
        Try
            If MONTH.SelectedItem.Text = "02".ToString Then
                If ((YEAR.SelectedItem.Text.ToString Mod 4 = 0) And (YEAR.SelectedItem.Text.ToString Mod 100 <> 0)) Or (YEAR.SelectedItem.Text.ToString Mod 400 = 0) Then
                    Label29.Visible = True
                    DLA29.Visible = True
                    DLB29.Visible = True

                    Label30.Visible = False
                    DLA30.Visible = False
                    DLB30.Visible = False

                    Label31.Visible = False
                    DLA31.Visible = False
                    DLB31.Visible = False
                Else
                    Label29.Visible = False
                    DLA29.Visible = False
                    DLB29.Visible = False

                    Label30.Visible = False
                    DLA30.Visible = False
                    DLB30.Visible = False

                    Label31.Visible = False
                    DLA31.Visible = False
                    DLB31.Visible = False
                End If

            ElseIf MONTH.SelectedItem.Text = "04".ToString Or MONTH.SelectedItem.Text = "06".ToString Or MONTH.SelectedItem.Text = "09".ToString Or MONTH.SelectedItem.Text = "11".ToString Then
                Label29.Visible = True
                DLA29.Visible = True
                DLB29.Visible = True

                Label30.Visible = True
                DLA30.Visible = True
                DLB30.Visible = True

                Label31.Visible = False
                DLA31.Visible = False
                DLB31.Visible = False
            Else
                Label29.Visible = True
                DLA29.Visible = True
                DLB29.Visible = True

                Label30.Visible = True
                DLA30.Visible = True
                DLB30.Visible = True

                Label31.Visible = True
                DLA31.Visible = True
                DLB31.Visible = True
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Edit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Edit1.Click
        Try
            Edit1.Enabled = False
            EMP_CODE.Enabled = False
            MONTH.Enabled = False
            YEAR.Enabled = False
            Save1.Enabled = True
            Revert1.Enabled = True
            exit1.Enabled = False
            Find1.Enabled = False

            DLA1.Enabled = True
            DLB1.Enabled = True

            DLA2.Enabled = True
            DLB2.Enabled = True

            DLA3.Enabled = True
            DLB3.Enabled = True

            DLA4.Enabled = True
            DLB4.Enabled = True

            DLA5.Enabled = True
            DLB5.Enabled = True

            DLA6.Enabled = True
            DLB6.Enabled = True

            DLA7.Enabled = True
            DLB7.Enabled = True

            DLA8.Enabled = True
            DLB8.Enabled = True

            DLA9.Enabled = True
            DLB9.Enabled = True

            DLA10.Enabled = True
            DLB10.Enabled = True

            DLA11.Enabled = True
            DLB11.Enabled = True

            DLA12.Enabled = True
            DLB12.Enabled = True

            DLA13.Enabled = True
            DLB13.Enabled = True

            DLA14.Enabled = True
            DLB14.Enabled = True

            DLA15.Enabled = True
            DLB15.Enabled = True

            DLA16.Enabled = True
            DLB16.Enabled = True

            DLA17.Enabled = True
            DLB17.Enabled = True

            DLA18.Enabled = True
            DLB18.Enabled = True

            DLA19.Enabled = True
            DLB19.Enabled = True

            DLA20.Enabled = True
            DLB20.Enabled = True

            DLA21.Enabled = True
            DLB21.Enabled = True

            DLA22.Enabled = True
            DLB22.Enabled = True

            DLA23.Enabled = True
            DLB23.Enabled = True

            DLA24.Enabled = True
            DLB24.Enabled = True

            DLA25.Enabled = True
            DLB25.Enabled = True

            DLA26.Enabled = True
            DLB26.Enabled = True

            DLA27.Enabled = True
            DLB27.Enabled = True

            DLA28.Enabled = True
            DLB28.Enabled = True

            DLA29.Enabled = True
            DLB29.Enabled = True

            DLA30.Enabled = True
            DLB30.Enabled = True

            DLA31.Enabled = True
            DLB31.Enabled = True
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Save1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save1.Click
        Dim d As Date
        Dim i As Integer = 0, c As Integer = 0, l As Integer = 0
        Dim s As String = "", dt As String = "", s1 As String = "", s2 As String = ""
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            'Edit1.Enabled = True       'MIHIR 19-MAR-2015
            EMP_CODE.Enabled = True
            MONTH.Enabled = True
            YEAR.Enabled = True
            Save1.Enabled = False
            Revert1.Enabled = True
            exit1.Enabled = True
            Find1.Enabled = True

            If MONTH.SelectedValue = "02".ToString Then
                If ((YEAR.SelectedValue.ToString Mod 4 = 0) And (YEAR.SelectedValue.ToString Mod 100 <> 0)) Or (YEAR.SelectedValue.ToString Mod 400 = 0) Then
                    c = 29
                Else
                    c = 28
                End If
            End If

            If MONTH.SelectedValue = "04".ToString Or MONTH.SelectedValue = "06".ToString Or MONTH.SelectedValue = "09".ToString Or MONTH.SelectedValue = "11".ToString Then
                c = 30
            Else
                c = 31
            End If

            Try
                For i = 1 To c
                    If i <= 9 Then
                        d = New Date(YEAR.SelectedValue, MONTH.SelectedValue, "0" + i.ToString)
                        s = "0" + i.ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                    Else
                        d = New Date(YEAR.SelectedValue, MONTH.SelectedValue, i.ToString)
                        s = i.ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                    End If
                    dt = Format(d, "dd-MMM-yyyy")

                    Select Case s
                        Case "01".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA1.SelectedValue
                            s2 = DLB1.SelectedValue
                        Case "02".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA2.SelectedValue
                            s2 = DLB2.SelectedValue
                        Case "03".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA3.SelectedValue
                            s2 = DLB3.SelectedValue
                        Case "04".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA4.SelectedValue
                            s2 = DLB4.SelectedValue
                        Case "05".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA5.SelectedValue
                            s2 = DLB5.SelectedValue
                        Case "06".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA6.SelectedValue
                            s2 = DLB6.SelectedValue
                        Case "07".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA7.SelectedValue
                            s2 = DLB7.SelectedValue
                        Case "08".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA8.SelectedValue
                            s2 = DLB8.SelectedValue
                        Case "09".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA9.SelectedValue
                            s2 = DLB9.SelectedValue
                        Case "10".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA10.SelectedValue
                            s2 = DLB10.SelectedValue
                        Case "11".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA11.SelectedValue
                            s2 = DLB11.SelectedValue
                        Case "12".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA12.SelectedValue
                            s2 = DLB12.SelectedValue
                        Case "13".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA13.SelectedValue
                            s2 = DLB13.SelectedValue
                        Case "14".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA14.SelectedValue
                            s2 = DLB14.SelectedValue
                        Case "15".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA15.SelectedValue
                            s2 = DLB15.SelectedValue
                        Case "16".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA16.SelectedValue
                            s2 = DLB16.SelectedValue
                        Case "17".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA17.SelectedValue
                            s2 = DLB17.SelectedValue
                        Case "18".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA18.SelectedValue
                            s2 = DLB18.SelectedValue
                        Case "19".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA19.SelectedValue
                            s2 = DLB19.SelectedValue
                        Case "20".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA20.SelectedValue
                            s2 = DLB20.SelectedValue
                        Case "21".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA21.SelectedValue
                            s2 = DLB21.SelectedValue
                        Case "22".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA22.SelectedValue
                            s2 = DLB22.SelectedValue
                        Case "23".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA23.SelectedValue
                            s2 = DLB23.SelectedValue
                        Case "24".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA24.SelectedValue
                            s2 = DLB24.SelectedValue
                        Case "25".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA25.SelectedValue
                            s2 = DLB25.SelectedValue
                        Case "26".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA26.SelectedValue
                            s2 = DLB26.SelectedValue
                        Case "27".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA27.SelectedValue
                            s2 = DLB27.SelectedValue
                        Case "28".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA28.SelectedValue
                            s2 = DLB28.SelectedValue
                        Case "29".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA29.SelectedValue
                            s2 = DLB29.SelectedValue
                        Case "30".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA30.SelectedValue
                            s2 = DLB30.SelectedValue
                        Case "31".ToString + "/" + MONTH.SelectedValue + "/" + YEAR.SelectedValue
                            s1 = DLA31.SelectedValue
                            s2 = DLB31.SelectedValue
                    End Select
                    'before update Log
                    Log_before_Update(dt.ToString, EMP_CODE.Text)
                    '
                    If s1 <> "" Then
                        cmd = New OleDbCommand("update PUNCHRECORD set SHIFT_CODE='" + s1 + "',SCHSHIFT='" + s1 + "',SCHSFT='" + s1 + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE='" + dt.ToString + "' and (shift_code<>'" + s1 + "' or schshift<>'" + s1 + "' or schsft<>'" + s1 + "')", con)
                        l += cmd.ExecuteNonQuery()

                        cmd = New OleDbCommand("update PUNCHRECORD set SCHSTATUS='" + s2 + "',SCHSTAT='" + s2 + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE='" + dt.ToString + "' and (schstatus<>'" + s2 + "' or schstat<>'" + s2 + "')", con)
                        l += cmd.ExecuteNonQuery()
                    End If
                    'If s2 <> "" Then
                    '    cmd2 = New OleDbCommand("update PUNCHRECORD set SCHSTATUS='" + s2 + "',SCHSTAT='" + s2 + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE='" + dt.ToString + "' and (schstatus<>'" + s2 + "' or schstat<>'" + s2 + "')", con)
                    '    l += cmd2.ExecuteNonQuery()
                    'End If
                    'cmd = New OleDbCommand("update PUNCHRECORD set SHIFT_CODE='" + s1 + "',SCHSHIFT='" + s1 + "',SCHSFT='" + s1 + "',SCHSTATUS='" + s2 + "',SCHSTAT='" + s2 + "' where EMP_CODE='" + EMP_CODE.Text + "' and PUNCHDATE='" + dt.ToString + "'", con)
                    'l += cmd.ExecuteNonQuery()
                    'before after Log
                    Log_after_Update(dt.ToString, EMP_CODE.Text)
                    '
                    s1 = ""
                    s2 = ""
                Next
                If l > 0 Then
                    Label32.Text = "Record Updated Successfully ..."
                    Call Disable_Control()
                Else
                    Label32.Text = "Record Not Updated"
                End If
            Catch ex As Exception
                Label32.Text = ex.Message.ToString
            End Try
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub Revert1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Revert1.Click
        Try
            Dim pg As Page = HttpContext.Current.Handler
            EMP_CODE.Focus()
            Response.Redirect("tran_scheduledit.aspx", False)
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub EMP_CODE_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_CODE.TextChanged
        Try
            EMP_NAME.Text = ""
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            da = New OleDbDataAdapter("select EMP_CODE,isnull(EMP_NAME,'') as EMP_NAME from EMP_MST where EMP_CODE='" + EMP_CODE.Text + "'", con)
            da.Fill(ds, "EMP_MST")
            If ds.Tables(0).Rows.Count > 0 Then
                EMP_NAME.Text = Convert.ToString(ds.Tables("EMP_MST").Rows(0)("EMP_NAME"))
                Label32.Text = ""
                Call Clear_Control()
            Else
                Label32.Text = "No Record Found"
                EMP_NAME.Text = ""
                Call Clear_Control()
                Call Disable_Control()
            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
            Edit1.Enabled = False
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Disable_Control()
        'MEH
        Try
            DLA1.Enabled = False
            DLB1.Enabled = False
            DLA2.Enabled = False
            DLB2.Enabled = False
            DLA3.Enabled = False
            DLB3.Enabled = False
            DLA4.Enabled = False
            DLB4.Enabled = False
            DLA5.Enabled = False
            DLB5.Enabled = False
            DLA6.Enabled = False
            DLB6.Enabled = False
            DLA7.Enabled = False
            DLB7.Enabled = False
            DLA8.Enabled = False
            DLB8.Enabled = False
            DLA9.Enabled = False
            DLB9.Enabled = False
            DLA10.Enabled = False
            DLB10.Enabled = False
            DLA11.Enabled = False
            DLB11.Enabled = False
            DLA12.Enabled = False
            DLB12.Enabled = False
            DLA13.Enabled = False
            DLB13.Enabled = False
            DLA14.Enabled = False
            DLB14.Enabled = False
            DLA15.Enabled = False
            DLB15.Enabled = False
            DLA16.Enabled = False
            DLB16.Enabled = False
            DLA17.Enabled = False
            DLB17.Enabled = False
            DLA18.Enabled = False
            DLB18.Enabled = False
            DLA19.Enabled = False
            DLB19.Enabled = False
            DLA20.Enabled = False
            DLB20.Enabled = False
            DLA21.Enabled = False
            DLB21.Enabled = False
            DLA22.Enabled = False
            DLB22.Enabled = False
            DLA23.Enabled = False
            DLB23.Enabled = False
            DLA24.Enabled = False
            DLB24.Enabled = False
            DLA25.Enabled = False
            DLB25.Enabled = False
            DLA26.Enabled = False
            DLB26.Enabled = False
            DLA27.Enabled = False
            DLB27.Enabled = False
            DLA28.Enabled = False
            DLB28.Enabled = False
            DLA29.Enabled = False
            DLB29.Enabled = False
            DLA30.Enabled = False
            DLB30.Enabled = False
            DLA31.Enabled = False
            DLB31.Enabled = False
        Catch ex As Exception
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
        End Try
        'meh
    End Sub

    Private Sub Clear_Control()
        'MEH
        Try
            DLA1.Text = ""
            DLB1.Text = ""
            DLA2.Text = ""
            DLB2.Text = ""
            DLA3.Text = ""
            DLB3.Text = ""
            DLA4.Text = ""
            DLB4.Text = ""
            DLA5.Text = ""
            DLB5.Text = ""
            DLA6.Text = ""
            DLB6.Text = ""
            DLA7.Text = ""
            DLB7.Text = ""
            DLA8.Text = ""
            DLB8.Text = ""
            DLA9.Text = ""
            DLB9.Text = ""
            DLA10.Text = ""
            DLB10.Text = ""
            DLA11.Text = ""
            DLB11.Text = ""
            DLA12.Text = ""
            DLB12.Text = ""
            DLA13.Text = ""
            DLB13.Text = ""
            DLA14.Text = ""
            DLB14.Text = ""
            DLA15.Text = ""
            DLB15.Text = ""
            DLA16.Text = ""
            DLB16.Text = ""
            DLA17.Text = ""
            DLB17.Text = ""
            DLA18.Text = ""
            DLB18.Text = ""
            DLA19.Text = ""
            DLB19.Text = ""
            DLA20.Text = ""
            DLB20.Text = ""
            DLA21.Text = ""
            DLB21.Text = ""
            DLA22.Text = ""
            DLB22.Text = ""
            DLA23.Text = ""
            DLB23.Text = ""
            DLA24.Text = ""
            DLB24.Text = ""
            DLA25.Text = ""
            DLB25.Text = ""
            DLA26.Text = ""
            DLB26.Text = ""
            DLA27.Text = ""
            DLB27.Text = ""
            DLA28.Text = ""
            DLB28.Text = ""
            DLA29.Text = ""
            DLB29.Text = ""
            DLA30.Text = ""
            DLB30.Text = ""
            DLA31.Text = ""
            DLB31.Text = ""
        Catch ex As Exception
            'Response.Redirect("<script>alert('Error " + ex.Message + "')</script>")
        End Try
        'meh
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
            Dim flg As Boolean = False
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
                If Ary_O(l) <> Ary_N(l) Then
                    Final_O = Final_O + Ary_O(l) + ","
                    Final_K = Final_K + Ary_K(l) + ","
                    Final_N = Final_N + Ary_N(l) + ","
                    flg = True
                End If
            Next
            If flg = True Then
                Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
                Cmd_Log.ExecuteNonQuery()
            End If
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Protected Sub MONTH_SelectedIndexChanged(sender As Object, e As EventArgs) Handles MONTH.SelectedIndexChanged
        Try
            Call Find1_Click(sender, e)     'MIHIR 19-MAR-2015
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub YEAR_SelectedIndexChanged(sender As Object, e As EventArgs) Handles YEAR.SelectedIndexChanged
        Try
            Call Find1_Click(sender, e)     'MIHIR 19-MAR-2015
        Catch ex As Exception
        End Try
    End Sub

End Class