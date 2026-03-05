Imports System.Data
Imports System.Data.OleDb

Partial Class mst_leave
    Inherits System.Web.UI.Page

    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim da, da1 As New OleDbDataAdapter
    Dim ds, ds1 As New DataSet
    Dim cmd As New OleDbCommand

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim i As Integer = 0
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                LV_MONTH.Text = 1
                MAX_BAL.Text = 100
                Session("teb") = "LEAVE_MST"
                Session("listqry") = "LEAVE_CODE,LEAVE_NAME,LEAVE_MIN,LEAVE_MAX,PR_EQU,AB_EQU,LV_EQU,WO_CLUB,WO_COVER,PH_CLUB,PH_COVER,CLUB,CLUB_LST,LWB,YEARLY_LEAVE,MAX_BAL,LV_MONTH"

                Session("prkey") = "LEAVE_CODE"
                Session("list") = "LEAVE_CODE,LEAVE_NAME,LEAVE_MIN,LEAVE_MAX"
                Session("page") = "mst_leave.aspx"
            End If
            Session.LCID = 2057
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            If Not IsPostBack Then
                da = New OleDbDataAdapter("select LEAVE_CODE,LEAVE_NAME from LEAVE_MST order by LEAVE_CODE", con)
                da.Fill(ds, "LEAVE_MST")
                If ds.Tables(0).Rows.Count > 0 Then
                    For i = 0 To ds.Tables(0).Rows.Count - 1
                        ListBox1.Items.Add(ds.Tables(0).Rows(i)("LEAVE_CODE").ToString)
                    Next
                End If
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                CLUB_CheckedChanged(sender, e)
                Dim Leave_Code = Session("Where")
                If Leave_Code = "" Then
                    da1 = New OleDbDataAdapter("select top 1 LEAVE_CODE,CLUB_LST from LEAVE_MST order by LEAVE_CODE", con)
                    da1.Fill(ds1, "LEAVE_MST")
                    If ds1.Tables(0).Rows.Count > 0 Then
                        Leave_Code = ds1.Tables(0).Rows(0)("LEAVE_CODE").ToString
                    End If
                End If
                '
                da1 = New OleDbDataAdapter("select LEAVE_CODE,CLUB_LST from LEAVE_MST where LEAVE_CODE='" + Leave_Code.ToString + "' order by CLUB_LST", con)
                da1.Fill(ds1, "LEAVE_MST")
                If ds1.Tables(0).Rows.Count > 0 Then
                    Dim lst_val = ds1.Tables(0).Rows(0)("CLUB_LST").ToString
                    Dim ar As Array = lst_val.Split(","c)
                    For i = 0 To ar.Length - 1
                        If ar(i) <> "" Then
                            ListBox2.Items.Add(ar(i))
                            CLUB_LST.Text = CLUB_LST.Text + ar(i) + ","
                        End If
                    Next
                End If
                ds1.Clear()
                ds1.Dispose()
                da1.Dispose()
                '
            End If
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If ListBox1.Items.Count > 0 And ListBox1.SelectedIndex >= 0 Then
            'new one
            Dim Lst_Val As Integer = 0
            Dim tmp As String = ListBox1.Items(ListBox1.SelectedIndex).ToString
            For k As Integer = 0 To ListBox2.Items.Count - 1
                If (tmp = ListBox2.Items.Item(k).ToString) Or (tmp = LEAVE_CODE.Text) Then
                    Lst_Val = 0
                    Exit For
                Else
                    Lst_Val += 1
                End If
            Next
            If Lst_Val > 0 Then
                ListBox2.Items.Add(ListBox1.Items(ListBox1.SelectedIndex))
            End If
            CLUB_LST.Text = CLUB_LST.Text + (ListBox1.Items(ListBox1.SelectedIndex)).ToString + ","
            '
            'ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
            ListBox1.ClearSelection()
            ListBox2.ClearSelection()
        End If
    End Sub

    Protected Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ListBox2.Items.Count > 0 And ListBox2.SelectedIndex >= 0 Then
            'ListBox1.Items.Add(ListBox2.Items(ListBox2.SelectedIndex))
            '
            Dim lst_val = (ListBox2.Items(ListBox2.SelectedIndex)).ToString
            Dim club_val As String = ""
            Dim ar As Array
            ar = CLUB_LST.Text.Split(","c)
            For i As Integer = 0 To ar.Length - 1
                If ar(i) = lst_val Then
                    ar(i) = ""
                End If
                If ar(i) <> "" Then
                    club_val = club_val + ar(i) + ","
                End If
            Next
            CLUB_LST.Text = club_val
            '
            ListBox2.Items.RemoveAt(ListBox2.SelectedIndex)
            ListBox1.ClearSelection()
            ListBox2.ClearSelection()
        End If
    End Sub

    Protected Sub CLUB_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CLUB.CheckedChanged
        If CLUB.Checked = True Then
            ListBox1.Enabled = True
            ListBox2.Enabled = True
            Button1.Enabled = True
            Button3.Enabled = True
        Else
            Me.ListBox1.Enabled = False
            Me.ListBox2.Enabled = False
            Button1.Enabled = False
            Button3.Enabled = False
        End If
    End Sub

    Protected Sub LWB_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LWB.CheckedChanged
        Try
            If LWB.Checked = True Then
                PR_EQU.Enabled = False
                LV_EQU.Enabled = False
                PR_EQU.Checked = False
                AB_EQU.Enabled = False
                AB_EQU.Checked = False
                LV_EQU.Checked = False
                WO_CLUB.Enabled = False
                WO_COVER.Enabled = False
                PH_CLUB.Enabled = False
                PH_COVER.Enabled = False
                CLUB.Enabled = False
                CLUB.Checked = False
                WO_CLUB.Checked = False
                WO_COVER.Checked = False
                PH_CLUB.Checked = False
                PH_COVER.Checked = False
            Else
                PR_EQU.Enabled = True
                LV_EQU.Enabled = True
                AB_EQU.Enabled = True
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub PR_EQU_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PR_EQU.CheckedChanged
        Try
            If PR_EQU.Checked = True Then
                WO_CLUB.Enabled = False
                WO_COVER.Enabled = False
                PH_CLUB.Enabled = False
                PH_COVER.Enabled = False
                CLUB.Enabled = False
                CLUB.Checked = False
                WO_CLUB.Checked = False
                WO_COVER.Checked = False
                PH_CLUB.Checked = False
                PH_COVER.Checked = False
                ListBox1.Enabled = False
                ListBox2.Enabled = False
                Button1.Enabled = False
                Button3.Enabled = False
            Else
                WO_CLUB.Enabled = True
                WO_COVER.Enabled = True
                PH_CLUB.Enabled = True
                PH_COVER.Enabled = True
                CLUB.Enabled = True
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub AB_EQU_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AB_EQU.CheckedChanged
        Try
            If AB_EQU.Checked = True Then
                WO_CLUB.Enabled = True
                WO_COVER.Enabled = True
                PH_CLUB.Enabled = True
                PH_COVER.Enabled = True
                CLUB.Enabled = True
            End If
        Catch ex As Exception
        End Try
    End Sub

End Class