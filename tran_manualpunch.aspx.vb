Imports System.Data.OleDb
Imports System.Data

Partial Class tran_manualpunch
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim i As Integer = 0
    Dim ds, Ods1 As New DataSet
    Dim da, Oda1 As New OleDbDataAdapter

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Session.LCID = 2057
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "PUNCHRECORD"
                Session("listqry") = "EMP_CODE,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK"
                Session("prkey") = "EMP_CODE,PUNCHDATE"
                Session("list") = "EMP_CODE,convert(char,PUNCHDATE,103) as PUNCHDATE"
                Session("page") = "tran_manualpunch.aspx"
                If Not IsPostBack Then
                    Call Clear()
                    Call Fill_Shift()
                    Call Fill_Data()
                End If
                ' PUNCH1.Text = DateTime.Now.ToString("HH:mm")
            End If
            'MEHUL
            Session("list_emp_code") = EMP_CODE.Text
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Data()
        Dim str As String = ""
        'MEHUL TESTING START
        con = conn.RET_CONN()
        SCHSTATUS.Enabled = False   '---MIHIR 27-AUG-2015
        If con.State = ConnectionState.Closed Then con.Open()
        If Session("list_page") = "true" And Session("Where") <> "" Then
            Dim a As Array = CStr(Session("Where")).Split(","c)
            If a.Length > 0 Then
                Dim b As Array = a(1).Split("/"c)
                Dim d As Date = New Date(b(2).ToString.Substring(0, 4), b(1).ToString, b(0).ToString)
                a(1) = Format(d, "dd/MMM/yyyy")

                str = "select p.EMP_CODE,EMP_NAME,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK from PUNCHRECORD p,EMP_MST e where p.emp_code=e.emp_code and punchdate='" + a(1) + "' and p.EMP_CODE='" + a(0) + "' order by p.EMP_CODE,PUNCHDATE"
            End If
        ElseIf EMP_CODE.Text <> "" Then
            If Session("utype") = "S" Then
                str = "select p.EMP_CODE,EMP_NAME,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK from PUNCHRECORD p,EMP_MST e where p.emp_code=e.emp_code and p.EMP_CODE='" + EMP_CODE.Text + "' and punchdate=(select max(punchdate) from punchrecord where EMP_CODE='" + EMP_CODE.Text + "') order by p.EMP_CODE,PUNCHDATE"
            ElseIf Session("utype") = "D" Then
                str = "select p.EMP_CODE,EMP_NAME,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK from PUNCHRECORD p,EMP_MST e where p.emp_code=e.emp_code and p.EMP_CODE='" + EMP_CODE.Text + "' and punchdate=(select max(punchdate) from punchrecord where EMP_CODE='" + EMP_CODE.Text + "')  AND P.EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE OFFICER1='" + Session("USER_NAME") + "' OR OFFICER2='" + Session("USER_NAME") + "'  union SELECT EMP_CODE FROM EMP_MST WHERE EMP_CODE='" + Session("USER_NAME") + "' ) order by p.EMP_CODE,PUNCHDATE"
            End If

            'str = "select p.EMP_CODE,EMP_NAME,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK from PUNCHRECORD p,EMP_MST e where p.emp_code=e.emp_code and p.EMP_CODE='" + EMP_CODE.Text + "' and punchdate=(select max(punchdate) from punchrecord where EMP_CODE='" + EMP_CODE.Text + "') order by p.EMP_CODE,PUNCHDATE"


        Else
            str = "select top 1 p.EMP_CODE,EMP_NAME,PUNCHDATE,SCHSHIFT,SCHSTATUS,PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6,DA1,DA2,DA3,DA4,DA5,DA6,HALF1AUTH,HALF2AUTH,HALF1,HALF2,MUSTHALF1,MUSTHALF2,EARLYCOME,EARLYOUT,HRSWORKED,PUNCHABS,LATECOME,OVERSTAY,OVERTIME,ERRORCODE,REMARK from PUNCHRECORD p,EMP_MST e where p.emp_code=e.emp_code and punchdate='" + Now.Date.ToString("dd-MMM-yyyy") + "' order by p.EMP_CODE,PUNCHDATE"
        End If
        da = New OleDbDataAdapter(str, con)
        da.Fill(ds, "PUNCHRECORD")
        If ds.Tables(0).Rows.Count = 0 Then
            If EMP_CODE.Text <> "" Then
                EMP_NAME.Text = ""
                Label1.Text = "No Record Found"
                'mehul
                Session("Label1.Text") = "No Record Found"
                'mehul end
            End If
            Exit Sub
        End If

        EMP_CODE.Text = ds.Tables(0).Rows(0)("EMP_CODE").ToString
        EMP_NAME.Text = IIf(ds.Tables(0).Rows(0)("EMP_NAME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("EMP_NAME").ToString)
        PUNCHDATE.SelectedDate = IIf(ds.Tables(0).Rows(0)("PUNCHDATE").ToString Is DBNull.Value, Now.Date.ToString, ds.Tables(0).Rows(0)("PUNCHDATE").ToString)
        'SCHSHIFT.SelectedItem.Text = IIf(ds.Tables(0).Rows(0)("SCHSHIFT").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("SCHSHIFT").ToString)
        SCHSHIFT.SelectedValue = IIf(ds.Tables(0).Rows(0)("SCHSHIFT").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("SCHSHIFT").ToString)
        SCHSTATUS.Text = IIf(ds.Tables(0).Rows(0)("SCHSTATUS").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("SCHSTATUS").ToString)

        PUNCH1.Text = IIf(ds.Tables(0).Rows(0)("PUNCH1").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH1").ToString)
        PUNCH2.Text = IIf(ds.Tables(0).Rows(0)("PUNCH2").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH2").ToString)
        PUNCH3.Text = IIf(ds.Tables(0).Rows(0)("PUNCH3").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH3").ToString)
        PUNCH4.Text = IIf(ds.Tables(0).Rows(0)("PUNCH4").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH4").ToString)
        PUNCH5.Text = IIf(ds.Tables(0).Rows(0)("PUNCH5").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH5").ToString)
        PUNCH6.Text = IIf(ds.Tables(0).Rows(0)("PUNCH6").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCH6").ToString)
        DA1.Text = IIf(ds.Tables(0).Rows(0)("DA1").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA1").ToString)
        DA2.Text = IIf(ds.Tables(0).Rows(0)("DA2").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA2").ToString)
        DA3.Text = IIf(ds.Tables(0).Rows(0)("DA3").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA3").ToString)
        DA4.Text = IIf(ds.Tables(0).Rows(0)("DA4").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA4").ToString)
        DA5.Text = IIf(ds.Tables(0).Rows(0)("DA5").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA5").ToString)
        DA6.Text = IIf(ds.Tables(0).Rows(0)("DA6").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("DA6").ToString)

        HALF1AUTH.Text = IIf(ds.Tables(0).Rows(0)("HALF1AUTH").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("HALF1AUTH").ToString)
        HALF2AUTH.Text = IIf(ds.Tables(0).Rows(0)("HALF2AUTH").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("HALF2AUTH").ToString)
        HALF1.Text = IIf(ds.Tables(0).Rows(0)("HALF1").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("HALF1").ToString)
        HALF2.Text = IIf(ds.Tables(0).Rows(0)("HALF2").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("HALF2").ToString)
        MUSTHALF1.Text = IIf(ds.Tables(0).Rows(0)("MUSTHALF1").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("MUSTHALF1").ToString)
        MUSTHALF2.Text = IIf(ds.Tables(0).Rows(0)("MUSTHALF2").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("MUSTHALF2").ToString)

        EARLYCOME.Text = IIf(ds.Tables(0).Rows(0)("EARLYCOME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("EARLYCOME").ToString)
        EARLYOUT.Text = IIf(ds.Tables(0).Rows(0)("EARLYOUT").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("EARLYOUT").ToString)
        HRSWORKED.Text = IIf(ds.Tables(0).Rows(0)("HRSWORKED").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("HRSWORKED").ToString)
        PUNCHABS.Text = IIf(ds.Tables(0).Rows(0)("PUNCHABS").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("PUNCHABS").ToString)
        LATECOME.Text = IIf(ds.Tables(0).Rows(0)("LATECOME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("LATECOME").ToString)
        OVERSTAY.Text = IIf(ds.Tables(0).Rows(0)("OVERSTAY").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("OVERSTAY").ToString)
        OVERTIME.Text = IIf(ds.Tables(0).Rows(0)("OVERTIME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("OVERTIME").ToString)
        ERRORCODE.Text = IIf(ds.Tables(0).Rows(0)("ERRORCODE").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("ERRORCODE").ToString)
        REMARK.Text = IIf(ds.Tables(0).Rows(0)("REMARK").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("REMARK").ToString)

        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'MEHUL END SUCCESSFULL WORKING THIS CODE
    End Sub

    Protected Sub EMP_CODE_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EMP_CODE.TextChanged
        Try
            If EMP_CODE.Text <> "" Then
                Call Clear()
                Call Fill_Data()
            Else
                EMP_CODE.Text = ""
                Label1.Text = "No Record Found"
                'mehul
                Session("Label1.Text") = "No Record Found"
                'mehul end
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Clear()
        Session.LCID = 2057
        Dim dt As Date = Now.Date
        PUNCHDATE.SelectedDate = dt.ToString
        SCHSHIFT.SelectedIndex = 0
        SCHSHIFT.SelectedItem.Text = ""
        SCHSTATUS.Text = ""
        PUNCH1.Text = ""
        PUNCH2.Text = ""
        PUNCH3.Text = ""
        PUNCH4.Text = ""
        PUNCH5.Text = ""
        PUNCH6.Text = ""
        DA1.Text = ""
        DA2.Text = ""
        DA3.Text = ""
        DA4.Text = ""
        DA5.Text = ""
        DA6.Text = ""
        HALF1.Text = ""
        HALF2.Text = ""
        HALF1AUTH.SelectedIndex = 0
        HALF1AUTH.SelectedItem.Text = ""
        HALF2AUTH.SelectedIndex = 0
        HALF2AUTH.SelectedItem.Text = ""
        MUSTHALF1.Text = ""
        MUSTHALF2.Text = ""
        EARLYCOME.Text = ""
        EARLYOUT.Text = ""
        LATECOME.Text = ""
        OVERSTAY.Text = ""
        OVERTIME.Text = ""
        HRSWORKED.Text = ""
        PUNCHABS.Text = ""
        ERRORCODE.Text = ""
        REMARK.Text = ""
        Label1.Text = ""
    End Sub

    Private Sub Fill_Shift()
        Dim c As Integer = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        SCHSHIFT.Items.Clear()
        Oda1 = New OleDbDataAdapter("select shift_code,shift_name from shift_mst order by shift_code asc", con)
        Oda1.Fill(Ods1, "shift_mst")
        c = Ods1.Tables("shift_mst").Rows.Count
        SCHSHIFT.Items.Add("")
        If c > 0 Then
            For i = 0 To c - 1
                SCHSHIFT.Items.Add(Ods1.Tables("shift_mst").Rows(i)("shift_code").ToString)
            Next
        End If
        Ods1.Clear()
        Ods1.Dispose()
        Oda1.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub btnctrl_BeforeSave() Handles btnctrl.BeforeSave
        If SCHSTATUS.Text = "WO" Or SCHSTATUS.Text = "PH" Or SCHSTATUS.Text = "" Then
            Label1.Text = ""
        Else
            Label1.Text = "STATUS NOT VALID"
            'Response.Write("<script>alert('STATUS NOT VALID')</script>")
            btnctrl.B4_SAVE_STATE = False
        End If
    End Sub
End Class