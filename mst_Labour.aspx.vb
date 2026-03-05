Imports System.Data
Imports System.Data.OleDb

Partial Class mst_labour
    Inherits System.Web.UI.Page
    Dim conn As New Class1
    Dim con As OleDbConnection
    Dim ds, ds1, ds2, ds3, ds4, ds5, ds6, ds7, ds8 As New DataSet
    Dim da, da1, da2, da3, da4, da5, da6, da7, da8 As New OleDbDataAdapter

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim LstItm As New ListItem
        Dim c As Integer = 0
        Dim i As Integer = 0
        Try
            If Session("flg") = False Then
                Response.Redirect("login.aspx")
            Else
                Session("teb") = "EMP_MST"
                Session("listqry") = "EMP_CODE,EMP_NAME,SHORT_NAME,COMP_CODE,DEPT_CODE,CTG_CODE,SEC_CODE,GRD_CODE,DSG_CODE,LOC_CODE,BIRTH_DATE,JOIN_DATE,LEAVE_DATE,SHIFT_PAT_CODE,OFF1,GENDER,BLD_GROUP,VALID,EMP_TYPE,PHY_HAND,OFF2,BL1,BL2,BL3,BL4,BL5,BL6,SPOUSE_NAME,ADDRESS,NO_OF_CHILD,CHILD1_NAME,CHILD2_NAME,CHILD3_NAME,CHILD4_NAME,CHILD5_NAME,PHONE_NO,AUTO_OVERTIME"
                Session("prkey") = "EMP_CODE"
                Session("list") = "EMP_CODE,EMP_NAME,DEPT_CODE,SEC_CODE,GRD_CODE"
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

End Class
