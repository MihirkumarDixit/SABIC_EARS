Imports System.Data.OleDb
Imports System.Data

Partial Class user_maint
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim i As Integer = 0
    Dim ds, ds1 As New DataSet
    Dim da, da1 As New OleDbDataAdapter
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("page") = "user_maint.aspx"
                If Not IsPostBack Then
                    Call Fill_Data()
                End If
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Fill_Data()
        'MEHUL START
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        da = New OleDbDataAdapter("select SRNO,MENU_LABEL from MENU_MST order by SRNO", con)
        da.Fill(ds, "MENU_MST")
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            GV.DataBind()
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub Find_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Find.Click
        lbl_Msg.Text = ""
        Call Fill_Data()
        Call Fill_Rdo()
        'Session("GridPage") = 0
    End Sub

    Private Sub Fill_Rdo()
        Dim j As Integer = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        If USER_NAME.Text <> "" Then
            da1 = New OleDbDataAdapter("select USER_NAME,RIGHTS,SUPERUSER from USER_MST where USER_NAME='" + USER_NAME.Text + "'", con)
            da1.Fill(ds1, "USER_MST")
            If ds1.Tables(0).Rows.Count > 0 Then
                'j = Session("GridPage")
                Dim tmpRights As String = ds1.Tables("USER_MST").Rows(0)("RIGHTS").ToString
                SUPERUSER.Checked = IIf(ds1.Tables("USER_MST").Rows(0)("SUPERUSER").ToString = "Y", True, False)
                Dim Rdo1 As RadioButton
                Dim Rdo2 As RadioButton
                Dim Rdo3 As RadioButton
                Dim Rdo4 As RadioButton
                For Each rowItem As GridViewRow In GV.Rows
                    j = j + 1
                    Rdo1 = CType(rowItem.FindControl("R1"), RadioButton)
                    Rdo2 = CType(rowItem.FindControl("R2"), RadioButton)
                    Rdo3 = CType(rowItem.FindControl("R3"), RadioButton)
                    Rdo4 = CType(rowItem.FindControl("R4"), RadioButton)
                    If Mid(tmpRights, j, 1) = "1" Then
                        Rdo1.Checked = True
                        'Rdo1.Checked = DirectCast(sender, RadioButton).Checked
                    ElseIf Mid(tmpRights, j, 1) = "2" Then
                        Rdo2.Checked = True
                        'Rdo2.Checked = DirectCast(sender, RadioButton).Checked
                    ElseIf Mid(tmpRights, j, 1) = "3" Then
                        Rdo3.Checked = True
                        'Rdo3.Checked = DirectCast(sender, RadioButton).Checked
                    ElseIf Mid(tmpRights, j, 1) = "4" Then
                        Rdo4.Checked = True
                        'Rdo4.Checked = DirectCast(sender, RadioButton).Checked
                    Else
                        Rdo1.Checked = True
                        'Rdo1.Checked = DirectCast(sender, RadioButton).Checked
                    End If
                Next
            Else
                lbl_Msg.Text = "No Data Found...!"
            End If
        End If
        ds1.Clear()
        ds1.Dispose()
        da1.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    'Private Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV.PageIndexChanging
    '    'mehul start
    '    Dim PgIndex = e.NewPageIndex
    '    GV.PageIndex = PgIndex
    '    Call Fill_Data()
    '    If PgIndex = 0 Then
    '        Session("GridPage") = 0
    '    ElseIf PgIndex = 1 Then
    '        Session("GridPage") = 25
    '    ElseIf PgIndex = 2 Then
    '        Session("GridPage") = 50
    '    End If
    '    Call Fill_Rdo()
    '    'mehul end
    'End Sub

    Protected Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub btn_Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Save.Click
        'Dim tmpRights As String = ""
        'Dim tmpRights1 As String = ""
        'Dim tmpRights2 As String = ""
        'Dim tmpRights3 As String = ""
        Dim newRights As String = ""
        'MEHUL

        'da = New OleDbDataAdapter("select user_name,rights from USER_MST where user_name='" + USER_NAME.Text + "'", con)
        'da.Fill(ds, "USER_MST")
        'If ds.Tables("USER_MST").Rows.Count > 0 Then
        '    tmpRights = ds.Tables("USER_MST").Rows(0)("rights").ToString
        '    If Session("GridPage") = 0 Then
        '        tmpRights1 = IIf(Mid(tmpRights, 1, 25) = "", "0000000000000000000000000", Mid(tmpRights, 1, 25))
        '    ElseIf Session("GridPage") = 25 Then
        '        tmpRights2 = IIf(Mid(tmpRights, 26, 25) = "", "0000000000000000000000000", Mid(tmpRights, 26, 25))
        '    ElseIf Session("GridPage") = 50 Then
        '        tmpRights3 = IIf(Mid(tmpRights, 51, 25) = "", "0000000000000000000000000", Mid(tmpRights, 51, 25))
        '    End If

        '    If Session("GridPage") = 0 Then
        '        tmpRights1 = newRights
        '    ElseIf Session("GridPage") = 25 Then
        '        tmpRights2 = newRights
        '    ElseIf Session("GridPage") = 50 Then
        '        tmpRights3 = newRights
        '    Else
        '        tmpRights1 = newRights
        '    End If
        '    tmpRights = tmpRights1 + tmpRights2 + tmpRights3
        'End If


        For Each rowItem As GridViewRow In GV.Rows
            Dim Rdo1 As RadioButton = CType(rowItem.FindControl("R1"), RadioButton)
            Dim Rdo2 As RadioButton = CType(rowItem.FindControl("R2"), RadioButton)
            Dim Rdo3 As RadioButton = CType(rowItem.FindControl("R3"), RadioButton)
            Dim Rdo4 As RadioButton = CType(rowItem.FindControl("R4"), RadioButton)
            If Rdo1.Checked = True Then
                newRights = newRights + "1"
            ElseIf Rdo2.Checked = True Then
                newRights = newRights + "2"
            ElseIf Rdo3.Checked = True Then
                newRights = newRights + "3"
            ElseIf Rdo4.Checked = True Then
                newRights = newRights + "4"
            Else
                newRights = newRights + "0"
            End If
        Next

        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmd = New OleDbCommand("update USER_MST set rights='" + newRights + "',superuser='" + IIf(SUPERUSER.Checked = True, "Y", "N").ToString + "' where user_name='" + USER_NAME.Text + "'", con)
        Dim p = cmd.ExecuteNonQuery()
        If p > 0 Then
            lbl_Msg.Text = "Data Save Successfully..."
        Else
            lbl_Msg.Text = "Data Not Saved..."
        End If
        cmd.Dispose()
        'ds.Clear()
        'ds.Dispose()
        'da.Dispose()
        con.Close()
        con.Dispose()
    End Sub

End Class