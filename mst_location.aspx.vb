
Partial Class mst_location
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "LOC_MST"
                Session("listqry") = "LOC_CODE,LOC_NAME"
                Session("prkey") = "LOC_CODE"
                Session("list") = "LOC_CODE,LOC_NAME"
                Session("page") = "mst_location.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub
End Class
