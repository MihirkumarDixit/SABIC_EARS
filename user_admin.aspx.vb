Imports System.Data.OleDb
Imports System.Data
Imports System.Security.Cryptography

Partial Class user_admin
    Inherits System.Web.UI.Page

    Dim con As New OleDbConnection
    Dim obj As New Class1
    Dim cmd As New OleDbCommand
    Dim i As Integer = 0

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub exit2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit2.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub exit3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exit3.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save.Click
        Try
            Response.Write("<script>alert('btn_Add_Click')</script>")
            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            'Session("EMP_CODE_RESET") = txt_EmpCode.Text

            Dim rsProv As New RSACryptoServiceProvider()
            rsProv.FromXmlString("<RSAKeyValue><Modulus>q6lEQ7lwapBnkEiOQRrM6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6sopv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcsWOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9tlsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OXsw==</Modulus><Exponent>AQAB</Exponent><P>xpWRAyIw3T61ySmrDEBotDf+gS3GK0QUB1ZfyRmbdBRLTeYfOcwkAPDU19RAwj98j2L9USP0RdqbouAmxdtJBP4IGiC6M+PEXD9Tpuw8d+vr2SaBYSLdXig/BBYIp3AH712kUPOd0kAn7CELVSMb2ZyccNfzH/jCw8p4rYupYL8=</P><Q>3Ur2BaSu697Kg+JC7bhH6keVof+MrPDj75VAvqxkJe1Rywro+VnVMs229ArfIo0jSOBEyn+GSShVQlzOe3cblG1D6IbKazlRDKAy2Y0CIwlc1B0f4D6z2NGkf2aN0Zse2RfzmaBd7XFcr3L+fVfXsN5Fg740NQO7fQaIF9/j0g0=</Q><DP>F7Xp/5bIgNIpAGDSRH84QTRiVegyPh49yfZ9L1S4Y+68Ywuz9MG0FsyqjS6RoN/VroUiO9rwIpsMdDERUBRzrn3qV7xKn0F1w5HoGgkg2yy3F1Fqpz9zcPebNpCu7dcJi4IByYyc7mqsmZwEb2DmxV/Wqf6Oz+Vy08/MAuSnD58=</DP><DQ>PSMKmUCIOw4QMSN/jiGNbMJeKqVpfhYHQxefDY6fFINeR5Q6DTmuVxzSYNXoE6meh/G9z5wvw2JrO6xcN2wOqJEPY9xpa/on1C8mHUiBwKBDjy6EsfVgxpQUuEXjBHewrBWb7WOKz6C0FJzWhlaQdoLR/bW8wrDHSaFWVBI85Lk=</DQ><InverseQ>ONXUzqu/TDuW0Lh1zJlZkesLfTtC/PGv+9/Vfhohl8qLdouiKnCMk6FxfVp5Gwv6Xs+ofliMuzqQ6hzLEawI552+e0uaE2Slfh/E7+ukW8Be9NjS2XgBpLfYTS0M9cBLMGJVjt8O80PYwcyE9I8k1d+JQ9Fwh2v5eDixhkJ+O28=</InverseQ><D>AaCElkm91YdnMThm1MTOwrfuR42FewSlYSJhsPnnJYTbyXjBjHTAHiLqC4c6/IJd1kyxyj7JCY+fM/rHfiZLUoM0fKj/dkiyjNNW6KyriORm1bp0bb8arwczrDq1QjuqY4OYcvBQNrchLezx3O8tuJf9HP5t1cwdByAb/yNBotB7oqwkiJAn0bNLqhKfonpgJBK9GhIpNbCCi/IR0y43EQkjveTbgt/VFPX7hef4Bcf1f2oGISMx6RyJxjL5OegXbTNSoH8qaCFKOmm8K1tH48z+GB+LX8suy6oXTGePi59FpFWufA7fEvbByBp+LQGTf6P4fDKWSkjHtpRuu0mCRQ==</D></RSAKeyValue>")

            Dim actPwd As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(PWD_RESET.Text), False))

            'System.IO.File.WriteAllText("D:\SABIC.txt", PWD_RESET.Text + "  MIHIR  " + actPwd)

            cmd = New OleDbCommand("update USER_MST set PASSWORD ='" + GetMD5HashData(actPwd) + "' where USER_NAME ='" + txt_EmpCode.Text + "'", con)

            'System.IO.File.WriteAllText("D:\BHAUMIK.txt", "USERID : " + txt_EmpCode.Text + " PWD : " + actPwd)

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                Label1.Text = "Password reset successfully for :: '" + txt_EmpCode.Text + "'"
                txt_EmpCode.Text = ""
            Else
                Label1.Text = "Password not reset...!!"
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub btn_Update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Update.Click
        Try
            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            cmd = New OleDbCommand("update USER_MST set SUPERUSER='" + rbl_Update.SelectedItem.Value.ToString + "' where USER_NAME ='" + txt_User.Text + "'", con)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                Label2.Text = "Update User successfully for :: '" + txt_User.Text + "'"
                txt_User.Text = ""
            Else
                Label2.Text = "User not updated...!!"
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub btn_Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Add.Click
        Try

            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            cmd = New OleDbCommand("select count(*) from USER_MST where user_name='" + txt_UserName.Text + "'", con)
            If cmd.ExecuteScalar = 1 Then
                Label3.Text = "User already available in database...!!"
                Exit Sub
            End If
            cmd = New OleDbCommand("select count(*) from EMP_MST where emp_code='" + txt_UserName.Text + "'", con)
            If cmd.ExecuteScalar = 0 Then
                Label3.Text = "Employee Code not available...!!"
                Exit Sub
            End If

            Dim rsProv As New RSACryptoServiceProvider()
            rsProv.FromXmlString("<RSAKeyValue><Modulus>q6lEQ7lwapBnkEiOQRrM6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6sopv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcsWOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9tlsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OXsw==</Modulus><Exponent>AQAB</Exponent><P>xpWRAyIw3T61ySmrDEBotDf+gS3GK0QUB1ZfyRmbdBRLTeYfOcwkAPDU19RAwj98j2L9USP0RdqbouAmxdtJBP4IGiC6M+PEXD9Tpuw8d+vr2SaBYSLdXig/BBYIp3AH712kUPOd0kAn7CELVSMb2ZyccNfzH/jCw8p4rYupYL8=</P><Q>3Ur2BaSu697Kg+JC7bhH6keVof+MrPDj75VAvqxkJe1Rywro+VnVMs229ArfIo0jSOBEyn+GSShVQlzOe3cblG1D6IbKazlRDKAy2Y0CIwlc1B0f4D6z2NGkf2aN0Zse2RfzmaBd7XFcr3L+fVfXsN5Fg740NQO7fQaIF9/j0g0=</Q><DP>F7Xp/5bIgNIpAGDSRH84QTRiVegyPh49yfZ9L1S4Y+68Ywuz9MG0FsyqjS6RoN/VroUiO9rwIpsMdDERUBRzrn3qV7xKn0F1w5HoGgkg2yy3F1Fqpz9zcPebNpCu7dcJi4IByYyc7mqsmZwEb2DmxV/Wqf6Oz+Vy08/MAuSnD58=</DP><DQ>PSMKmUCIOw4QMSN/jiGNbMJeKqVpfhYHQxefDY6fFINeR5Q6DTmuVxzSYNXoE6meh/G9z5wvw2JrO6xcN2wOqJEPY9xpa/on1C8mHUiBwKBDjy6EsfVgxpQUuEXjBHewrBWb7WOKz6C0FJzWhlaQdoLR/bW8wrDHSaFWVBI85Lk=</DQ><InverseQ>ONXUzqu/TDuW0Lh1zJlZkesLfTtC/PGv+9/Vfhohl8qLdouiKnCMk6FxfVp5Gwv6Xs+ofliMuzqQ6hzLEawI552+e0uaE2Slfh/E7+ukW8Be9NjS2XgBpLfYTS0M9cBLMGJVjt8O80PYwcyE9I8k1d+JQ9Fwh2v5eDixhkJ+O28=</InverseQ><D>AaCElkm91YdnMThm1MTOwrfuR42FewSlYSJhsPnnJYTbyXjBjHTAHiLqC4c6/IJd1kyxyj7JCY+fM/rHfiZLUoM0fKj/dkiyjNNW6KyriORm1bp0bb8arwczrDq1QjuqY4OYcvBQNrchLezx3O8tuJf9HP5t1cwdByAb/yNBotB7oqwkiJAn0bNLqhKfonpgJBK9GhIpNbCCi/IR0y43EQkjveTbgt/VFPX7hef4Bcf1f2oGISMx6RyJxjL5OegXbTNSoH8qaCFKOmm8K1tH48z+GB+LX8suy6oXTGePi59FpFWufA7fEvbByBp+LQGTf6P4fDKWSkjHtpRuu0mCRQ==</D></RSAKeyValue>")

            Dim actPwd_ADD As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(PWD_ADD.Text), False))


            cmd = New OleDbCommand("insert into USER_MST(user_name,password,superuser) values('" + txt_UserName.Text + "','" + GetMD5HashData(actPwd_ADD) + "','" + rbl_AddDelete.SelectedItem.Value.ToString + "')", con)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                Label3.Text = "Add User successfully for :: '" + txt_UserName.Text + "'"
                txt_UserName.Text = ""
            Else
                Label3.Text = "User not added...!!"
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub bnt_Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bnt_Delete.Click
        Try
            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            cmd = New OleDbCommand("delete from USER_MST where user_name='" + txt_UserName.Text + "' and user_name not in('" + Session("uid").ToString + "')", con)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                Label3.Text = "Delete User successfully for :: '" + txt_UserName.Text + "'"
                txt_UserName.Text = ""
            Else
                Label3.Text = "User not deleted...!!"
            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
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

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Response.Write("<script>alert('PAGE LOAD')</script>")
        If Not IsPostBack Then
            PWD_RESET.Text = txt_EmpCode.Text
        End If

    End Sub
End Class