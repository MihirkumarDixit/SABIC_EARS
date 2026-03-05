Partial Public Class mst_sbu
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "SBU_MST"
                Session("listqry") = "SBU_CODE,SBU_NAME,SBU_DESC"
                Session("prkey") = "SBU_CODE"
                Session("list") = "SBU_CODE,SBU_NAME"
                Session("page") = "mst_sbu.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class