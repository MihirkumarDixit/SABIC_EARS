Imports System.Data.OleDb
Imports System.Data
Imports System.Security.Cryptography

Partial Public Class LoginForm
    Inherits System.Web.UI.Page
    Dim dt As New DataTable
    Dim con As OleDbConnection
    Dim obj As New Class1

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim tst As Integer
        'Dim a As Integer = 5
        'Dim b As Integer = 0
        'tst = a / b


        Try
            SetFocus(Login1)

            Image2.ImageUrl = "~/images/logo.png"
        Catch ex As Exception
            Response.Write("<script>alert('Error while page load')</script>")
        End Try


    End Sub

    Protected Sub Login1_Authenticate(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.AuthenticateEventArgs) Handles Login1.Authenticate
        Try
            Dim cnt As Integer = 0
            Dim pag, size, strTheScript As String
            Dim prop = "directories=no, location=no, menubar=no, scrollbars=yes, resizable=yes, addressbar=no, status=yes, toolbar=no, channelmode=yes"

            Session("uid") = Login1.UserName

            con = obj.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'USERID:SUPERUSER()
            'PWD:ACCESS
            'GetMD5HashData(Login1.Password)
            Dim rsProv As New RSACryptoServiceProvider()
            rsProv.FromXmlString("<RSAKeyValue><Modulus>q6lEQ7lwapBnkEiOQRrM6CzrzIoTl6V+6dpJgZWVkfbI16EU5l2Dw/rav1c9XlEOoVxsFwqgL4dskZx1s6sopv3e1jtCZmkpXBCmgV84EzTYjtpa43B7awmPzeCazGJXuEiE7OAfeI0t1m0gcIcsWOZlYFFkuJysgVPH6kLyOREBbOclF6kPvFrhA85CaRFP5fFZtJwc5uRqx1bNY4Qz1VOCdccukrXwRrZOvrNWX/PT4hLeXeToS3RRLQ5LpPMO28Xt1hJajCoYUTBVGb9tlsocPjEn1MfKLh0PDwqI6sr8xl3M71kDSH5Ak/IIrLdw4Uigg1znTqxF6QkBM1OXsw==</Modulus><Exponent>AQAB</Exponent><P>xpWRAyIw3T61ySmrDEBotDf+gS3GK0QUB1ZfyRmbdBRLTeYfOcwkAPDU19RAwj98j2L9USP0RdqbouAmxdtJBP4IGiC6M+PEXD9Tpuw8d+vr2SaBYSLdXig/BBYIp3AH712kUPOd0kAn7CELVSMb2ZyccNfzH/jCw8p4rYupYL8=</P><Q>3Ur2BaSu697Kg+JC7bhH6keVof+MrPDj75VAvqxkJe1Rywro+VnVMs229ArfIo0jSOBEyn+GSShVQlzOe3cblG1D6IbKazlRDKAy2Y0CIwlc1B0f4D6z2NGkf2aN0Zse2RfzmaBd7XFcr3L+fVfXsN5Fg740NQO7fQaIF9/j0g0=</Q><DP>F7Xp/5bIgNIpAGDSRH84QTRiVegyPh49yfZ9L1S4Y+68Ywuz9MG0FsyqjS6RoN/VroUiO9rwIpsMdDERUBRzrn3qV7xKn0F1w5HoGgkg2yy3F1Fqpz9zcPebNpCu7dcJi4IByYyc7mqsmZwEb2DmxV/Wqf6Oz+Vy08/MAuSnD58=</DP><DQ>PSMKmUCIOw4QMSN/jiGNbMJeKqVpfhYHQxefDY6fFINeR5Q6DTmuVxzSYNXoE6meh/G9z5wvw2JrO6xcN2wOqJEPY9xpa/on1C8mHUiBwKBDjy6EsfVgxpQUuEXjBHewrBWb7WOKz6C0FJzWhlaQdoLR/bW8wrDHSaFWVBI85Lk=</DQ><InverseQ>ONXUzqu/TDuW0Lh1zJlZkesLfTtC/PGv+9/Vfhohl8qLdouiKnCMk6FxfVp5Gwv6Xs+ofliMuzqQ6hzLEawI552+e0uaE2Slfh/E7+ukW8Be9NjS2XgBpLfYTS0M9cBLMGJVjt8O80PYwcyE9I8k1d+JQ9Fwh2v5eDixhkJ+O28=</InverseQ><D>AaCElkm91YdnMThm1MTOwrfuR42FewSlYSJhsPnnJYTbyXjBjHTAHiLqC4c6/IJd1kyxyj7JCY+fM/rHfiZLUoM0fKj/dkiyjNNW6KyriORm1bp0bb8arwczrDq1QjuqY4OYcvBQNrchLezx3O8tuJf9HP5t1cwdByAb/yNBotB7oqwkiJAn0bNLqhKfonpgJBK9GhIpNbCCi/IR0y43EQkjveTbgt/VFPX7hef4Bcf1f2oGISMx6RyJxjL5OegXbTNSoH8qaCFKOmm8K1tH48z+GB+LX8suy6oXTGePi59FpFWufA7fEvbByBp+LQGTf6P4fDKWSkjHtpRuu0mCRQ==</D></RSAKeyValue>")

            'Dim actPwd As String = System.Text.Encoding.UTF8.GetString(rsProv.Decrypt(Convert.FromBase64String(Login1.Password), False))

            Dim actPwd As String = Login1.Password


            Dim da As OleDbDataAdapter = New OleDbDataAdapter("select USER_NAME,PASSWORD,SUPERUSER from USER_MST where USER_NAME='" + Session("uid").ToString + "' AND PASSWORD='" + GetMD5HashData(actPwd) + "'", con)
            da.Fill(dt)
            cnt = dt.Rows.Count

            If cnt > 0 Then
                Session("flg") = True
                If dt.Rows(0)("SUPERUSER").ToString = "S" Or dt.Rows(0)("USER_NAME").ToString.ToUpper = "SUPERUSER" Then ' Super User
                    pag = "menu.aspx"
                ElseIf dt.Rows(0)("SUPERUSER").ToString = "D" Then ' Department User
                    pag = "Department_User.aspx"
                Else ' Employee User
                    pag = "Emp_User.aspx"
                End If
                Session("utype") = dt.Rows(0)("SUPERUSER").ToString
                Session("USER_NAME") = dt.Rows(0)("USER_NAME").ToString

                'size = "full"      'MEHUL
                size = "_blank"     'MIHIR

                FormsAuthentication.Initialize()
                Dim fat As FormsAuthenticationTicket = New FormsAuthenticationTicket(1, Session("uid"), DateTime.Now, DateTime.Now.AddMinutes(20), False, Session("uid"), FormsAuthentication.FormsCookiePath)
                Response.Cookies.Add(New HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(fat)))
                'strTheScript = "<script>var hwnd; hwnd=window.open('" + pag + "','" + size + "','" + prop + "');if (hwnd==null) {alert('Enable This site in popup blocker');} ; else {var x = navigator.appVersion; if (x.substring(x.indexOf('M'),x.indexOf('M')+6) == 'MSIE 7'){window.open('','_self');window.close()}else{window.opener='';window.close();} };</script>"

                strTheScript = "<script>var hwnd; window.open(""" & pag & """, ""_blank"", ""height=10000, width=10000, directories=no,  location=no,menubar=no,addressbar=yes, status=no scrollbars=yes,  toolbar=no, channelmode=no ""); </script>"""


                'strTheScript = "<script>var hwnd; hwnd=window.open(""" & pag & """, ""_blank"", ""directories=no,  location=no, menubar=no, scrollbars=yes, resizable=no, addressbar=no, status=yes, toolbar=no, channelmode=yes ""); if (hwnd==null) {alert('Enable This site in popup blocker');} ; else {var x = navigator.appVersion; if (x.substring(x.indexOf('M'),x.indexOf('M')+6) == 'MSIE 7'){window.open('','_self');window.close()}else{window.opener = ''; window.parent.close();} }; </script>"

                Response.Write(strTheScript)
            Else
                Session("loginmsg") = "Invalid UserName Password"
                FormsAuthentication.SignOut()
            End If

            dt.Clear()
            dt.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message.Replace("'", "") + "');</script>")
            'Response.Write("<script>alert('Error..." + ex.Message + "')</script>")
        End Try
    End Sub

    Private Function GetMD5HashData(ByVal data As String) As String
        Try
            Dim md5 As MD5 = md5.Create()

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