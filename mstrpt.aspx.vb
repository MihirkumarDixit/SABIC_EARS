Imports System.Data.OleDb
Imports System.Data

Partial Class mstrpt
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As OleDbCommand
    Dim LstItem As ListItem

    Protected Sub sel_mst_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sel_mst.SelectedIndexChanged
        Try
            Dim i As Integer = 0
            frm_ddl.Items.Clear()
            to_ddl.Items.Clear()
            frm_ddl.Items.Add(" ")
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()

            If sel_mst.SelectedItem.Text = "" Then
                frm_ddl.Items.Clear()
                to_ddl.Items.Clear()
            ElseIf sel_mst.SelectedItem.Text = "Section" Then
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST order by SECT_CODE", con)
                da.Fill(ds, "SECT_MST")
                Dim c1 As Integer = ds.Tables("SECT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                    LstItem.Value = ds.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Designation" Then
                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST order by DSG_CODE", con)
                da.Fill(ds, "DSG_MST")
                Dim c1 As Integer = ds.Tables("DSG_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                    LstItem.Value = ds.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Department" Then
                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST order by DEPT_CODE", con)
                da.Fill(ds, "DEPT_MST")
                Dim c1 As Integer = ds.Tables("DEPT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                    LstItem.Value = ds.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Grade" Then
                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST order by GRD_CODE", con)
                da.Fill(ds, "GRD_MST")
                Dim c1 As Integer = ds.Tables("GRD_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                    LstItem.Value = ds.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Leave" Then
                da = New OleDbDataAdapter("select LEAVE_CODE,LEAVE_NAME from LEAVE_MST order by LEAVE_CODE", con)
                da.Fill(ds, "LEAVE_MST")
                Dim c1 As Integer = ds.Tables("LEAVE_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("LEAVE_MST").Rows(i)("LEAVE_NAME").ToString
                    LstItem.Value = ds.Tables("LEAVE_MST").Rows(i)("LEAVE_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Location" Then
                da = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST order by LOC_CODE", con)
                da.Fill(ds, "LOC_MST")
                Dim c1 As Integer = ds.Tables("LOC_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("LOC_MST").Rows(i)("LOC_NAME").ToString
                    LstItem.Value = ds.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Reader Location" Then
                da = New OleDbDataAdapter("select RDRLOC_CODE,RDRLOC_NAME from RDRLOC_MST order by RDRLOC_CODE", con)
                da.Fill(ds, "RDRLOC_MST")
                Dim c1 As Integer = ds.Tables("RDRLOC_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("RDRLOC_MST").Rows(i)("RDRLOC_NAME").ToString
                    LstItem.Value = ds.Tables("RDRLOC_MST").Rows(i)("RDRLOC_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Shift" Then
                da = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME from SHIFT_MST order by SHIFT_CODE", con)
                da.Fill(ds, "SHIFT_MST")
                Dim c1 As Integer = ds.Tables("SHIFT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_NAME").ToString
                    LstItem.Value = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Shift Pattern" Then
                da = New OleDbDataAdapter("select SHIFT_PAT_CODE,SHIFT_PAT_NAME from SHIFT_PAT_MST order by SHIFT_PAT_CODE", con)
                da.Fill(ds, "SHIFT_PAT_MST")
                Dim c1 As Integer = ds.Tables("SHIFT_PAT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SHIFT_PAT_MST").Rows(i)("SHIFT_PAT_NAME").ToString
                    LstItem.Value = ds.Tables("SHIFT_PAT_MST").Rows(i)("SHIFT_PAT_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Holiday" Then
                da = New OleDbDataAdapter("select HOLI_NAME from HOLIDAY_MST order by HOLI_NAME", con)
                da.Fill(ds, "HOLIDAY_MST")
                Dim c1 As Integer = ds.Tables("HOLIDAY_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("HOLIDAY_MST").Rows(i)("HOLI_NAME").ToString
                    LstItem.Value = ds.Tables("HOLIDAY_MST").Rows(i)("HOLI_NAME").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Company" Then
                da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST order by COMP_CODE", con)
                da.Fill(ds, "COMP_MST")
                Dim c1 As Integer = ds.Tables("COMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("COMP_MST").Rows(i)("COMP_NAME").ToString
                    LstItem.Value = ds.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Employee" Then
                da = New OleDbDataAdapter("select EMP_CODE from EMP_MST order by EMP_CODE", con)
                da.Fill(ds, "EMP_MST")
                Dim c1 As Integer = ds.Tables("EMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    LstItem.Value = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Category" Then
                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST order by CTG_CODE", con)
                da.Fill(ds, "CATAGORY_MST")
                Dim c1 As Integer = ds.Tables("CATAGORY_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                    LstItem.Value = ds.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Area" Then
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST order by AREA_CODE", con)
                da.Fill(ds, "AREA_MST")
                Dim c1 As Integer = ds.Tables("AREA_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                    LstItem.Value = ds.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "SBU" Then
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST order by SBU_CODE", con)
                da.Fill(ds, "SBU_MST")
                Dim c1 As Integer = ds.Tables("SBU_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                    LstItem.Value = ds.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                    frm_ddl.Items.Add(LstItem)
                Next

            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub gen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles gen.Click
        Try
            'MEHUL
            If frm_ddl.SelectedItem.Text = " " Or frm_ddl.SelectedItem.Text.Length = 0 Then
                Response.Write("<script>alert('Select From')</script>")
                Exit Sub
            ElseIf to_ddl.SelectedItem.Text = " " Or to_ddl.SelectedItem.Text.Length = 0 Then
                Response.Write("<script>alert('Select To')</script>")
                Exit Sub
            End If
            Session("frm") = frm_ddl.SelectedItem.Value
            Session("to") = to_ddl.SelectedItem.Value

            If sel_mst.SelectedItem.Text = "Section" Then
                Session("page") = "mst_sect_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Category" Then
                Session("page") = "mst_ctg_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Designation" Then
                Session("page") = "mst_dsg_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Employee" Then
                Session("page") = "mst_emp_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Company" Then
                Session("page") = "mst_company_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Location" Then
                Session("page") = "mst_loc_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Reader Location" Then
                Session("page") = "mst_redloc_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Shift" Then
                Session("page") = "mst_shift_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Shift Pattern" Then
                Session("page") = "mst_shiftpat_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Holiday" Then
                Session("page") = "mst_holiday_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Department" Then
                Session("page") = "mst_dept_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Grade" Then
                Session("page") = "mst_grade_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Leave" Then
                Session("page") = "mst_leave_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "Area" Then
                Session("page") = "mst_area_rpt.aspx"
            ElseIf sel_mst.SelectedItem.Text = "SBU" Then
                Session("page") = "mst_sbu_rpt.aspx"
            Else
                Response.Write("<script>alert('Select Option for Master')</script>")
                Exit Sub
            End If
            Dim prop As String = "directories=no,  location=no, menubar=no, scrollbars=yes, resizable=yes, addressbar=no, status=yes, toolbar=no, channelmode=yes"
            Response.Write("<script>window.open('rpt_mst.aspx','_blank','" + prop + "');</script>")
            'MEHUL END
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub frm_ddl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles frm_ddl.SelectedIndexChanged
        Try
            Dim i As Integer = 0
            to_ddl.Items.Clear()
            con = conn.RET_CONN()
              If con.State = ConnectionState.Closed Then con.Open()
            If sel_mst.SelectedItem.Text = "" Then
                to_ddl.Items.Clear()
            ElseIf sel_mst.SelectedItem.Text = "Section" Then
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST where SECT_CODE between '" + frm_ddl.SelectedItem.Value + "' and 'select SECT_CODE from SECT_MST order by SECT_CODE asc' order by SECT_CODE desc", con)
                da.Fill(ds, "SECT_MST")
                Dim c1 As Integer = ds.Tables("SECT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SECT_MST").Rows(i)("SECT_NAME").ToString
                    LstItem.Value = ds.Tables("SECT_MST").Rows(i)("SECT_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Category" Then
                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME from CATAGORY_MST where CTG_CODE between '" + frm_ddl.SelectedItem.Value + "' and (select top 1 CTG_CODE from CATAGORY_MST order by CTG_CODE DESC) order by CTG_CODE desc", con)
                da.Fill(ds, "CATAGORY_MST")
                Dim c1 As Integer = ds.Tables("CATAGORY_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("CATAGORY_MST").Rows(i)("CTG_NAME").ToString
                    LstItem.Value = ds.Tables("CATAGORY_MST").Rows(i)("CTG_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Designation" Then
                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME from DSG_MST where DSG_CODE between '" + frm_ddl.SelectedItem.Value + "' and (select top 1 DSG_CODE from DSG_MST order by DSG_CODE DESC) order by DSG_CODE desc", con)
                da.Fill(ds, "DSG_MST")
                Dim c1 As Integer = ds.Tables("DSG_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("DSG_MST").Rows(i)("DSG_NAME").ToString
                    LstItem.Value = ds.Tables("DSG_MST").Rows(i)("DSG_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Employee" Then
                da = New OleDbDataAdapter("select EMP_CODE from EMP_MST where EMP_CODE between'" + frm_ddl.SelectedItem.Text + "' and (select top 1 EMP_CODE from EMP_MST order by EMP_CODE DESC) order by EMP_CODE desc", con)
                da.Fill(ds, "EMP_MST")
                Dim c1 As Integer = ds.Tables("EMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    LstItem.Value = ds.Tables("EMP_MST").Rows(i)("EMP_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Company" Then
                da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST where COMP_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 COMP_CODE from COMP_MST order by COMP_CODE DESC) order by COMP_CODE desc", con)
                da.Fill(ds, "COMP_MST")
                Dim c1 As Integer = ds.Tables("COMP_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("COMP_MST").Rows(i)("COMP_NAME").ToString
                    LstItem.Value = ds.Tables("COMP_MST").Rows(i)("COMP_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Location" Then
                da = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST where LOC_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 LOC_CODE from LOC_MST order by LOC_CODE DESC) order by LOC_CODE desc", con)
                da.Fill(ds, "LOC_MST")
                Dim c1 As Integer = ds.Tables("LOC_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("LOC_MST").Rows(i)("LOC_NAME").ToString
                    LstItem.Value = ds.Tables("LOC_MST").Rows(i)("LOC_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Reader Location" Then
                da = New OleDbDataAdapter("select RDRLOC_CODE,RDRLOC_NAME from RDRLOC_MST where RDRLOC_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 RDRLOC_CODE from RDRLOC_MST order by RDRLOC_CODE DESC) order by RDRLOC_CODE desc", con)
                da.Fill(ds, "RDRLOC_MST")
                Dim c1 As Integer = ds.Tables("RDRLOC_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("RDRLOC_MST").Rows(i)("RDRLOC_NAME").ToString
                    LstItem.Value = ds.Tables("RDRLOC_MST").Rows(i)("RDRLOC_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Shift" Then
                da = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME,shift_start,shift_end,lunch_in,lunch_out from SHIFT_MST where SHIFT_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 SHIFT_CODE from SHIFT_MST order by SHIFT_CODE DESC) order by SHIFT_CODE desc", con)
                da.Fill(ds, "SHIFT_MST")
                Dim c1 As Integer = ds.Tables("SHIFT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_NAME").ToString
                    LstItem.Value = ds.Tables("SHIFT_MST").Rows(i)("SHIFT_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Shift Pattern" Then
                da = New OleDbDataAdapter("select SHIFT_PAT_CODE,SHIFT_PAT_NAME from SHIFT_PAT_MST where SHIFT_PAT_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 SHIFT_PAT_CODE from SHIFT_PAT_MST order by SHIFT_PAT_CODE DESC) order by SHIFT_PAT_CODE desc", con)
                da.Fill(ds, "SHIFT_PAT_MST")
                Dim c1 As Integer = ds.Tables("SHIFT_PAT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SHIFT_PAT_MST").Rows(i)("SHIFT_PAT_NAME").ToString
                    LstItem.Value = ds.Tables("SHIFT_PAT_MST").Rows(i)("SHIFT_PAT_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Holiday" Then
                da = New OleDbDataAdapter("select HOLI_NAME from HOLIDAY_MST where HOLI_NAME between'" + frm_ddl.SelectedItem.Text + "' and (select top 1 HOLI_CODE from HOLI_MST order by HOLI_CODE DESC) order by HOLI_NAME desc", con)
                da.Fill(ds, "HOLIDAY_MST")
                Dim c1 As Integer = ds.Tables("HOLIDAY_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("HOLIDAY_MST").Rows(i)("HOLI_NAME").ToString
                    LstItem.Value = ds.Tables("HOLIDAY_MST").Rows(i)("HOLI_NAME").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Department" Then
                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME from DEPT_MST where DEPT_CODE between'" + frm_ddl.SelectedItem.Value + "' and  (select top 1 DEPT_CODE from DEPT_MST order by DEPT_CODE DESC)  order by DEPT_CODE desc", con)
                da.Fill(ds, "DEPT_MST")
                Dim c1 As Integer = ds.Tables("DEPT_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("DEPT_MST").Rows(i)("DEPT_NAME").ToString
                    LstItem.Value = ds.Tables("DEPT_MST").Rows(i)("DEPT_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Grade" Then
                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME from GRD_MST where GRD_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 GRD_CODE from GRD_MST order by GRD_CODE DESC) order by GRD_CODE desc", con)
                da.Fill(ds, "GRD_MST")
                Dim c1 As Integer = ds.Tables("GRD_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("GRD_MST").Rows(i)("GRD_NAME").ToString
                    LstItem.Value = ds.Tables("GRD_MST").Rows(i)("GRD_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Leave" Then
                da = New OleDbDataAdapter("select LEAVE_CODE,LEAVE_NAME from LEAVE_MST where LEAVE_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 LEAVE_CODE from LEAVE_MST order by LEAVE_CODE DESC) order by LEAVE_CODE desc", con)
                da.Fill(ds, "LEAVE_MST")
                Dim c1 As Integer = ds.Tables("LEAVE_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("LEAVE_MST").Rows(i)("LEAVE_NAME").ToString
                    LstItem.Value = ds.Tables("LEAVE_MST").Rows(i)("LEAVE_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "Area" Then
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME from AREA_MST where AREA_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 AREA_CODE from AREA_MST order by AREA_CODE DESC) order by AREA_CODE desc", con)
                da.Fill(ds, "AREA_MST")
                Dim c1 As Integer = ds.Tables("AREA_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("AREA_MST").Rows(i)("AREA_NAME").ToString
                    LstItem.Value = ds.Tables("AREA_MST").Rows(i)("AREA_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            ElseIf sel_mst.SelectedItem.Text = "SBU" Then
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME from SBU_MST where SBU_CODE between'" + frm_ddl.SelectedItem.Value + "' and (select top 1 SBU_CODE from SBU_MST order by SBU_CODE DESC) order by SBU_CODE desc", con)
                da.Fill(ds, "SBU_MST")
                Dim c1 As Integer = ds.Tables("SBU_MST").Rows.Count
                For i = 0 To c1 - 1
                    LstItem = New ListItem
                    LstItem.Text = ds.Tables("SBU_MST").Rows(i)("SBU_NAME").ToString
                    LstItem.Value = ds.Tables("SBU_MST").Rows(i)("SBU_CODE").ToString
                    to_ddl.Items.Add(LstItem)
                Next

            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()
            con.Close()
            con.Dispose()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub exit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles exit1.Click
        Response.Redirect("Menu.aspx")
    End Sub

End Class