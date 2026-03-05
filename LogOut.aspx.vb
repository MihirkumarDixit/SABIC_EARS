
Imports System.Web
Imports System.Web.Security

Partial Public Class LogOut
    Inherits System.Web.UI.Page

    Private Sub LogOut_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        '1) Sign out from Forms Authentication
        FormsAuthentication.SignOut()

        ' 2) Clear Session data
        Try
            Session.Clear()
            Session.RemoveAll()
        Catch
            ' No-op
        Finally
            Session.Abandon()
        End Try

        ' 3) Expire the FormsAuth cookie (defense-in-depth)
        Dim authCookieName = FormsAuthentication.FormsCookieName
        If Request.Cookies(authCookieName) IsNot Nothing Then
            Dim expiredAuth As New HttpCookie(authCookieName, "")
            expiredAuth.Expires = DateTime.UtcNow.AddDays(-1)
            expiredAuth.Path = FormsAuthentication.FormsCookiePath
            ' If your site uses a specific domain for cookies, set it here:
            ' expiredAuth.Domain = ".yourdomain.com"
            Response.Cookies.Add(expiredAuth)
        End If

        ' 4) Expire all other cookies (optional but recommended)
        For Each key As String In Request.Cookies.AllKeys
            Try
                Dim c As HttpCookie = Request.Cookies(key)
                If c IsNot Nothing Then
                    c.Value = ""
                    c.Expires = DateTime.UtcNow.AddDays(-1)
                    Response.Cookies.Add(c)
                End If
            Catch
                ' Ignore malformed cookies
            End Try
        Next

        ' 5) Prevent caching so back button can’t show protected pages
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Cache.SetNoStore()
        Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))
        Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches)
        Response.Cache.SetNoServerCaching()

        ' 6) Redirect to Login (use ReturnUrl if you want)
        Dim loginUrl As String = FormsAuthentication.LoginUrl
        If String.IsNullOrWhiteSpace(loginUrl) Then
            loginUrl = ResolveUrl("~/Login.aspx")
        End If

        ' If you use ReturnUrl:
        ' Dim returnUrl = Server.UrlEncode(ResolveUrl("~/"))
        ' Response.Redirect($"{loginUrl}?ReturnUrl={returnUrl}", False)

        Response.Redirect(loginUrl, False)
        Context.ApplicationInstance.CompleteRequest()


    End Sub

End Class