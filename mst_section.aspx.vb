
Partial Class login_final
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "SECT_MST"
                Session("listqry") = "SECT_CODE,SECT_NAME"
                Session("prkey") = "SECT_CODE"
                Session("list") = "SECT_CODE,SECT_NAME"
                Session("page") = "mst_section.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub
    'Private Sub MessageBox(ByVal msg As String)
    '    Dim lbl As Label
    '    lbl.Text = "<script language='javascript'>" + Environment.NewLine + "window.alert('Good answer')</script>"
    '    Page.Controls.Add(lbl)
    'End Sub
End Class
