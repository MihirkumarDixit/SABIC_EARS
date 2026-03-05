Imports EO.Web

Partial Class Menu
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
            Dim subchild As EO.Web.MenuItem

            For Each ParentMenu In Menu2.Items
                If ParentMenu.NavigateUrl = PageName Then
                    ParentMenu.Selected = True
                Else
                    For Each ChildMenu In ParentMenu.SubMenu.Items
                        For Each subchild In ChildMenu.SubMenu.Items
                            If subchild.Value = e.NavigationItem.Value Then 'subchild.Selected = True Then
                                Session("MenuItem") = subchild.Text
                                If ChildMenu.Value = "Transaction" Then
                                    Response.Redirect("pdr_rpt.aspx", False)
                                ElseIf ChildMenu.Value = "Monthly Reports" Then
                                    Response.Redirect("pdr_rpt.aspx", False)
                                ElseIf ChildMenu.Value = "Master" Then
                                    Response.Redirect("mstrpt.aspx")
                                ElseIf ChildMenu.Value = "Complience Report" Then
                                    Response.Redirect("pdr_rpt.aspx", False)
                                ElseIf ChildMenu.Value = "Summary Report" Then
                                    Response.Redirect("pdr_rpt.aspx", False)
                                ElseIf ChildMenu.Value = "Administration" Then
                                    Response.Redirect("Login.aspx")
                                End If
                                'ElseIf subchild.Value = "Master" Then
                                '    Response.Redirect("mstrpt.aspx", False)
                            End If
                        Next
                        If ChildMenu.Value = e.NavigationItem.Value Then
                            Session("MenuItem") = ChildMenu.Value
                            If ChildMenu.Value = "Leave Availed" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "LOP's List" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "Shift Detail" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "Seperation Report" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "Consoledated Summary" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "WO Present" Then
                                Response.Redirect("pdr_rpt.aspx", False)
                            ElseIf ChildMenu.Value = "Machine Status" Then
                                Response.Redirect("MachineStatus.aspx", False)
                            ElseIf ChildMenu.Value = "Daily Gate Guard Report" Then
                                Response.Redirect("rpt_guard_mst.aspx", False)
                            ElseIf ChildMenu.Value = "Visitor Gate Pass" Then
                                Response.Redirect("mstrpt2.aspx", False)
                            ElseIf ChildMenu.Value = "Employee Canteen" Then
                                Response.Redirect("mstrpt3.aspx", False)
                            End If
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub


End Class