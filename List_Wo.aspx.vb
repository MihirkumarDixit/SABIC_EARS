Imports System.Data.OleDb
Imports System.Data

Partial Class List_Wo
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'MEHUL
        Try
            LinkButton1.Attributes.Add("onClick", "javascript:history.back(); return false;")
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                Dim F_Date As Date = CDate(Session("wo_frmdt").ToString).AddMonths(-2)
                cmd = New OleDbCommand("select emp_code,convert(char,punchdate,106) as punchdate,punch1,punch2,punch3,punch4,punch5,punch6 from punchrecord where punch1 is not null and schstatus='WO' and emp_code='" + Session("wo_emp").ToString + "' and punchdate between '" + F_Date.ToString("dd-MMM-yyyy") + "' and '" + Session("wo_frmdt").ToString + "'", con)
                GV.DataSource = cmd.ExecuteReader()
                GV.DataBind()
                cmd.Dispose()
                con.Close()
                con.Dispose()
            End If
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class