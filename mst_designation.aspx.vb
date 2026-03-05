
Partial Class master_desicnation
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "DSG_MST"
                Session("listqry") = "DSG_CODE,DSG_NAME,DSG_DESC"
                Session("prkey") = "DSG_CODE"
                Session("list") = "DSG_CODE,DSG_NAME"
                Session("page") = "mst_designation.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

End Class
