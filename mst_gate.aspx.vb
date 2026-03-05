Partial Class mst_gate
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "GATE_MST"
                Session("listqry") = "GATE_CODE,NAME"
                Session("prkey") = "GATE_CODE"
                Session("list") = "GATE_CODE,NAME"
                Session("page") = "mst_gate.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class