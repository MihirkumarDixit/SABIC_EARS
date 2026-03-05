Imports EO.Web

Partial Class Emp_User
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Menu2_ItemClick(ByVal sender As System.Object, ByVal e As EO.Web.NavigationItemEventArgs) Handles Menu2.ItemClick
        Try
            '-- Get page name from relative path --
            Dim ThisPage As String = Page.AppRelativeVirtualPath
            Dim SlashPos As Integer = InStrRev(ThisPage, "/")
            Dim PageName As String = Right(ThisPage, Len(ThisPage) - SlashPos)
            '-- Select menu item with matching NavigateUrl property --
            Dim ParentMenu As EO.Web.MenuItem
            Dim ChildMenu As EO.Web.MenuItem
            For Each ParentMenu In Menu2.Items
                If ParentMenu.NavigateUrl = PageName Then
                    ParentMenu.Selected = True
                Else
                    For Each ChildMenu In ParentMenu.SubMenu.Items
                        If e.NavigationItem.Value = "Employee Leave" Then
                            Response.Redirect("employee_leave.aspx")
                            Exit For
                        ElseIf ChildMenu.Value = e.NavigationItem.Value Then
                            Session("MenuItem") = e.NavigationItem.Value
                            Response.Redirect("emp_rpt.aspx")
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

End Class
