Imports System.Data.OleDb
Imports System.Data

Partial Class tran_leave_debit
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da, da1, da2, da3, da4, da5, da6 As OleDbDataAdapter
    Dim ds, ds1, ds2, ds3, ds4, ds5, ds6 As New DataSet
    Dim cmd, cmd1, cmd2 As OleDbCommand
    Dim c1 As Integer = 0
    Dim Dt As New DataTable

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

    Private Sub Disable_Control()
        exit1.Enabled = True
        MONTH.Enabled = False
        YEAR.Enabled = False
        COMP_CODE.Enabled = False
        Save.Enabled = False
        ALL.Enabled = False
        SELRNG.Enabled = False
        SELEMP.Enabled = False
        LB1.Enabled = False
        BL1.Enabled = False
        LB2.Enabled = False
        BL2.Enabled = False
        LB3.Enabled = False
        BL3.Enabled = False
        LB4.Enabled = False
        BL4.Enabled = False
        LB5.Enabled = False
        BL5.Enabled = False
        LB6.Enabled = False
        BL6.Enabled = False
        ENCASHED.Enabled = False
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'MEHUL START
        Dim LstItm As New ListItem
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "opbal"
                Session("listqry") = "EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6"
                Session("prkey") = "EMP_CODE"
                Session("list") = "EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6"
                Session("page") = "tran_leave_debit.aspx"
            End If
            If Not IsPostBack Then
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST order by COMP_CODE asc", con)
                da.Fill(ds, "COMP_MST")
                If ds.Tables(0).Rows.Count > 0 Then
                    For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                        LstItm = New ListItem
                        LstItm.Text = ds.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString
                        LstItm.Value = ds.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString
                        COMP_CODE.Items.Add(LstItm)
                    Next
                End If
                COMP_CODE.SelectedIndex = 0
                Call Leave_Balance()
                da.Dispose()
                ds.Clear()
                ds.Dispose()
                con.Close()
                con.Dispose()
                Dim years As Integer = DateTime.Now.Year
                Dim y As Integer = years
                For y = years To years - 10 Step -1
                    YEAR.Items.Add(y.ToString)
                Next
            End If
            Dim lastOfMonth As DateTime = DateTime.Now.Date.AddDays(-(DateTime.Now.Day - 1)).AddMonths(1).AddDays(-1)
            If Day(Now).ToString <> Mid(lastOfMonth.ToString, 1, 2) Then
                Call Disable_Control()
                Label1.Text = "Warning : This Page Enable only on Last Day of Month..."
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Leave_Balance()
        If con.State = ConnectionState.Closed Then con.Open()
        da1 = New OleDbDataAdapter("select COMP_CODE,isnull(LB1,'') as LB1,isnull(LB2,'') as LB2,isnull(LB3,'') as LB3,isnull(LB4,'') as LB4,isnull(LB5,'') as LB5,isnull(LB6,'') as LB6 from COMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "'", con)
        da1.Fill(ds1, "COMP_MST")
        If ds1.Tables(0).Rows.Count > 0 Then
            LB1.Text = ds1.Tables("COMP_MST").Rows(0)("LB1").ToString
            LB2.Text = ds1.Tables("COMP_MST").Rows(0)("LB2").ToString
            LB3.Text = ds1.Tables("COMP_MST").Rows(0)("LB3").ToString
            LB4.Text = ds1.Tables("COMP_MST").Rows(0)("LB4").ToString
            LB5.Text = ds1.Tables("COMP_MST").Rows(0)("LB5").ToString
            LB6.Text = ds1.Tables("COMP_MST").Rows(0)("LB6").ToString
        End If
        If LB1.Text = "" Then
            LB1.Visible = False
            BL1.Visible = False
        End If
        If LB2.Text = "" Then
            LB2.Visible = False
            BL2.Visible = False
        End If
        If LB3.Text = "" Then
            LB3.Visible = False
            BL3.Visible = False
        End If
        If LB4.Text = "" Then
            LB4.Visible = False
            BL4.Visible = False
        End If
        If LB5.Text = "" Then
            LB5.Visible = False
            BL5.Visible = False
        End If
        If LB6.Text = "" Then
            LB6.Visible = False
            BL6.Visible = False
        End If
        da1.Dispose()
        ds1.Clear()
        ds1.Dispose()
        con.Close()
    End Sub

    Protected Sub RadioButton3_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ALL.CheckedChanged
        Try
            MultiView1.Visible = False
            blank()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub RadioButton4_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SELRNG.CheckedChanged
        Try
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 0
            blank()
            ld()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub RadioButton5_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SELEMP.CheckedChanged
        Try
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 1
            Call GV_Fill()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Manual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Manual.CheckedChanged
        Try
            MultiView1.Visible = True
            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub GV_Fill()
        'mehul
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        da = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME FROM EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' order by EMP_CODE asc", con)
        da.Fill(ds, "EMP_MST")
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            GV.DataBind()
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
        'end mehul
    End Sub

    Protected Sub Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Save.Click
        Save.Enabled = False
        Dim whr As String = ""
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim k As Integer = 0
        Dim b1 = 0
        Dim b2 = 0
        Dim b3 = 0
        Dim b4 = 0
        Dim b5 = 0
        Dim b6 = 0
        Dim OP_str As String = ""
        Label1.Text = ""
        Try
            'MEHUL START
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            If ALL.Checked = True Then
                da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' order by emp_code", con)
                da.Fill(Dt)
                Dim E_Cnt = Dt.Rows.Count
                If Dt.Rows.Count > 0 Then
                    For l As Integer = 0 To E_Cnt - 1
                        b1 = CDbl(Dt.Rows(l)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(l)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(l)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(l)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(l)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(l)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                        'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                        If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                            Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        Else
                            'before update Log
                            Call Log_before_Update(Dt.Rows(l)("emp_code").ToString)
                            '
                            'UPDATE in EMP_MST , bal. deduction...
                            cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE='" + Dt.Rows(l)("emp_code").ToString + "'", con)
                            i = cmd.ExecuteNonQuery()
                            'after update Log
                            Call Log_after_Update(Dt.Rows(l)("emp_code").ToString)
                            '
                            'Find record available in DB ?
                            cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                            j = cmd2.ExecuteScalar
                            'Data Not found then j=0
                            If j = 0 Then
                                'INSERT
                                If ENCASHED.Checked = True Then
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + Dt.Rows(l)("emp_code").ToString + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                Else
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + Dt.Rows(l)("emp_code").ToString + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                End If
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after Insert Log
                                Call Log_Update2(Dt.Rows(l)("emp_code").ToString)
                                '
                            Else
                                If ENCASHED.Checked = True Then
                                    OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                Else
                                    OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                End If
                                'before update Log
                                Call Log_before_Update(Dt.Rows(l)("emp_code").ToString, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after update Log
                                Call Log_after_Update(Dt.Rows(l)("emp_code").ToString, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                            End If
                        End If
                    Next
                End If

            ElseIf SELRNG.Checked = True Then

                If DEPT_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + "and DEPT_CODE between '" + DEPT_NMFRM.SelectedItem.Value + "' and '" + DEPT_NMTO.SelectedItem.Value + "'"
                End If

                If DSG_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and DSG_CODE between '" + DSG_NMFRM.SelectedItem.Value + "' and '" + DSG_NMTO.SelectedItem.Value + "'"
                End If

                If CTG_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and '" + CTG_NMTO.SelectedItem.Value + "'"
                End If

                'If SEC_NMFRM.SelectedItem.Text <> " " Then
                '    whr = whr + " and SEC_CODE between '" + SEC_NMFRM.SelectedItem.Value + "' and '" + SEC_NMTO.SelectedItem.Value + "'"
                'End If

                If GRD_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and GRD_CODE between '" + GRD_NMFRM.SelectedItem.Value + "' and '" + GRD_NMTO.SelectedItem.Value + "'"
                End If

                If LOC_NAME.SelectedItem.Text <> "" Then
                    whr = whr + " and LOC_CODE='" + LOC_NAME.SelectedItem.Value + "'"
                End If

                If AREA_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and AREA_CODE between '" + AREA_NMFRM.SelectedItem.Value + "' and '" + AREA_NMTO.SelectedItem.Value + "'"
                End If

                If SBU_NMFRM.SelectedItem.Text <> " " Then
                    whr = whr + " and SBU_CODE between '" + SBU_NMFRM.SelectedItem.Value + "' and '" + SBU_NMTO.SelectedItem.Value + "'"
                End If


                da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "'" + whr.ToString + " order by emp_code", con)
                da.Fill(Dt)
                Dim E_Cnt = Dt.Rows.Count
                If Dt.Rows.Count > 0 Then
                    For l As Integer = 0 To E_Cnt - 1
                        b1 = CDbl(Dt.Rows(l)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(l)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(l)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(l)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(l)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(l)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                        'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                        If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                            Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        Else
                            'UPDATE in EMP_MST , bal. deduction...
                            'before update Log
                            Call Log_before_Update(Dt.Rows(l)("emp_code").ToString)
                            '
                            cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE='" + Dt.Rows(l)("emp_code").ToString + "'", con)
                            i = cmd.ExecuteNonQuery()
                            'after update Log
                            Call Log_after_Update(Dt.Rows(l)("emp_code").ToString)
                            '
                            'Find record available in DB ?
                            cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                            j = cmd2.ExecuteScalar
                            'Data Not found then j=0
                            If j = 0 Then
                                'INSERT
                                If ENCASHED.Checked = True Then
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + Dt.Rows(l)("emp_code").ToString + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                Else
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + Dt.Rows(l)("emp_code").ToString + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                End If
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after Insert Log
                                Call Log_Update2(Dt.Rows(l)("emp_code").ToString)
                                '
                            Else
                                If ENCASHED.Checked = True Then
                                    OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                Else
                                    OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + Dt.Rows(l)("emp_code").ToString + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                End If
                                'before update Log
                                Call Log_before_Update(Dt.Rows(l)("emp_code").ToString, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after update Log
                                Call Log_after_Update(Dt.Rows(l)("emp_code").ToString, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                            End If
                        End If
                    Next
                End If

            ElseIf SELEMP.Checked = True Then

                For Each row As GridViewRow In GV.Rows
                    Dim cb As CheckBox = row.FindControl("chk")
                    If cb IsNot Nothing AndAlso cb.Checked Then
                        da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + row.Cells(1).Text + "'", con)
                        da.Fill(Dt)
                        If Dt.Rows.Count > 0 Then
                            b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                            b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                            b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                            b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                            b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                            b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                        End If
                        'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                        If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                            Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                            'Exit Sub
                        Else
                            'UPDATE in EMP_MST , bal. deduction...
                            'before update Log
                            Call Log_before_Update(row.Cells(1).Text)
                            '
                            cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + row.Cells(1).Text + "'", con)
                            i = cmd.ExecuteNonQuery()
                            'after update Log
                            Call Log_after_Update(row.Cells(1).Text)
                            '
                            'Find record available in DB ?
                            cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + row.Cells(1).Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                            j = cmd2.ExecuteScalar
                            'Data Not found then j=0
                            If j = 0 Then
                                'INSERT
                                If ENCASHED.Checked = True Then
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + row.Cells(1).Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                Else
                                    OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + row.Cells(1).Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                                End If
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after Insert Log
                                Call Log_Update2(row.Cells(1).Text)
                                '
                            Else
                                If ENCASHED.Checked = True Then
                                    OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + row.Cells(1).Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                Else
                                    OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + row.Cells(1).Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                                End If
                                'before update Log
                                Call Log_before_Update(row.Cells(1).Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                                cmd1 = New OleDbCommand(OP_str, con)
                                i += cmd1.ExecuteNonQuery
                                'after update Log
                                Call Log_after_Update(row.Cells(1).Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                                '
                            End If
                            row.Cells(1).ForeColor = Drawing.Color.Blue
                            row.Cells(2).ForeColor = Drawing.Color.Blue
                            cb.Checked = False
                        End If
                    End If
                Next

            ElseIf Manual.Checked = True Then

                If txt_EmpCode1.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode1.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode1.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode1.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode1.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode1.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode1.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode1.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode1.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode1.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode1.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode1.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode1.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode1.Text = ""
                    End If
                End If

                If txt_EmpCode2.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode2.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode2.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode2.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode2.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode2.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode2.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode2.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode2.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode2.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode2.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode2.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode2.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode2.Text = ""
                    End If
                End If
                If txt_EmpCode3.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode3.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode3.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode3.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode3.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode3.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode3.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode3.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode3.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode3.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode3.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode3.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode3.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode3.Text = ""
                    End If
                End If
                If txt_EmpCode4.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode4.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode4.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode4.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode4.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode4.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode4.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode4.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode4.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode4.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode4.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode4.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode4.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode4.Text = ""
                    End If
                End If
                If txt_EmpCode5.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode5.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode5.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode5.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode5.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode5.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode5.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode5.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode5.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode5.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode5.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode5.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode5.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode5.Text = ""
                    End If
                End If
                If txt_EmpCode6.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode6.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode6.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode6.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode6.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode6.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode6.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode6.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode6.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode6.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode6.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode6.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode6.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode6.Text = ""
                    End If
                End If
                If txt_EmpCode7.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode7.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode7.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode7.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode7.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode7.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode7.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode7.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode7.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode7.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode7.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode7.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode7.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode7.Text = ""
                    End If
                End If
                If txt_EmpCode8.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode8.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode8.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode8.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode8.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode8.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode8.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode8.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode8.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode8.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode8.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode8.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode8.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode8.Text = ""
                    End If
                End If
                If txt_EmpCode9.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode9.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode9.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode9.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode9.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode9.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode9.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode9.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode9.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode9.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode9.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode9.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode9.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode9.Text = ""
                    End If
                End If
                If txt_EmpCode10.Text <> "" Then
                    da = New OleDbDataAdapter("select emp_code,isnull(bl1,'0') as bl1,isnull(bl2,'0') as bl2,isnull(bl3,'0') as bl3,isnull(bl4,'0') as bl4,isnull(bl5,'0') as bl5,isnull(bl6,'0') as bl6 from EMP_MST where comp_code='" + COMP_CODE.SelectedItem.Value + "' and EMP_CODE = '" + txt_EmpCode10.Text + "'", con)
                    da.Fill(Dt)
                    If Dt.Rows.Count > 0 Then
                        b1 = CDbl(Dt.Rows(0)("bl1").ToString) - CDbl(IIf(BL1.Text = "", "0", BL1.Text))
                        b2 = CDbl(Dt.Rows(0)("bl2").ToString) - CDbl(IIf(BL2.Text = "", "0", BL2.Text))
                        b3 = CDbl(Dt.Rows(0)("bl3").ToString) - CDbl(IIf(BL3.Text = "", "0", BL3.Text))
                        b4 = CDbl(Dt.Rows(0)("bl4").ToString) - CDbl(IIf(BL4.Text = "", "0", BL4.Text))
                        b5 = CDbl(Dt.Rows(0)("bl5").ToString) - CDbl(IIf(BL5.Text = "", "0", BL5.Text))
                        b6 = CDbl(Dt.Rows(0)("bl6").ToString) - CDbl(IIf(BL6.Text = "", "0", BL6.Text))
                    End If
                    'MINUS value check and STRICTLY PREVENT to INSERT,UPDATE in DB
                    If b1 < 0 Or b2 < 0 Or b3 < 0 Or b4 < 0 Or b5 < 0 Or b6 < 0 Then
                        Label1.Text = "Leave NOT Debited [Reason : Available Leave have not sufficient balance]..."
                        'Exit Sub
                    Else
                        'UPDATE in EMP_MST , bal. deduction...
                        'before update Log
                        Call Log_before_Update(txt_EmpCode10.Text)
                        '
                        cmd = New OleDbCommand("update EMP_MST set bl1='" + b1.ToString + "',bl2='" + b2.ToString + "',bl3='" + b3.ToString + "',bl4='" + b4.ToString + "',bl5='" + b5.ToString + "',bl6='" + b6.ToString + "' where EMP_CODE = '" + txt_EmpCode10.Text + "'", con)
                        i = cmd.ExecuteNonQuery()
                        'after update Log
                        Call Log_after_Update(txt_EmpCode10.Text)
                        '
                        'Find record available in DB ?
                        cmd2 = New OleDbCommand("select count(*) from opbal where EMP_CODE = '" + txt_EmpCode10.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'", con)
                        j = cmd2.ExecuteScalar
                        'Data Not found then j=0
                        If j = 0 Then
                            'INSERT
                            If ENCASHED.Checked = True Then
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6) VALUES('" + txt_EmpCode10.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            Else
                                OP_str = "INSERT INTO OPBAL(EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6) VALUES('" + txt_EmpCode10.Text + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "')"
                            End If
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after Insert Log
                            Call Log_Update2(txt_EmpCode10.Text)
                            '
                        Else
                            If ENCASHED.Checked = True Then
                                OP_str = "update OPBAL set ENC_L1=(isnull(ENC_L1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),ENC_L2=(isnull(ENC_L2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),ENC_L3=(isnull(ENC_L3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),ENC_L4=(isnull(ENC_L4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),ENC_L5=(isnull(ENC_L5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),ENC_L6=(isnull(ENC_L6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode10.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            Else
                                OP_str = "update OPBAL set db_l1=(isnull(db_l1,'0')+'" + IIf(BL1.Text = "", "0", BL1.Text) + "'),db_l2=(isnull(db_l2,'0')+'" + IIf(BL2.Text = "", "0", BL2.Text) + "'),db_l3=(isnull(db_l3,'0')+'" + IIf(BL3.Text = "", "0", BL3.Text) + "'),db_l4=(isnull(db_l4,'0')+'" + IIf(BL4.Text = "", "0", BL4.Text) + "'),db_l5=(isnull(db_l5,'0')+'" + IIf(BL5.Text = "", "0", BL5.Text) + "'),db_l6=(isnull(db_l6,'0')+'" + IIf(BL6.Text = "", "0", BL6.Text) + "') where EMP_CODE = '" + txt_EmpCode10.Text + "' AND month='" + MONTH.SelectedItem.Value + "' and year='" + YEAR.SelectedItem.Text + "'"
                            End If
                            'before update Log
                            Call Log_before_Update(txt_EmpCode10.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                            cmd1 = New OleDbCommand(OP_str, con)
                            i += cmd1.ExecuteNonQuery
                            'after update Log
                            Call Log_after_Update(txt_EmpCode10.Text, MONTH.SelectedItem.Value, YEAR.SelectedItem.Text)
                            '
                        End If
                        If i > 0 Then txt_EmpCode10.Text = ""
                    End If
                End If
            End If
            If i > 0 Then
                Label1.Text = "Leave Debited Successfully..."
                Call Clear()
            Else
                Label1.Text = "Leave NOT Debited..."
                Call Clear()
            End If
            'MEHUL END
            cmd.Dispose()
            cmd1.Dispose()
            cmd2.Dispose()
            Dt.Clear()
            Dt.Dispose()
            con.Close()
            con.Dispose()
            Save.Enabled = True
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Clear()
        BL1.Text = ""
        BL2.Text = ""
        BL3.Text = ""
        BL4.Text = ""
        BL5.Text = ""
        BL6.Text = ""
    End Sub

    Protected Sub ld()
        'MEHUL START
        Dim LstItm As New ListItem
        Dim i As Integer = 0
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            LOC_NAME.Items.Add(" ")
            DEPT_NMFRM.Items.Add(" ")
            DSG_NMFRM.Items.Add(" ")
            CTG_NMFRM.Items.Add(" ")
            SEC_NMFRM.Items.Add(" ")
            GRD_NMFRM.Items.Add(" ")
            AREA_NMFRM.Items.Add(" ")
            SBU_NMFRM.Items.Add(" ")


            Dim ds1 As New DataSet
            Dim da1 As OleDbDataAdapter = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_NAME ASC", con)
            da1.Fill(ds1, "LOC_MST")
            c1 = ds1.Tables("LOC_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds1.Tables("LOC_MST").Rows(i)("LOC_NAME").ToString
                LstItm.Value = ds1.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString
                LOC_NAME.Items.Add(LstItm)
            Next
            ds1.Clear()
            ds1.Dispose()
            da1.Dispose()

            Dim ds2 As New DataSet
            Dim da2 As OleDbDataAdapter = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_NAME ASC", con)
            da2.Fill(ds2, "DSG_MST")
            c1 = ds2.Tables("DSG_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds2.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                LstItm.Value = ds2.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                DSG_NMFRM.Items.Add(LstItm)
            Next
            ds2.Clear()
            ds2.Dispose()
            da2.Dispose()

            Dim ds3 As New DataSet
            Dim da3 As OleDbDataAdapter = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_NAME ASC", con)
            da3.Fill(ds3, "DEPT_MST")
            c1 = ds3.Tables("DEPT_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds3.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                LstItm.Value = ds3.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                DEPT_NMFRM.Items.Add(LstItm)
            Next
            ds3.Clear()
            ds3.Dispose()
            da3.Dispose()

            Dim ds4 As New DataSet
            Dim da4 As OleDbDataAdapter = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_NAME ASC", con)
            da4.Fill(ds4, "CATAGORY_MST")
            c1 = ds4.Tables("CATAGORY_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds4.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                LstItm.Value = ds4.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                CTG_NMFRM.Items.Add(LstItm)
            Next
            ds4.Clear()
            ds4.Dispose()
            da4.Dispose()

            Dim ds5 As New DataSet
            Dim da5 As OleDbDataAdapter = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_NAME ASC", con)
            da5.Fill(ds5, "SECT_MST")
            c1 = ds5.Tables("SECT_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds5.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                LstItm.Value = ds5.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                SEC_NMFRM.Items.Add(LstItm)
            Next
            ds5.Clear()
            ds5.Dispose()
            da5.Dispose()

            Dim ds6 As New DataSet
            Dim da6 As OleDbDataAdapter = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_NAME ASC", con)
            da6.Fill(ds6, "GRD_MST")
            c1 = ds6.Tables("GRD_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds6.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                LstItm.Value = ds6.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                GRD_NMFRM.Items.Add(LstItm)
            Next
            ds6.Clear()
            ds6.Dispose()
            da6.Dispose()

            Dim ds7 As New DataSet
            Dim da7 As OleDbDataAdapter = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_NAME ASC", con)
            da7.Fill(ds7, "AREA_MST")
            c1 = ds7.Tables("AREA_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds7.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                LstItm.Value = ds7.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                AREA_NMFRM.Items.Add(LstItm)
            Next
            ds7.Clear()
            ds7.Dispose()
            da7.Dispose()

            Dim ds8 As New DataSet
            Dim da8 As OleDbDataAdapter = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_NAME ASC", con)
            da8.Fill(ds8, "SBU_MST")
            c1 = ds8.Tables("SBU_MST").Rows.Count
            For i = 0 To c1 - 1
                LstItm = New ListItem
                LstItm.Text = ds8.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                LstItm.Value = ds8.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                SBU_NMFRM.Items.Add(LstItm)
            Next
            ds8.Clear()
            ds8.Dispose()
            da8.Dispose()


            con.Close()
            con.Dispose()
            'END MEHUL
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub blank()
        LOC_NAME.Items.Clear()
        DEPT_NMFRM.Items.Clear()
        DEPT_NMTO.Items.Clear()
        DSG_NMFRM.Items.Clear()
        DSG_NMTO.Items.Clear()
        CTG_NMFRM.Items.Clear()
        CTG_NMTO.Items.Clear()
        SEC_NMFRM.Items.Clear()
        SEC_NMTO.Items.Clear()
        GRD_NMFRM.Items.Clear()
        GRD_NMTO.Items.Clear()
        AREA_NMFRM.Items.Clear()
        AREA_NMTO.Items.Clear()
        SBU_NMFRM.Items.Clear()
        SBU_NMTO.Items.Clear()

    End Sub

    Protected Sub DEPT_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DEPT_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            DEPT_NMTO.Items.Clear()
            If DEPT_NMFRM.SelectedItem.Text = " " Then
                DEPT_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST where DEPT_CODE between'" + DEPT_NMFRM.SelectedItem.Value + "' and 'select DEPT_CODE from DEPT_MST order by DEPT_NAME asc' order by DEPT_NAME desc", con)
                da.Fill(ds, "DEPT_MST")
                c1 = ds.Tables("DEPT_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                    LstItm.Value = ds.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                    DEPT_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub DSG_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DSG_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            DSG_NMTO.Items.Clear()
            If DSG_NMFRM.SelectedItem.Text = " " Then
                DSG_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST where DSG_CODE between '" + DSG_NMFRM.SelectedItem.Value + "' and 'select DSG_CODE from DSG_MST order by DSG_NAME asc' order by DSG_NAME desc", con)
                da.Fill(ds, "DSG_MST")
                c1 = ds.Tables("DSG_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                    LstItm.Value = ds.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                    DSG_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub CTG_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CTG_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            CTG_NMTO.Items.Clear()
            If CTG_NMFRM.SelectedItem.Text = " " Then
                CTG_NMTO.Items.Clear()
            Else
                Dim s As String = CTG_NMFRM.SelectedItem.Text
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST where CTG_CODE between '" + CTG_NMFRM.SelectedItem.Value + "' and 'select CTG_CODE from CATAGORY_MST order by CTG_NAME asc' order by CTG_NAME desc", con)
                da.Fill(ds, "CATAGORY_MST")
                c1 = ds.Tables("CATAGORY_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                    LstItm.Value = ds.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                    CTG_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub SEC_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SEC_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            SEC_NMTO.Items.Clear()
            If SEC_NMFRM.SelectedItem.Text = " " Then
                SEC_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST where SECT_CODE between '" + SEC_NMFRM.SelectedItem.Value + "' and 'select SECT_CODE from SECT_MST order by SECT_NAME asc' order by SECT_NAME desc", con)
                da.Fill(ds, "SECT_MST")
                c1 = ds.Tables("SECT_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                    LstItm.Value = ds.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                    SEC_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub GRD_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GRD_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            GRD_NMTO.Items.Clear()
            If GRD_NMFRM.SelectedItem.Text = " " Then
                GRD_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST where GRD_CODE between'" + GRD_NMFRM.SelectedItem.Value + "' and 'select GRD_CODE from GRD_MST order by GRD_NAME asc' order by GRD_NAME desc", con)
                da.Fill(ds, "GRD_MST")
                c1 = ds.Tables("GRD_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                    LstItm.Value = ds.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                    GRD_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub AREA_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles AREA_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            AREA_NMTO.Items.Clear()
            If AREA_NMFRM.SelectedItem.Text = " " Then
                AREA_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST where AREA_CODE between '" + AREA_NMFRM.SelectedItem.Value + "' and (select top 1 AREA_CODE from AREA_MST order by AREA_CODE DESC) order by AREA_CODE desc", con)
                da.Fill(ds, "AREA_MST")
                c1 = ds.Tables("AREA_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                    LstItm.Value = ds.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                    AREA_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub SBU_NMFRM_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SBU_NMFRM.SelectedIndexChanged
        Dim LstItm As New ListItem
        Try
            SBU_NMTO.Items.Clear()
            If SBU_NMFRM.SelectedItem.Text = " " Then
                SBU_NMTO.Items.Clear()
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST where SBU_CODE between '" + SBU_NMFRM.SelectedItem.Value + "' and (select top 1 SBU_CODE from SBU_MST order by SBU_CODE DESC) order by SBU_CODE desc", con)
                da.Fill(ds, "SBU_MST")
                c1 = ds.Tables("SBU_MST").Rows.Count
                Dim i As Integer = 0
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                    LstItm.Value = ds.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                    SBU_NMTO.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()
                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GV.PageIndexChanging
        'MEHUL START
        Label1.Text = ""
        GV.PageIndex = e.NewPageIndex
        Call GV_Fill()
        'MEHUL END
    End Sub

    Protected Sub COMP_CODE_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COMP_CODE.SelectedIndexChanged
        Call Leave_Balance()
    End Sub

    Private Sub Log_before_Update(ByVal str As String, ByVal str2 As String, ByVal str3 As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            'For Log purpose
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and month='" + str2.ToString + "' and year='" + str3.ToString + "'"
            Da_Log = New OleDbDataAdapter(Log_query, con)
            Da_Log.Fill(Ds_Log)
            Log_query = ""
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("OLDVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_after_Update(ByVal str As String, ByVal str2 As String, ByVal str3 As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            Session("KEYFIELD") = Session("listqry").ToString
            'For Log purpose
            Log_query = "select " + Session("listqry").ToString + " from " + Session("teb") + " where EMP_CODE='" + str.ToString + "' and month='" + str2.ToString + "' and year='" + str3.ToString + "'"
            Da_Log = New OleDbDataAdapter(Log_query, con)
            Da_Log.Fill(Ds_Log)
            Log_query = ""
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("NEWVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
            Call Log_Update()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_Update()
        Try
            Dim l As Integer = 0
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString

            Dim Ary_O As Array
            Dim Ary_K As Array = Session("KEYFIELD").split(","c)
            Dim Final_O As String = ""
            Dim Final_N As String = ""
            Dim Final_K As String = ""
            Dim Ary_len = Ary_K.Length
            Session("LOGACTION") = "edit"
            Dim Ary_N As Array
            Ary_N = Session("NEWVALUE").split(","c)
            Ary_O = Session("OLDVALUE").split(","c)
            For l = 0 To Ary_len - 1
                If Ary_O(l) <> Ary_N(l) Or UCase(Ary_K(l)) = Session("prkey").ToString.ToUpper Or UCase(Ary_K(l)) = "PUNCHDATE" Then
                    Final_O = Final_O + Ary_O(l) + ","
                    Final_K = Final_K + Ary_K(l) + ","
                    Final_N = Final_N + Ary_N(l) + ","
                End If
            Next
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_Update2(ByVal str As String)
        Try
            Dim l As Integer = 0
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString
            Dim Final_O As String = ""
            Dim Final_N As String = ""
            Dim Final_K As String = ""
            Session("LOGACTION") = "edit"
            If ENCASHED.Checked = True Then
                Final_K = "EMP_CODE,MONTH,YEAR,ENC_L1,ENC_L2,ENC_L3,ENC_L4,ENC_L5,ENC_L6"
            Else
                Final_K = "EMP_CODE,MONTH,YEAR,DB_L1,DB_L2,DB_L3,DB_L4,DB_L5,DB_L6"
            End If
            Final_N = "'" + str.ToString + "','" + MONTH.SelectedItem.Value + "','" + YEAR.SelectedItem.Text + "','" + IIf(BL1.Text = "", "0", BL1.Text) + "','" + IIf(BL2.Text = "", "0", BL2.Text) + "','" + IIf(BL3.Text = "", "0", BL3.Text) + "','" + IIf(BL4.Text = "", "0", BL4.Text) + "','" + IIf(BL5.Text = "", "0", BL5.Text) + "','" + IIf(BL6.Text = "", "0", BL6.Text) + "'"
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_before_Update(ByVal str As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            'For Log purpose
            Da_Log = New OleDbDataAdapter("select emp_code,bl1,bl2,bl3,bl4,bl5,bl6 from EMP_MST where EMP_CODE='" + str.ToString + "'", con)
            Da_Log.Fill(Ds_Log)
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("OLDVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_after_Update(ByVal str As String)
        Try
            'For Log purpose
            Dim Ds_Log As New DataSet
            Dim Da_Log As New OleDbDataAdapter
            Dim Log_query As String = ""
            Dim T_Cnt, R_Cnt As Integer
            Dim tmp_str As String = ""
            Dim tmp_v As String = ""
            Session("KEYFIELD") = "emp_code,bl1,bl2,bl3,bl4,bl5,bl6"
            'For Log purpose
            Da_Log = New OleDbDataAdapter("select emp_code,bl1,bl2,bl3,bl4,bl5,bl6 from EMP_MST where EMP_CODE='" + str.ToString + "'", con)
            Da_Log.Fill(Ds_Log)
            T_Cnt = Ds_Log.Tables(0).Columns.Count
            If T_Cnt > 0 Then
                For R_Cnt = 0 To T_Cnt - 1
                    Log_query = Log_query + Ds_Log.Tables(0).Rows(0)(R_Cnt).ToString + ","
                Next
            End If
            Session("NEWVALUE") = Log_query.ToString
            Ds_Log.Clear()
            Ds_Log.Dispose()
            Da_Log.Dispose()
            Call Log_Update3()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

    Private Sub Log_Update3()
        Try
            Dim l As Integer = 0
            Dim Cmd_Log As New OleDbCommand
            Dim logdate As Date = Now.Date
            Dim logtime As String = Now.ToShortTimeString
            Dim loguser As String = Session("uid").ToString
            Dim logform As String = Session("page").ToString

            Dim Ary_O As Array
            Dim Ary_K As Array = Session("KEYFIELD").split(","c)
            Dim Final_O As String = ""
            Dim Final_N As String = ""
            Dim Final_K As String = ""
            Dim Ary_len = Ary_K.Length
            Session("LOGACTION") = "edit"
            Dim Ary_N As Array
            Ary_N = Session("NEWVALUE").split(","c)
            Ary_O = Session("OLDVALUE").split(","c)
            For l = 0 To Ary_len - 1
                Final_O = Final_O + Ary_O(l) + ","
                Final_K = Final_K + Ary_K(l) + ","
                Final_N = Final_N + Ary_N(l) + ","
            Next
            Cmd_Log = New OleDbCommand("insert into user_log values('" + logdate.ToString("dd-MMM-yyyy") + "','" + logtime.ToString + "','" + loguser.ToString + "','" + logform.ToString + "','" + Session("LOGACTION").ToString + "','" + Final_K.ToString + "','" + Final_O.ToString + "','" + Final_N.ToString + "')", con)
            Cmd_Log.ExecuteNonQuery()
            Cmd_Log.Dispose()
        Catch ex As Exception
            'lbl_nf.Text = "Process Successfully Done, but LOG not Created..."
        End Try
    End Sub

End Class