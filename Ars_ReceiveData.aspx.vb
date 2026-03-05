Imports System.Data
Imports System.Data.OleDb

Partial Class Ars_ReceiveData
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim ds As New DataSet
    Dim da As New OleDbDataAdapter
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            End If
            'MEHUL
            If Not IsPostBack Then
                Call Fill_Grid()
            End If
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Grid()
        Try
            Dim str As String = ""
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'str = "select srno as Sr_No,ipaddress as IP_Address,c_status as Connection_Status,r_status as Reader_Status,case when f_upload='N' then 'No' else 'Yes' end f_upload from machineinfo order by srno"
            str = "select srno,ipaddress,c_status,r_status,case when f_upload='N' then 'No' else 'Yes' end f_upload from machineinfo order by srno"
            da = New OleDbDataAdapter(str, con)
            da.Fill(ds, "machineinfo")
            If ds.Tables(0).Rows.Count > 0 Then
                GV.DataSource = ds.Tables(0)
            Else
                GV.DataSource = Nothing
            End If
            GV.DataBind()
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub Refresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Refresh.Click
        Call Fill_Grid()
    End Sub

    Protected Sub Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save.Click
        Try
            Dim i As Integer = 0
            Dim k As Integer = 0
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            '''''''''''''''''''''''''''''''''''''''''
            For i = 0 To GV.Rows.Count - 1
                Dim row As GridViewRow = GV.Rows(i)
                If CType(row.FindControl("CheckBox1"), CheckBox).Checked = True Then
                    cmd = New OleDbCommand("update machineinfo set f_upload='Y' where srno='" + GV.Rows(i).Cells(1).Text + "'", con)
                    k += cmd.ExecuteNonQuery()
                    'For Log Update in lv_form
                    Call Log_Update2(GV.Rows(i).Cells(1).Text, GV.Rows(i).Cells(3).Text, "N")
                End If
            Next
            ''''''''''''''''''''''''''''''''''''''''
            If k > 0 Then
                Label1.Text = "Data Updated Successfully..."
                Call Fill_Grid()
            Else
                Label1.Text = "Record NOT Save..."
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Log_Update2(ByVal str As String, ByVal str2 As String, ByVal str3 As String)
        Try
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = "tran_leave_sanction.aspx" 'Session("page").ToString
            Dim Final_O As String = "" + str.ToString + "," + str2.ToString + ",P"
            Dim Final_N As String = "" + str.ToString + "," + str2.ToString + "," + str3.ToString + ""
            Dim Final_K As String = "EMP_CODE,FRM_NO,SANCTIONED"
            Dim ss As String = "insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','edit','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')"
            Cmd_Log = New OleDbCommand(ss, con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub



End Class