
Partial Class mst_category
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "CATAGORY_MST"
                Session("listqry") = "CTG_CODE,CTG_NAME,CTG_DESC,STARTDAY"
                Session("prkey") = "CTG_CODE"
                Session("list") = "CTG_CODE,CTG_NAME,CTG_DESC"
                Session("page") = "mst_category.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

End Class
