Imports System.Data.OleDb
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.CrystalReports
Imports System.Configuration.ConfigurationManager
Imports System.Web
Imports EO.Web
'FOR REPORT THESE IS IMPORTED...

Partial Class rpt_guard_mst
    Inherits System.Web.UI.Page
    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As New OleDbCommand
    Dim myReportDocument As New ReportDocument
    Dim headerAdd As String

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        frm_dt.SelectedDate = Now.Date.ToString
        frm_dt.MaxValidDate = Now.Date.ToString
        to_dt.SelectedDate = Now.Date.ToString
        to_dt.MaxValidDate = Now.Date.ToString
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                'MEHUL DONE
                Dim i As Integer = 0, c As Integer = 0
                da = New OleDbDataAdapter("select gate_code from gate_mst order by gate_code asc", con)
                da.Fill(ds, "gate_mst1")
                c = ds.Tables("gate_mst1").Rows.Count
                For i = 0 To c - 1
                    frm_ddl.Items.Add(ds.Tables("gate_mst1").Rows(i)(0).ToString)
                Next
                da = New OleDbDataAdapter("select gate_code from gate_mst order by gate_code desc", con)
                da.Fill(ds, "gate_mst2")
                c = ds.Tables("gate_mst2").Rows.Count
                For i = 0 To c - 1
                    to_ddl.Items.Add(ds.Tables("gate_mst2").Rows(i)(0).ToString)
                Next
                da.Dispose()
                ds.Clear()
                ds.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub rptgen()
        Try
            Dim rptPath As String = "Report\"
            myReportDocument.Load(Server.MapPath(rptPath + Session("rpt").ToString))
            myReportDocument.SetDataSource(ds)
            'Report Heading
            Try
                If Not myReportDocument.ReportDefinition.Sections("Section2").ReportObjects.Item("VarHeader") Is Nothing Then
                    Dim tst As TextObject
                    tst = myReportDocument.ReportDefinition.Sections("Section2").ReportObjects.Item("VarHeader")
                    headerAdd = Session("dt").ToString
                    tst.Text = tst.Text + "   " + headerAdd
                    tst.Width = 9500
                End If
            Catch ex1 As Exception
            End Try
            'Report Heading End
            'CrystalReportViewer1.DisplayGroupTree = False
            CrystalReportViewer1.ReportSource = myReportDocument
            CrystalReportViewer1.DataBind()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        ds.Dispose()
        Me.myReportDocument.Close()
        Me.myReportDocument.Dispose()
        Me.CrystalReportViewer1.Dispose()
        GC.Collect()
    End Sub

    Protected Sub gen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gen.Click
        Try
            If frm_dt.SelectedDate > to_dt.SelectedDate Then
                Response.Write("<script>alert('Select Proper Date...')</script>")
                Exit Sub
            End If
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'MEHUL DONE
            da = New OleDbDataAdapter("select emp_code,gate_name,CONVERT(char, punchdate,106) as punchdate,punchtime,machineid from mobilepunch m,gate_mst g where g.gate_code=m.emp_code and g.gate_code between '" + frm_ddl.SelectedValue.ToString + "' and '" + frm_ddl.SelectedValue.ToString + "' and punchdate between '" + frm_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' and '" + to_dt.SelectedDate.ToString("dd-MMM-yyyy") + "' order by emp_code,punchdate,punchtime", con)
            da.Fill(ds, "COMMAND")
            da.Dispose()
            If ds.Tables(0).Rows.Count > 0 Then
                Session("rpt") = "guard_pdr.rpt"
                rptgen()
            Else
                Response.Write("<script>alert('No Data Found...')</script>")
                Response.Write("<script>self.close();</script>")
            End If
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub
End Class