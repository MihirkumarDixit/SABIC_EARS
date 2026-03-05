Imports System
Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Text
Imports System.Globalization

Partial Class mst_emp
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim D_T As New Class1
    Dim con As OleDbConnection

    Dim NEW_DATE As Date
    Dim ds, ds1, ds2, ds3, ds4, ds5, ds6, ds7, ds8, ds9, ds10, ds11, ds12 As New DataSet
    Dim da, da1, da2, da3, da4, da5, da6, da7, da8, da9, da10, da11, da12 As New OleDbDataAdapter

    Dim date_format As String
    Dim temp As Date

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        temp = DateTime.ParseExact("31/12/2199", "dd/MM/yyyy", CultureInfo.InvariantCulture)

        ' MsgBox(temp)
        'MsgBox(D_T.NEW_DATE_FORMAT(temp))
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'Image1.ImageUrl = "~/Emp_Image/" + CStr(EMP-_CODE.Text).ToString + ".jpg"
        'Response.Write("<script>alert('" + EMP_CODE.Text + "')</script>")

        'LEAVE_DATE.MinValidDate = Date.Now.AddDays(1)

        If BL1.Text.Length = 0 Then
            BL1.Text = 0
        End If
        If BL2.Text.Length = 0 Then
            BL2.Text = 0
        End If
        If BL3.Text.Length = 0 Then
            BL3.Text = 0
        End If
        If BL4.Text.Length = 0 Then
            BL4.Text = 0
        End If
        If BL5.Text.Length = 0 Then
            BL5.Text = 0
        End If
        If BL6.Text.Length = 0 Then
            BL6.Text = 0
        End If


        Dim LstItm As New ListItem
        Dim c As Integer = 0
        Dim i As Integer = 0
        Try
            ' BL1.Text = 0

            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "EMP_MST"
                'Session("listqry") = "EMP_CODE,EMP_NAME,SHORT_NAME,COMP_CODE,DEPT_CODE,CTG_CODE,SEC_CODE,GRD_CODE,DSG_CODE,LOC_CODE,BIRTH_DATE,JOIN_DATE,LEAVE_DATE,SHIFT_PAT_CODE,OFF1,GENDER,BLD_GROUP,VALID,EMP_TYPE,PHY_HAND,OFF2,BL1,BL2,BL3,BL4,BL5,BL6,SPOUSE_NAME,ADDRESS,NO_OF_CHILD,CHILD1_NAME,CHILD2_NAME,CHILD3_NAME,CHILD4_NAME,CHILD5_NAME,PHONE_NO,AUTO_OVERTIME,AREA_CODE,SBU_CODE,SSOID,PAN_NO,PF_NO,EMAIL_ID,OFFICER1,OFFICER2,OFFICER1_EMAIL,OFFICER2_EMAIL"

                Session("listqry") = "EMP_CODE,EMP_NAME,SHORT_NAME,COMP_CODE,DEPT_CODE,CTG_CODE,SEC_CODE,GRD_CODE,DSG_CODE,LOC_CODE,BIRTH_DATE,JOIN_DATE,LEAVE_DATE,SHIFT_PAT_CODE,OFF1,GENDER,BLD_GROUP,VALID,EMP_TYPE,PHY_HAND,OFF2,BL1,BL2,BL3,BL4,BL5,BL6,SPOUSE_NAME,ADDRESS,PHONE_NO,AUTO_OVERTIME,AREA_CODE,SBU_CODE,SSOID,PAN_NO,PF_NO,EMAIL_ID,OFFICER1,OFFICER2,OFFICER1_EMAIL,OFFICER2_EMAIL"
                Session("prkey") = "EMP_CODE"
                Session("list") = "EMP_CODE,SSOID,EMP_NAME,DEPT_CODE,GRD_CODE"
                Session("page") = "mst_emp.aspx"
            End If
            If Not IsPostBack Then
                MultiView1.SetActiveView(View1)
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                'clear ListBox
                COMP_CODE.Items.Clear()
                SEC_CODE.Items.Clear()
                GRD_CODE.Items.Clear()
                LOC_CODE.Items.Clear()
                DEPT_CODE.Items.Clear()
                CTG_CODE.Items.Clear()
                DSG_CODE.Items.Clear()
                SHIFT_PAT_CODE.Items.Clear()
                AREA_CODE.Items.Clear()
                SBU_CODE.Items.Clear()
                OFFICER1.Items.Clear()
                OFFICER2.Items.Clear()

                OFFICER1.Items.Add("")
                OFFICER2.Items.Add("")

                da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST order by COMP_CODE ASC", con)
                da.Fill(ds, "COMP_MST")
                c = ds.Tables(0).Rows.Count
                For i = 0 To c - 1
                    LstItm = New ListItem
                    LstItm.Text = ds.Tables(0).Rows(i)("COMP_NAME").ToString
                    LstItm.Value = ds.Tables(0).Rows(i)("COMP_CODE").ToString
                    COMP_CODE.Items.Add(LstItm)
                Next
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                Dim c1 As Integer = 0
                da1 = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_CODE ASC", con)
                da1.Fill(ds1, "SECT_MST")
                c1 = ds1.Tables(0).Rows.Count
                For i = 0 To c1 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds1.Tables(0).Rows(i)("SECT_NAME").ToString
                    LstItm.Value = ds1.Tables(0).Rows(i)("SECT_CODE").ToString
                    SEC_CODE.Items.Add(LstItm)
                Next
                ds1.Clear()
                ds1.Dispose()
                da1.Dispose()

                Dim c2 As Integer = 0
                da2 = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_CODE ASC", con)
                da2.Fill(ds2, "GRD_MST")
                c2 = ds2.Tables(0).Rows.Count
                For i = 0 To c2 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds2.Tables(0).Rows(i)("GRD_NAME").ToString
                    LstItm.Value = ds2.Tables(0).Rows(i)("GRD_CODE").ToString
                    GRD_CODE.Items.Add(LstItm)
                Next
                ds2.Clear()
                ds2.Dispose()
                da2.Dispose()

                Dim c3 As Integer = 0
                da3 = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_CODE ASC", con)
                da3.Fill(ds3, "LOC_MST")
                c3 = ds3.Tables(0).Rows.Count
                For i = 0 To c3 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds3.Tables(0).Rows(i)("LOC_NAME").ToString
                    LstItm.Value = ds3.Tables(0).Rows(i)("LOC_CODE").ToString
                    LOC_CODE.Items.Add(LstItm)
                Next
                ds3.Clear()
                ds3.Dispose()
                da3.Dispose()

                Dim c4 As Integer = 0
                da4 = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_CODE ASC", con)
                da4.Fill(ds4, "DEPT_MST")
                c4 = ds4.Tables(0).Rows.Count
                For i = 0 To c4 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds4.Tables(0).Rows(i)("DEPT_NAME").ToString
                    LstItm.Value = ds4.Tables(0).Rows(i)("DEPT_CODE").ToString
                    DEPT_CODE.Items.Add(LstItm)
                Next
                ds4.Clear()
                ds4.Dispose()
                da4.Dispose()

                Dim c5 As Integer = 0
                da5 = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_CODE ASC", con)
                da5.Fill(ds5, "CATAGORY_MST")
                c5 = ds5.Tables(0).Rows.Count
                For i = 0 To c5 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds5.Tables(0).Rows(i)("CTG_NAME").ToString
                    LstItm.Value = ds5.Tables(0).Rows(i)("CTG_CODE").ToString
                    CTG_CODE.Items.Add(LstItm)
                Next
                ds5.Clear()
                ds5.Dispose()
                da5.Dispose()

                Dim c6 As Integer = 0
                da6 = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_CODE ASC", con)
                da6.Fill(ds6, "DSG_MST")
                c6 = ds6.Tables(0).Rows.Count
                For i = 0 To c6 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds6.Tables(0).Rows(i)("DSG_NAME").ToString
                    LstItm.Value = ds6.Tables(0).Rows(i)("DSG_CODE").ToString
                    DSG_CODE.Items.Add(LstItm)
                Next
                ds6.Clear()
                ds6.Dispose()
                da6.Dispose()

                Dim c7 As Integer = 0
                da7 = New OleDbDataAdapter("select SHIFT_PAT_CODE,SHIFT_PAT_NAME from SHIFT_PAT_MST order by SHIFT_PAT_CODE ASC", con)
                da7.Fill(ds7, "SHIFT_PAT_MST")
                c7 = ds7.Tables(0).Rows.Count
                For i = 0 To c7 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds7.Tables(0).Rows(i)("SHIFT_PAT_CODE").ToString
                    LstItm.Value = ds7.Tables(0).Rows(i)("SHIFT_PAT_CODE").ToString
                    SHIFT_PAT_CODE.Items.Add(LstItm)
                Next
                ds7.Clear()
                ds7.Dispose()
                da7.Dispose()

                Dim c8 As Integer = 0
                da8 = New OleDbDataAdapter("select comp_code,lb1,lb2,lb3,lb4,lb5,lb6 from comp_mst where comp_code='" + COMP_CODE.SelectedValue + "' order by comp_code ASC", con)
                da8.Fill(ds8, "COMP_MST")
                c8 = ds8.Tables(0).Rows.Count
                For i = 0 To c8 - 1
                    lbl_BL1.Text = IIf(ds8.Tables(0).Rows(i)("lb1").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb1").ToString)
                    lbl_BL2.Text = IIf(ds8.Tables(0).Rows(i)("lb2").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb2").ToString)
                    lbl_BL3.Text = IIf(ds8.Tables(0).Rows(i)("lb3").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb3").ToString)
                    lbl_BL4.Text = IIf(ds8.Tables(0).Rows(i)("lb4").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb4").ToString)
                    lbl_BL5.Text = IIf(ds8.Tables(0).Rows(i)("lb5").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb5").ToString)
                    lbl_BL6.Text = IIf(ds8.Tables(0).Rows(i)("lb6").ToString = "", " -- ", ds8.Tables(0).Rows(i)("lb6").ToString)
                Next
                ds8.Clear()
                ds8.Dispose()
                da8.Dispose()

                Dim c9 As Integer = 0
                da9 = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_CODE ASC", con)
                da9.Fill(ds9, "SHIFT_PAT_MST")
                c9 = ds9.Tables(0).Rows.Count
                For i = 0 To c9 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds9.Tables(0).Rows(i)("AREA_NAME").ToString
                    LstItm.Value = ds9.Tables(0).Rows(i)("AREA_CODE").ToString
                    AREA_CODE.Items.Add(LstItm)
                Next
                ds9.Clear()
                ds9.Dispose()
                da9.Dispose()

                Dim c10 As Integer = 0
                da10 = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_CODE ASC", con)
                da10.Fill(ds10, "SBU_MST")
                c10 = ds10.Tables(0).Rows.Count
                For i = 0 To c10 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds10.Tables(0).Rows(i)("SBU_NAME").ToString
                    LstItm.Value = ds10.Tables(0).Rows(i)("SBU_CODE").ToString
                    SBU_CODE.Items.Add(LstItm)
                Next
                ds10.Clear()
                ds10.Dispose()
                da10.Dispose()

                Dim c11 As Integer = 0
                da11 = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST WHERE EMP_CODE <> '" + EMP_CODE.Text + "' order by EMP_CODE ASC", con)
                da11.Fill(ds11, "EMP_MST")
                c11 = ds11.Tables(0).Rows.Count
                For i = 0 To c11 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds11.Tables(0).Rows(i)("EMP_NAME").ToString
                    LstItm.Value = ds11.Tables(0).Rows(i)("EMP_CODE").ToString
                    OFFICER1.Items.Add(LstItm)

                Next
                ds11.Clear()
                ds11.Dispose()
                da11.Dispose()

                Dim c12 As Integer = 0
                da12 = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST WHERE EMP_CODE <> '" + EMP_CODE.Text + "' order by EMP_CODE ASC", con)
                da12.Fill(ds12, "EMP_MST")
                c12 = ds12.Tables(0).Rows.Count
                For i = 0 To c12 - 1
                    LstItm = New ListItem
                    LstItm.Text = ds12.Tables(0).Rows(i)("EMP_NAME").ToString
                    LstItm.Value = ds12.Tables(0).Rows(i)("EMP_CODE").ToString
                    OFFICER2.Items.Add(LstItm)
                Next
                ds12.Clear()
                ds12.Dispose()
                da12.Dispose()


                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try

    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        'MEHUL
        If Menu1.Items(0).Selected = True Then
            MultiView1.SetActiveView(View1)
            btnctrl.Visible = True
        ElseIf Menu1.Items(1).Selected = True Then
            MultiView1.SetActiveView(View2)
            btnctrl.Visible = False
        End If
    End Sub

    Private Sub btnctrl_AfterAdd() Handles btnctrl.AfterAdd
        LEAVE_DATE.Visible = False
    End Sub

    Private Sub btnctrl_BeforeSave() Handles btnctrl.BeforeSave
        If EMP_CODE.Text.Length = 0 Or EMP_NAME.Text.Length = 0 Then
            Response.Write("<script>alert('Enter Proper Value')</script>")
            btnctrl.B4_SAVE_STATE = False
        End If
        Try
            If L_Date.Checked = False Then
                'LEAVE_DATE.SelectedDate = JOIN_DATE.SelectedDate.Date.AddYears(100).ToString
                'LEAVE_DATE.SelectedDate = CDate("12/31/2199").ToString("M/d/yyyy")
                LEAVE_DATE.SelectedDate = D_T.NEW_DATE_FORMAT(temp)

            End If

            ' Response.Write("<script>alert('Leave Date : " + LEAVE_DATE.SelectedDate + "')</script>")

        Catch ex As Exception

        End Try

    End Sub

    Private Sub L_Date_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles L_Date.CheckedChanged
        If L_Date.Checked = True Then
            LEAVE_DATE.Visible = True
            LEAVE_DATE.Enabled = True
        Else
            LEAVE_DATE.Enabled = False
            LEAVE_DATE.Visible = False
            'Dim cmd As New System.Data.OleDb.OleDbCommand("UPDATE EMP_MST SET LEAVE_DATE=NULL WHERE EMP_CODE='" + EMP_CODE.Text + "'", con)
            'cmd.ExecuteNonQuery()
            'cmd.Dispose()

        End If
    End Sub

    Private Sub btnctrl_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnctrl.Load
        Try
            '---------------------------
            Try
                Dim LstItm As New ListItem
                Dim c As Integer = 0
                Dim i As Integer = 0
                Dim c11 As Integer = 0

                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                'da11 = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST WHERE EMP_CODE <> '" + EMP_CODE.Text + "' order by EMP_CODE ASC", con)
                'da11.Fill(ds11, "EMP_MST")
                'c11 = ds11.Tables(0).Rows.Count
                'For i = 0 To c11 - 1
                '    LstItm = New ListItem
                '    LstItm.Text = ds11.Tables(0).Rows(i)("EMP_NAME").ToString
                '    LstItm.Value = ds11.Tables(0).Rows(i)("EMP_CODE").ToString
                '    OFFICER1.Items.Add(LstItm)
                'Next
                'ds11.Clear()
                'ds11.Dispose()
                'da11.Dispose()

                'Dim c12 As Integer = 0
                'da12 = New OleDbDataAdapter("select EMP_CODE,EMP_NAME from EMP_MST WHERE EMP_CODE <> '" + EMP_CODE.Text + "' order by EMP_CODE ASC", con)
                'da12.Fill(ds12, "EMP_MST")
                'c12 = ds12.Tables(0).Rows.Count
                'For i = 0 To c12 - 1
                '    LstItm = New ListItem
                '    LstItm.Text = ds12.Tables(0).Rows(i)("EMP_NAME").ToString
                '    LstItm.Value = ds12.Tables(0).Rows(i)("EMP_CODE").ToString
                '    OFFICER2.Items.Add(LstItm)
                'Next
                'ds12.Clear()
                'ds12.Dispose()
                'da12.Dispose()
            Catch ex As Exception

            End Try
            '-----------------------------

            EMP_PHOTO.ImageUrl = "~/Photo/" + CStr(EMP_CODE.Text).ToString + ".jpg"

            EMP_SIGN.ImageUrl = "~/Sign/" + CStr(EMP_CODE.Text).ToString + ".bmp"

            'Dim dt1 As Date = CDate("31/12/2199").ToString("dd/MM/yyyy")

            If D_T.NEW_DATE_FORMAT(LEAVE_DATE.SelectedDate) = D_T.NEW_DATE_FORMAT(temp) Then
                LEAVE_DATE.Visible = False
            Else
                LEAVE_DATE.Visible = True
            End If


        Catch ex As Exception
            Response.Write("<script>alert('Error in PHOTO or SIGN :  " + ex.Message + "')</script>")
        End Try
    End Sub

    
End Class
