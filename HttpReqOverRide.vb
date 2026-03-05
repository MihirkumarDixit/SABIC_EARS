
Public Class HttpReqOverRide
    Implements IHttpModule

    'Defines the set of characters that will be checked.
    'You can add to this list, or remove items from this list, as appropriate for your site
    Public Shared blackList As String() = {"--", ";--", ";", "/*", "*/", "'", "@@", "char(", "xp_"}

    Dim str As String = ""
    ', "alter ", "delete ", "drop ", "exec ", "execute ", "insert ", "kill ", "select ", "table ", "update "
    Public Sub Dispose() Implements IHttpModule.Dispose

        'no-op 
    End Sub

    'Tells ASP.NET that there is code to run during BeginRequest
    Public Sub Init(ByVal app As HttpApplication) Implements IHttpModule.Init
        AddHandler app.BeginRequest, AddressOf app_BeginRequest
    End Sub

    'For each incoming request, check the query-string, form and cookie values for suspicious values.
    Private Sub app_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        Dim Request As HttpRequest = TryCast(sender, HttpApplication).Context.Request
        'For Each key As String In Request.QueryString
        '    CheckInput(Request.QueryString(key))
        '    str = "QUERY"
        'Next
        For Each key As String In Request.Form
            CheckInput(Request.Form(key))
            'str = "FORM"
        Next
        'For Each key As String In Request.Cookies
        '    CheckInput(Request.Cookies(key).Value)
        '    str = "COOKIE"
        'Next
    End Sub

    'The utility method that performs the blacklist comparisons
    'You can change the error handling, and error redirect location to whatever makes sense for your site.
    Private Sub CheckInput(ByVal parameter As String)

        For i As Integer = 0 To blackList.Length - 1
            If (parameter.IndexOf(blackList(i), StringComparison.OrdinalIgnoreCase) >= 0) Then
                'System.IO.File.WriteAllText("D:\Bhaumik.txt", parameter + Environment.NewLine + blackList(i))
                HttpContext.Current.Response.Redirect("Error_Page.html")
            End If
        Next

    End Sub
    
End Class
'End Namespace
'End Class
