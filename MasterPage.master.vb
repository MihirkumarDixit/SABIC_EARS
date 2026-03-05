Imports System.Web.HttpCookie

Partial Class MasterPage
    Inherits System.Web.UI.MasterPage

    Private Const AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private Const AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String
    Public Property HttpOnly As Boolean

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Try
            'First, check for the existence of the Anti-XSS cookie
            Dim requestCookie = Request.Cookies(AntiXsrfTokenKey)
            Dim requestCookieGuidValue As Guid

            'If the CSRF cookie is found, parse the token from the cookie.
            'Then, set the global page variable and view state user
            'key. The global variable will be used to validate that it matches in the view state form field in the Page.PreLoad method.
            If requestCookie IsNot Nothing AndAlso Guid.TryParse(requestCookie.Value, requestCookieGuidValue) Then
                'Set the global token variable so the cookie value can be validated against the value in the view state form field in the Page.PreLoad method.
                _antiXsrfTokenValue = requestCookie.Value
                'Set the view state user key, which will be validated by the
                'framework during each request
                Page.ViewStateUserKey = _antiXsrfTokenValue
            Else
                'If the CSRF cookie is not found, then this is a new session.
                'Generate a new Anti-XSRF token
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N")

                'Set the view state user key, which will be validated by the Framework during each request
                Page.ViewStateUserKey = _antiXsrfTokenValue

                'Create the non-persistent CSRF cookie
                Dim responseCookie As HttpCookie = New HttpCookie(AntiXsrfTokenKey)
                If True Then
                    'Set the HttpOnly property to prevent the cookie from being accessed by client side script
                    HttpOnly = True

                    'Add the Anti-XSRF token to the cookie value
                    responseCookie.Value = _antiXsrfTokenValue
                End If

                'If we are using SSL, the cookie should be set to secure to prevent it from being sent over HTTP connections
                If FormsAuthentication.RequireSSL AndAlso Request.IsSecureConnection Then
                    responseCookie.Secure = True
                End If

                'Add the CSRF cookie to the response
                'Response.Cookies.[Set](HttpContext.Current.Request.Cookies(responseCookie.ToString))
                'Response.Cookies.[Set](responseCookie)
                Response.Cookies.Set(responseCookie)
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error while master page init')</script>")
        End Try
       


    End Sub

    Private Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try
            'During the initial page load, add the Anti-XSRF token and user
            'name to the ViewState
            If Not IsPostBack Then
                'Set Anti-XSRF token
                ViewState(AntiXsrfTokenKey) = Page.ViewStateUserKey

                'If a user name is assigned, set the user name
                ViewState(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, [String].Empty)
            Else
                'During all subsequent post backs to the page, the token value from
                'the cookie should be validated against the token in the view state
                'form field. Additionally user name should be compared to the
                'authenticated users name
                'Validate the Anti-XSRF token
                If DirectCast(ViewState(AntiXsrfTokenKey), String) <> _antiXsrfTokenValue OrElse DirectCast(ViewState(AntiXsrfUserNameKey), String) <> (If(Context.User.Identity.Name, [String].Empty)) Then
                    'Response.Write("<script>alert('VALIDATION OF ANTI-XSRF TOKEN FAILED\n'" + DirectCast(ViewState(AntiXsrfTokenKey), String) + " \n " + _antiXsrfTokenValue + ")</script>")
                    'System.IO.File.AppendAllText("D:/SABIC.TXT", Environment.NewLine + "VALUE-1: " + DirectCast(ViewState(AntiXsrfTokenKey), String) + ", VALUE-2: " + _antiXsrfTokenValue) 
                    Throw New InvalidOperationException("Validation of " + "Anti-XSRF token failed.")
                End If
            End If


            Response.Cache.SetNoStore()     'Clearing cache in internet explorer using "master pages"   MIHIR   02-July-2014
        Catch ex As Exception
            Response.Write("<script>alert('Error while master page load')</script>")
        End Try
        
    End Sub
    
    Private Sub Page_PreRender(sender As Object, e As System.EventArgs) Handles Me.PreRender
       
    End Sub

End Class

