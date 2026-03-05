Imports System.Data.OleDb
Imports System.Data
Imports System.Security.Cryptography

Partial Class change_password
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim obj As New Class1
    Dim cmd As OleDbCommand

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        If Session("uid") = "SUPERUSER" Or Session("utype") = "S" Then
            Response.Redirect("Menu.aspx")
        Else
            Response.Redirect("Emp_User.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        oldpass.Focus()
    End Sub

    Protected Sub Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save.Click
        Dim i As Integer = 0

        Try
            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            'GetMD5HashData(Login1.Password)

            Dim rsProv As New RSACryptoServiceProvider()
            rsProv.FromXmlString("<RSAKeyValue><Modulus>q6lEQ7lwapBnkEiOQRrM6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6sopv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcsWOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9tlsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OXsw==</Modulus><Exponent>AQAB</Exponent><P>xpWRAyIw3T61ySmrDEBotDf+gS3GK0QUB1ZfyRmbdBRLTeYfOcwkAPDU19RAwj98j2L9USP0RdqbouAmxdtJBP4IGiC6M+PEXD9Tpuw8d+vr2SaBYSLdXig/BBYIp3AH712kUPOd0kAn7CELVSMb2ZyccNfzH/jCw8p4rYupYL8=</P><Q>3Ur2BaSu697Kg+JC7bhH6keVof+MrPDj75VAvqxkJe1Rywro+VnVMs229ArfIo0jSOBEyn+GSShVQlzOe3cblG1D6IbKazlRDKAy2Y0CIwlc1B0f4D6z2NGkf2aN0Zse2RfzmaBd7XFcr3L+fVfXsN5Fg740NQO7fQaIF9/j0g0=</Q><DP>F7Xp/5bIgNIpAGDSRH84QTRiVegyPh49yfZ9L1S4Y+68Ywuz9MG0FsyqjS6RoN/VroUiO9rwIpsMdDERUBRzrn3qV7xKn0F1w5HoGgkg2yy3F1Fqpz9zcPebNpCu7dcJi4IByYyc7mqsmZwEb2DmxV/Wqf6Oz+Vy08/MAuSnD58=</DP><DQ>PSMKmUCIOw4QMSN/jiGNbMJeKqVpfhYHQxefDY6fFINeR5Q6DTmuVxzSYNXoE6meh/G9z5wvw2JrO6xcN2wOqJEPY9xpa/on1C8mHUiBwKBDjy6EsfVgxpQUuEXjBHewrBWb7WOKz6C0FJzWhlaQdoLR/bW8wrDHSaFWVBI85Lk=</DQ><InverseQ>ONXUzqu/TDuW0Lh1zJlZkesLfTtC/PGv+9/Vfhohl8qLdouiKnCMk6FxfVp5Gwv6Xs+ofliMuzqQ6hzLEawI552+e0uaE2Slfh/E7+ukW8Be9NjS2XgBpLfYTS0M9cBLMGJVjt8O80PYwcyE9I8k1d+JQ9Fwh2v5eDixhkJ+O28=</InverseQ><D>AaCElkm91YdnMThm1MTOwrfuR42FewSlYSJhsPnnJYTbyXjBjHTAHiLqC4c6/IJd1kyxyj7JCY+fM/rHfiZLUoM0fKj/dkiyjNNW6KyriORm1bp0bb8arwczrDq1QjuqY4OYcvBQNrchLezx3O8tuJf9HP5t1cwdByAb/yNBotB7oqwkiJAn0bNLqhKfonpgJBK9GhIpNbCCi/IR0y43EQkjveTbgt/VFPX7hef4Bcf1f2oGISMx6RyJxjL5OegXbTNSoH8qaCFKOmm8K1tH48z+GB+LX8suy6oXTGePi59FpFWufA7fEvbByBp+LQGTf6P4fDKWSkjHtpRuu0mCRQ==</D></RSAKeyValue>")

            Dim actPwd_OLD As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(oldpass.Text), False))
            Dim actPwd_NEW1 As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(newpass.Text), False))
            Dim actPwd_NEW2 As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(conpass.Text), False))

            If actPwd_NEW1 = actPwd_NEW2 Then
                cmd = New OleDbCommand("update USER_MST set PASSWORD ='" + GetMD5HashData(actPwd_NEW1) + "' where PASSWORD ='" + GetMD5HashData(actPwd_OLD) + "' and USER_NAME ='" + Session("uid").ToString + "'", con)
                i = cmd.ExecuteNonQuery()

                If i > 0 Then
                    Label1.Text = "Password change successfully"
                Else
                    Label1.Text = "Password not changed...!!"
                End If

                Try
                    System.IO.File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "ACPL.txt", cmd.CommandText)
                Catch ex As Exception

                End Try

                cmd.Dispose()
                con.Close()
                con.Dispose()
            Else
                Response.Write("<script>alert('Password does not match')</script>")
            End If

        Catch ex As Exception
            Response.Write("<script>alert('Error')</script>")
        End Try
    End Sub

    Private Function GetMD5HashData(ByVal data As String) As String
        Dim md5 As MD5 = md5.Create()

        Dim hashData As Byte() = md5.ComputeHash(Encoding.Default.GetBytes(data))
        Dim retVal As StringBuilder = New StringBuilder
        For i As Int16 = 0 To hashData.Length - 1
            retVal.Append(hashData(i).ToString())
        Next
        Return retVal.ToString()
    End Function

End Class