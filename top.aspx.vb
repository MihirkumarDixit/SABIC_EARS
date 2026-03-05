
Partial Class head
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("flg") = False Then
            Response.Redirect("login.aspx")
            'Response.Write("<script>window.open('login.aspx','_blank','scrollbars=0,resizable=1');</script>")
        End If
    End Sub

    'Protected Sub LinkButton1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LinkButton1.Click
    '    Session("flg") = False
    '    Response.Write("<script>window.open" & "('Index.aspx');self.close();</script>")

    '    Response.Write("<script>window.open" & "('top.aspx', '_top');top.close();</script>")
    '    Response.Write("<script>window.open" & "('bottom.aspx', '_bot');bot.close();</script>")
    '    Response.Write("<script>window.open" & "('login.aspx','_new');</script>")

    'Response.Write("<script> {window.opener=''; window.close();}</script>")
    'Response.Redirect("login.aspx")
    'End Sub
End Class
