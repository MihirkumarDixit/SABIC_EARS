
Partial Class mst_grade
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "GRD_MST"
                'HIDE....
                'Session("listqry") = "GRD_CODE,GRD_NAME,GRD_ABBR,WOCLUB,WOCOVER,PHCLUB,PHCOVER"
                Session("listqry") = "GRD_CODE,GRD_NAME,GRD_ABBR"
                Session("prkey") = "GRD_CODE"
                Session("list") = "GRD_CODE,GRD_NAME"
                Session("page") = "mst_grade.aspx"
            End If
            Session.LCID = 2057
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    'Protected Sub WOCLUB_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles WOCLUB.CheckedChanged
    '    Try
    '        If WOCLUB.Checked = True Then
    '            WOCOVER.Enabled = False
    '        Else
    '            WOCOVER.Enabled = True
    '        End If
    '    Catch ex As Exception
    '        Response.Write("<script>alert('Error " + ex.Message + "')</script>")
    '    End Try
    'End Sub

    'Protected Sub WOCOVER_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles WOCOVER.CheckedChanged
    '    Try
    '        If WOCOVER.Checked = True Then
    '            WOCLUB.Enabled = False
    '        Else
    '            WOCLUB.Enabled = True
    '        End If
    '    Catch ex As Exception
    '        Response.Write("<script>alert('Error " + ex.Message + "')</script>")
    '    End Try
    'End Sub

    'Protected Sub PHCLUB_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PHCLUB.CheckedChanged
    '    Try
    '        If PHCLUB.Checked = True Then
    '            PHCOVER.Enabled = False
    '        Else
    '            PHCOVER.Enabled = True
    '        End If
    '    Catch ex As Exception
    '        Response.Write("<script>alert('Error " + ex.Message + "')</script>")
    '    End Try
    'End Sub

    'Protected Sub PHCOVER_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PHCOVER.CheckedChanged
    '    Try
    '        If PHCOVER.Checked = True Then
    '            PHCLUB.Enabled = False
    '        Else
    '            PHCLUB.Enabled = True
    '        End If
    '    Catch ex As Exception
    '        Response.Write("<script>alert('Error " + ex.Message + "')</script>")
    '    End Try
    'End Sub

End Class
