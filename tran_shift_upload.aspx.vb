Imports System.Data.OleDb
Imports System.Data
Imports System.Web
Imports System.IO

Public Class tran_shift_upload
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnDownloadEmpty_Click(sender As Object, e As EventArgs) Handles btnDownloadEmpty.Click
        Try
            'con = conn.RET_CONN()
            'If con.State = ConnectionState.Closed Then con.Open()
            'Dim dt As DataTable = New DataTable()
            'dt.Columns.Add("EMP_CODE")
            'dt.Columns.Add("PUNCHDATE")
            'dt.Columns.Add("SHIFT_CODE")

            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=SHIFT_MAPPING.csv")
            Response.Charset = ""
            Response.ContentType = "application/text"
            Response.Output.Write("EMP_CODE,PUNCHDATE,SHIFT_CODE,STATUS")
            Response.Flush()
            Response.End()

        Catch ex As Exception

        End Try


    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            Dim csvPath As String = Server.MapPath("~/UploadedFiles/ShiftMapping/")

            If Not Directory.Exists(csvPath) Then
                Directory.CreateDirectory(csvPath)
            End If


            If FileUpload1.PostedFile.FileName.Equals("") Then
                Response.Write("<script>alert('Please select any file to upload!')</script>")
                Return
            End If
            Dim fName As String = Path.GetFileNameWithoutExtension(FileUpload1.PostedFile.FileName) + "_" + DateTime.Now.ToString("ddMMyy_HHmm") + Path.GetExtension(FileUpload1.PostedFile.FileName)
            FileUpload1.SaveAs(csvPath + fName)

            Dim dt As DataTable = New DataTable()
            dt.Columns.Add("EMP_CODE")
            dt.Columns.Add("PUNCHDATE")
            dt.Columns.Add("SHIFT_CODE")
            dt.Columns.Add("STATUS")

            Dim data As String() = File.ReadAllLines(csvPath + fName)

            For i As Integer = 1 To data.Length - 1
                dt.Rows.Add(data(i).Split(","))
            Next

            Using con As OleDbConnection = conn.RET_CONN()

                If con Is Nothing Then
                    Response.Write("<script>alert('Database Connection Problem..')</script>")
                    Exit Sub
                End If

                If con.State <> ConnectionState.Open Then
                    con.Open()
                End If

                If con.State = ConnectionState.Open Then
                    For Each dr As DataRow In dt.Rows

                        cmd = New OleDbCommand("SELECT COUNT(*) FROM EMP_MST WHERE EMP_CODE='" + dr("EMP_CODE") + "'", con)
                        'cmd.Connection = con

                        If Not cmd.ExecuteScalar().ToString().Equals("1") Then
                            dr("STATUS") = "EMP_CODE WRONG"
                        End If

                        cmd = New OleDbCommand("SELECT COUNT(*) FROM SHIFT_MST WHERE SHIFT_CODE='" + dr("SHIFT_CODE") + "'", con)
                        'cmd.Connection = con

                        If Not cmd.ExecuteScalar().ToString().Equals("1") Then
                            dr("STATUS") = "SHIFT_CODE WRONG"
                        End If

                        cmd = New OleDbCommand("SELECT COUNT(*) FROM PUNCHRECORD WHERE EMP_CODE='" + dr("EMP_CODE") + "' AND CONVERT(DATE, PUNCHDATE, 103) =CONVERT(DATE, '" + dr("PUNCHDATE") + "' ,103)", con)
                        'cmd.Connection = con

                        If Not cmd.ExecuteScalar().ToString().Equals("1") Then
                            cmd = New OleDbCommand("INSERT INTO PUNCHRECORD (EMP_CODE,PUNCHDATE,SHIFT_CODE) VALUES ('" + dr("EMP_CODE") + "',CONVERT(DATE,'" + dr("PUNCHDATE") + "',103),'" + dr("SHIFT_CODE") + "')", con)
                            cmd.ExecuteNonQuery()
                            dr("STATUS") = "INSERTED"
                        Else
                            cmd = New OleDbCommand("UPDATE PUNCHRECORD SET SHIFT_CODE='" + dr("SHIFT_CODE") + "' WHERE EMP_CODE='" + dr("EMP_CODE") + "' AND CONVERT(DATE, PUNCHDATE, 103) = CONVERT(DATE,'" + dr("PUNCHDATE") + "',103)", con)
                            cmd.ExecuteNonQuery()
                            dr("STATUS") = "UPDATED"
                        End If

                    Next
                End If
            End Using

            Session("dtMain") = dt
            GridView1.DataSource = dt
            GridView1.DataBind()
            Response.Write("<script>alert(`Task Finish`);</script>")

        Catch ex As Exception
            Response.Write("<script>alert(`Error : " + ex.Message + "`);</script>")

        Finally
            If con IsNot Nothing Then
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
                con.Dispose()
            End If

        End Try
    End Sub

    Protected Sub btnDownloadStatus_Click(sender As Object, e As EventArgs) Handles btnDownloadStatus.Click
        downloadFile(CType(Session("dtMain"), DataTable))
    End Sub

    Private Sub downloadFile(dt As DataTable)
        Try
            Dim s As String = "EMP_CODE,PUNCHDATE,SHIFT_CODE,STATUS" + Environment.NewLine
            For Each dr As DataRow In dt.Rows
                s = s + String.Join(",", dr.ItemArray) + Environment.NewLine
            Next

            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=SHIFT_MAPPING_STATUS.csv")
            Response.Charset = ""
            Response.ContentType = "application/text"
            Response.Output.Write(s)
            Response.Flush()
            'Response.End()
            Response.Close()
        Catch ex As Exception
            Response.Write("<script>alert(Error : " + ex.Message + ");</script>")
        End Try
    End Sub

    Protected Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Response.Redirect("Menu.aspx")
    End Sub
End Class