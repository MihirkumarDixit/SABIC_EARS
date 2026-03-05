Public Partial Class mst_area
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "AREA_MST"
                Session("listqry") = "AREA_CODE,AREA_NAME,AREA_DESC"
                Session("prkey") = "AREA_CODE"
                Session("list") = "AREA_CODE,AREA_NAME"
                Session("page") = "mst_area.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

End Class