Imports System.Data.OleDb
Imports System.Data

Partial Class tran_gatepass_request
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
                Session("page") = "tran_gatepass_request.aspx"
                If Not IsPostBack Then
                    Call Fill_Data()
                End If
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Data()
        Dim str As String = ""
        'MEHUL START
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()
        If EMP_CODE.Text <> "" Then
            str = "select emp_code,convert(char,punchdate,106) as punchdate,decode(half1auth,'A','OFFICIAL','S','PERSONAL','O','BUS LATE') AS HALF1AUTH,decode(half2auth,'A','OFFICIAL','S','PERSONAL','O','BUS LATE') AS HALF2AUTH,note from GATEPASS_FORM where emp_code='" + Trim(EMP_CODE.Text) + "' and punchdate='" + PUNCHDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and approve='P'"
        Else
            str = "select emp_code,convert(char,punchdate,106) as punchdate,decode(half1auth,'A','OFFICIAL','S','PERSONAL','O','BUS LATE') AS HALF1AUTH,decode(half2auth,'A','OFFICIAL','S','PERSONAL','O','BUS LATE') AS HALF2AUTH,note from GATEPASS_FORM where punchdate='" + PUNCHDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and approve='P'"
        End If
        da = New OleDbDataAdapter(str, con)
        da.Fill(ds, "GATEPASS_FORM")
        GV.DataSource = ds
        GV.DataBind()
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'MEHUL END SUCCESSFULL WORKING THIS CODE
    End Sub

    Protected Sub Search_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Search.Click
        Call Fill_Data()
    End Sub

    Protected Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub btn_Accept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Accept.Click
        Try
            'MEHUL START
            Dim k, m As Integer
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            For i = 0 To GV.Rows.Count - 1
                Dim row As GridViewRow = GV.Rows(i)
                If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then
                    cmd = New OleDbCommand("update GATEPASS_FORM set approve_date='" + Now.Date.ToString("dd-MMM-yyyy") + "',half1auth=decode('" + GV.Rows(i).Cells(3).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O'),half2auth=decode('" + GV.Rows(i).Cells(4).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O'),req_type='A',approve='Y',approve_by='" + Session("uid").ToString + "' where emp_code='" + GV.Rows(i).Cells(1).Text + "' and punchdate='" + GV.Rows(i).Cells(2).Text + "'", con)
                    k += cmd.ExecuteNonQuery()
                    cmd = New OleDbCommand("update PUNCHRECORD set half1auth=decode('" + GV.Rows(i).Cells(3).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O'),half2auth=decode('" + GV.Rows(i).Cells(4).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O') where emp_code='" + GV.Rows(i).Cells(1).Text + "' and punchdate='" + GV.Rows(i).Cells(2).Text + "'", con)
                    m += cmd.ExecuteNonQuery()
                End If
            Next
            If k > 0 And m > 0 Then
                Label1.Text = "GatePass Request Accepted Successfully..."
            End If
            con.Close()
            con.Dispose()
            Call Fill_Data()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub btn_Reject_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Reject.Click
        Try
            'MEHUL START
            Dim k As Integer = 0
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            For i = 0 To GV.Rows.Count - 1
                Dim row As GridViewRow = GV.Rows(i)
                If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then
                    cmd = New OleDbCommand("update GATEPASS_FORM set approve_date='" + Now.Date.ToString("dd-MMM-yyyy") + "',half1auth=decode('" + GV.Rows(i).Cells(3).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O'),half2auth=decode('" + GV.Rows(i).Cells(4).Text + "','OFFICIAL','A','PERSONAL','S','BUS LATE','O'),req_type='R',approve='N',approve_by='" + Session("uid").ToString + "' where emp_code='" + GV.Rows(i).Cells(1).Text + "' and punchdate='" + GV.Rows(i).Cells(2).Text + "'", con)
                    k += cmd.ExecuteNonQuery()
                End If
            Next
            If k > 0 Then
                Label1.Text = "GatePass Request Rejected Successfully..."
            End If
            con.Close()
            con.Dispose()
            Call Fill_Data()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub chkAll_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        'Dim chk As CheckBox
        'For Each rowItem As GridViewRow In GV.Rows
        '    chk = DirectCast(rowItem.Cells(0).FindControl("CheckBox1"), CheckBox)
        '    chk.Checked = DirectCast(sender, CheckBox).Checked
        'Next
        Dim chk As CheckBox
        For Each rowItem As GridViewRow In GV.Rows
            chk = CType(rowItem.FindControl("CheckBox1"), CheckBox)
            chk.Checked = DirectCast(sender, CheckBox).Checked
        Next
    End Sub

    Protected Sub btn_Refresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Refresh.Click
        EMP_CODE.Text = ""
        Call Fill_Data()
    End Sub

End Class