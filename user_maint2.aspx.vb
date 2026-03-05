Imports System.Data.OleDb
Imports System.Data
Imports EO.Web.Grid

Partial Class user_maint2
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim i As Integer = 0
    Dim cmd, cmd2 As New OleDbCommand

    Protected Sub LinkButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LinkButton1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Protected Sub btn_Create_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Create.Click
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmd2 = New OleDbCommand("select count(user_name) from USER_MST where user_name='" + USER_CREATE.Text + "'", con)
        If cmd2.ExecuteScalar > 0 Then
            lbl_Create.Text = "UserName already available in DataBase..."
        Else
            cmd = New OleDbCommand("insert into USER_MST(user_name,password) values('" + USER_CREATE.Text + "','" + USER_CREATE.Text + "')", con)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                lbl_Create.Text = "User Created Successfully..."
            End If
        End If
        cmd.Dispose()
        cmd2.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub btn_Reset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Reset.Click
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmd = New OleDbCommand("update USER_MST set password='" + USER_RESET.Text + "' where user_name='" + USER_RESET.Text + "'", con)
        i = cmd.ExecuteNonQuery()
        If i > 0 Then
            lbl_Reset.Text = "Password Reset Successfully..."
        Else
            lbl_Reset.Text = "UserName not available in Database..."
        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub btn_Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Delete.Click
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmd = New OleDbCommand("delete from USER_MST where user_name='" + USER_DELETE.Text + "'", con)
        i = cmd.ExecuteNonQuery()
        If i > 0 Then
            lbl_Delete.Text = "User Deleted Successfully..."
        Else
            lbl_Delete.Text = "UserName not available in Database..."
        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub btn_Cclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Cclear.Click
        USER_CREATE.Text = ""
        lbl_Create.Text = ""
    End Sub

    Protected Sub btn_Rclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Rclear.Click
        USER_RESET.Text = ""
        lbl_Reset.Text = ""
    End Sub

    Protected Sub btn_DClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DClear.Click
        USER_DELETE.Text = ""
        lbl_Delete.Text = ""
    End Sub

End Class