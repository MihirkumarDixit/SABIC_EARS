Imports System.Data
Imports System.Data.OleDb
Imports System.Security.Cryptography

Public Class Login
    Inherits System.Web.UI.Page

    Private ReadOnly obj As New Class1

    Protected Sub Login1_Authenticate(sender As Object, e As System.Web.UI.WebControls.AuthenticateEventArgs) Handles Login1.Authenticate

        Dim uid As String = Login1.UserName.Trim()
        Dim actPwd As String = Login1.Password
        Dim pwdHash As String = GetMD5HashData(actPwd) ' Keep your existing format

        Try
            Using con As OleDbConnection = obj.RET_CONN()
                If con Is Nothing Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "connErr", "alert('Database connection problem.');", True)
                    Exit Sub
                End If
                If con.State = ConnectionState.Closed Then con.Open()

                Dim sql As String = "SELECT USER_NAME, [PASSWORD], SUPERUSER " &
                                    "FROM USER_MST " &
                                    "WHERE USER_NAME = ? AND [PASSWORD] = ?"

                Using da As New OleDbDataAdapter(sql, con)
                    da.SelectCommand.Parameters.Add("?", OleDbType.VarChar, 50).Value = uid
                    da.SelectCommand.Parameters.Add("?", OleDbType.VarChar, 256).Value = pwdHash

                    Using dt As New DataTable()
                        da.Fill(dt)

                        If dt.Rows.Count > 0 Then
                            Session("flg") = True
                            Session("utype") = Convert.ToString(dt.Rows(0)("SUPERUSER"))
                            Session("USER_NAME") = Convert.ToString(dt.Rows(0)("USER_NAME"))
                            Session("uid") = uid

                            Dim pag As String
                            Dim su As String = Session("utype").ToString()

                            If su = "S" OrElse Session("USER_NAME").ToString().ToUpperInvariant() = "SUPERUSER" Then
                                pag = "menu.aspx"
                            ElseIf su = "D" Then
                                pag = "Department_User.aspx"
                            Else
                                pag = "Emp_User.aspx"
                            End If

                            ' Avoid inline <script> for CSP; do a server-side redirect.
                            Response.Redirect(pag, False)
                            Context.ApplicationInstance.CompleteRequest()
                        Else
                            Session("loginmsg") = "Invalid UserName or Password"
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "err",
                "alert('Error on login " & SanitizeForJs(ex.Message) & "');", True)
        End Try

    End Sub

    ' ---- Helper to sanitize messages for JS alerts ----
    Private Function SanitizeForJs(msg As String) As String
        If String.IsNullOrEmpty(msg) Then Return ""
        Return msg.Replace(vbCr, " ").Replace(vbLf, " ").Replace("'", " ").Trim()
    End Function

    Private Function GetMD5HashData(ByVal data As String) As String
        Try
            Dim md5 As MD5 = MD5.Create()

            Dim hashData As Byte() = md5.ComputeHash(Encoding.Default.GetBytes(data))
            Dim retVal As New StringBuilder
            For i As Int16 = 0 To hashData.Length - 1
                retVal.Append(hashData(i).ToString())
            Next
            Return retVal.ToString()
        Catch ex As Exception
            Response.Write("<script>alert('Error In GetMD5HashData')</script>")
            Return Nothing
        End Try
    End Function

End Class