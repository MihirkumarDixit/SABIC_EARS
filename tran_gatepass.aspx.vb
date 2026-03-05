Imports System.Data.OleDb
Imports System.Data

Partial Class tran_gatepass
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim i As Integer = 0
    Dim ds As New DataSet
    Dim da As New OleDbDataAdapter
    Dim cmd As New OleDbCommand

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        PUNCHDATE.SelectedDate = Now.Date
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("page") = "tran_gatepass.aspx"
                If Not IsPostBack Then
                    Call Clear()
                    Call Fill_Data()
                End If
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Data()
        Dim str As String = ""
        Label1.Text = ""
        'MEHUL START
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        str = "select e.emp_code,e.emp_name,e.dept_code,punchdate,schshift,half1auth,half2auth,punch1,punch2,punch3,punch4,punch5,punch6 from punchrecord p,emp_mst e where e.emp_code=p.emp_code and e.emp_code='" + Trim(EMP_CODE.Text) + "' and punchdate='" + PUNCHDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and e.emp_code not in(select emp_code from GATEPASS_FORM where emp_code='" + Trim(EMP_CODE.Text) + "' and punchdate='" + PUNCHDATE.SelectedDate.ToString("dd-MMM-yyyy") + "')"
        da = New OleDbDataAdapter(str, con)
        da.Fill(ds, "PUNCHRECORD")
        If ds.Tables(0).Rows.Count = 0 Then
            If EMP_CODE.Text <> "" Then
                Label1.Text = "No Record Found"
            End If
            Exit Sub
        End If

        EMP_NAME.Text = IIf(ds.Tables(0).Rows(0)("EMP_NAME").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("EMP_NAME").ToString)
        SCHSHIFT.Text = IIf(ds.Tables(0).Rows(0)("SCHSHIFT").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("SCHSHIFT").ToString)
        DEPTCODE.Text = IIf(ds.Tables(0).Rows(0)("dept_code").ToString Is DBNull.Value, "", ds.Tables(0).Rows(0)("dept_code").ToString)

        p1.Text = IIf(ds.Tables(0).Rows(0)("PUNCH1").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH1").ToString)
        p2.Text = IIf(ds.Tables(0).Rows(0)("PUNCH2").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH2").ToString)
        p3.Text = IIf(ds.Tables(0).Rows(0)("PUNCH3").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH3").ToString)
        p4.Text = IIf(ds.Tables(0).Rows(0)("PUNCH4").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH4").ToString)
        p5.Text = IIf(ds.Tables(0).Rows(0)("PUNCH5").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH5").ToString)
        p6.Text = IIf(ds.Tables(0).Rows(0)("PUNCH6").ToString Is DBNull.Value, "-", ds.Tables(0).Rows(0)("PUNCH6").ToString)

        HALF1AUTH.SelectedValue = IIf(ds.Tables(0).Rows(0)("HALF1AUTH").ToString Is DBNull.Value, 0, ds.Tables(0).Rows(0)("HALF1AUTH").ToString)
        HALF2AUTH.SelectedValue = IIf(ds.Tables(0).Rows(0)("HALF2AUTH").ToString Is DBNull.Value, 0, ds.Tables(0).Rows(0)("HALF2AUTH").ToString)

        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'MEHUL END SUCCESSFULL WORKING THIS CODE
    End Sub

    Private Sub Clear()
        PUNCHDATE.SelectedDate = Now.Date
        EMP_CODE.Text = ""
        EMP_NAME.Text = ""
        DEPTCODE.Text = ""
        SCHSHIFT.Text = ""
        PUNCH1.Text = ""
        PUNCH2.Text = ""
        PUNCH3.Text = ""
        PUNCH4.Text = ""
        PUNCH5.Text = ""
        PUNCH6.Text = ""
        HALF1AUTH.SelectedIndex = 0
        HALF2AUTH.SelectedIndex = 0
        NOTE.Text = ""
        Label1.Text = ""
    End Sub

    Protected Sub Search_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Search.Click
        Call Fill_Data()
    End Sub

    Protected Sub btn_Clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Clear.Click
        Call Clear()
    End Sub

    Protected Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub btn_Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Save.Click
        Try
            'MEHUL START
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            cmd = New OleDbCommand("insert into GATEPASS_FORM(emp_code,punchdate,approve_date,half1auth,half2auth,punch1,punch2,punch3,punch4,punch5,punch6,req_type,approve,approve_by,note) values('" + Trim(EMP_CODE.Text) + "','" + PUNCHDATE.SelectedDate.ToString("dd-MMM-yyyy") + "','" + Now.Date.ToString("dd-MMM-yyyy") + "','" + HALF1AUTH.SelectedValue + "','" + HALF2AUTH.SelectedValue + "','" + PUNCH1.Text + "','" + PUNCH2.Text + "','" + PUNCH3.Text + "','" + PUNCH4.Text + "','" + PUNCH5.Text + "','" + PUNCH6.Text + "','P','P','" + Session("uid").ToString + "','" + NOTE.Text + "')", con)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                Clear()
                Label1.Text = "Record Save Successfully..."
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class