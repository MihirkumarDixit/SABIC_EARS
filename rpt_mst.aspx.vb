Imports System.Data.OleDb
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.CrystalReports
Imports System.Configuration.ConfigurationManager
Imports System.Web
'FOR REPORT THESE IS IMPORTED...

Partial Class rpt_mst
    Inherits System.Web.UI.Page
    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd As OleDbCommand
    Dim myReportDocument As New ReportDocument
    Dim headerAdd As String

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Try
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            'ALL MASTER REPORT ARE WORKING PROPERLY .... MEHUL ....
            If Session("page") = "mst_loc_rpt.aspx" Then
                'MEHUL DONE
                da = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST where LOC_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by LOC_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_loc_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_sect_rpt.aspx" Then
                da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST where SECT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SECT_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_sect_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_dept_rpt.aspx" Then
                'DONE MEHUL
                da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME,DEPT_DESC from DEPT_MST where DEPT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by DEPT_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_dept_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_dsg_rpt.aspx" Then
                da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME,DSG_DESC from DSG_MST where DSG_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by DSG_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_dsg_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_ctg_rpt.aspx" Then
                da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME,CTG_DESC from CATAGORY_MST where CTG_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by CTG_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_ctg_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_grade_rpt.aspx" Then
                'MEHUL DONE
                da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME,GRD_ABBR from GRD_MST where GRD_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by GRD_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_grade_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_leave_rpt.aspx" Then
                da = New OleDbDataAdapter("select LEAVE_CODE,LEAVE_NAME,LEAVE_MIN,LEAVE_MAX from LEAVE_MST where LEAVE_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by LEAVE_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_leave_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_redloc_rpt.aspx" Then
                da = New OleDbDataAdapter("select RDRLOC_CODE,RDRLOC_NAME from RDRLOC_MST where RDRLOC_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by RDRLOC_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_redloc_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_company_rpt.aspx" Then
                da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST where COMP_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by COMP_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_company_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_holiday_rpt.aspx" Then
                da = New OleDbDataAdapter("select HOLI_DATE,HOLI_NAME,RH from HOLIDAY_MST where HOLI_NAME between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by HOLI_DATE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_holiday_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_shift_rpt.aspx" Then
                da = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME,shift_start,shift_end,lunch_in,lunch_out from SHIFT_MST where SHIFT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SHIFT_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_shift_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_shiftpat_rpt.aspx" Then
                da = New OleDbDataAdapter("select SHIFT_PAT_CODE,SHIFT_PAT_NAME from SHIFT_PAT_MST where SHIFT_PAT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SHIFT_PAT_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_shiftpat_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If
            ElseIf Session("page") = "mst_emp_rpt.aspx" Then
                da = New OleDbDataAdapter("select emp_code,emp_name,dept_code,dsg_code,grd_code,sec_code,birth_date,join_date,shift_pat_code,bld_group,auto_overtime,valid,address,phone_no from EMP_MST where EMP_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by EMP_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_emp_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "mst_area_rpt.aspx" Then
                da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME,AREA_DESC from AREA_MST where AREA_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by AREA_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_area_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "mst_sbu_rpt.aspx" Then
                da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME,SBU_DESC from SBU_MST where SBU_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SBU_CODE", con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_sbu_mst.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If


            ElseIf Session("page") = "punchdata_rpt.aspx" Then
                'MEHUL DONE THIS...
                Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,e.dept_code,p.punchdate,P.PUNCHTIME,P.machineid from PUNCHDATA P,EMP_MST E where P.EMP_CODE=E.EMP_CODE AND " + Session("wr").ToString + " order by P.EMP_CODE,P.PUNCHDATE,E.DEPT_CODE"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_pdr.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "overtime_rpt.aspx" Then 'Daily Overtime
                'MEHUL DONE THIS...
                'Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.PUNCHDATE,P.SCHSHIFT,p.punch1,p.punch2,OverStay,P.OVERTIME from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code and (P.OVERTIME<>'' or P.OVERTIME IS NOT NULL)  AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

                Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.PUNCHDATE,P.SCHSHIFT, punch1 as 'In',case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end 'Out',OverStay,OverTime from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code and (P.OverStay<>'' or P.OverStay IS NOT NULL)  AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_overtime.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "latecome_rpt.aspx" Then
                'MEHUL DONE THIS...
                'Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.GRD_CODE,p.punchdate,P.SCHSHIFT,P.PUNCH1,P.LATECOME from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code AND (P.LATECOME<>'' or P.LATECOME IS NOT NULL) AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

                Dim qry As String = "select P.EMP_CODE as 'EmployeeCode',E.EMP_NAME as 'EmployeeName',p.PunchDate,P.SCHSHIFT as 'Shift',P.PUNCH1 as 'In',P.LateCome from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code AND (P.LATECOME<>'' or P.LATECOME IS NOT NULL) AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_latecome.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "earlygoing_rpt.aspx" Then
                'MEHUL DONE THIS...
                'Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.schshift,p.punchdate,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.earlyout,CASE p.half2auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END GatePass from punchrecord p,emp_mst e where e.emp_code=p.emp_code and earlyout is not null and " + Session("wr").ToString + " order by dept_code,emp_code,punchdate"

                Dim qry As String = "select e.emp_code,e.emp_name,p.schshift,p.punchdate,case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end 'Out',p.earlyout from punchrecord p,emp_mst e where e.emp_code=p.emp_code  and len(p.EARLYOUT)>1  and (P.earlyout<>'' or P.earlyout IS NOT NULL) and " + Session("wr").ToString + " order by emp_code,punchdate"

                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_earlyout.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("MenuItem").ToString = "All Punch Report" Then   'MIHIR

                Dim qry As String = "select p.emp_code as 'EmployeeCode',emp_name as 'EmployeeName',PunchDate,punch1,punch2,punch3,punch4,punch5,punch6 from punchrecord p,emp_mst e where e.emp_code=p.emp_code and " + Session("wr").ToString + " order by p.emp_code "
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "all_punch_report.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("MenuItem").ToString = "Total Men Working Hours" Then   'MIHIR

                Dim qry As String = "SELECT count(distinct P.emp_code)as  'Total Emp',CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(HRSWORKED as datetime))) as bigint)))/60) AS VARCHAR)+':'+CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(HRSWORKED as datetime))) as bigint)))%60)AS VARCHAR) AS 'TOTAL HOUR WORK' , CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(OVERTIMEAUTH as datetime))) as bigint)))/60) AS VARCHAR)+':'+CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(OVERTIMEAUTH as datetime))) as bigint)))%60)AS VARCHAR) AS 'TOTAL OT WORK' FROM PUNCHRECORD P , emp_mst e where (HRSWORKED is not NULL or HRSWORKED<>'') and  HRSWORKED <= '23:59' and (punch1 is not NULL or punch1<>'') and p.emp_code=e.emp_code AND " + Session("wr").ToString + " "
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()

                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "total_men_hours_working.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("MenuItem").ToString = "Leave Wise Report" Then   'MIHIR

                Dim qry As String = "select E.EMP_CODE,EMP_NAME,P.PUNCHDATE,P.LOC_CODE,P.DEPT_CODE,p.musthalf1 AS 'HALF1', p.musthalf2 AS 'HALF2' from punchrecord P , EMP_MST E  where P.EMP_CODE=E.EMP_CODE AND " + Session("wr").ToString + " "
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()

                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "LEAVE_WISE_REPORT.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("MenuItem").ToString = "Schedule Not Found" Then   'MIHIR

                Dim qry As String = "SELECT EMP_CODE as 'EmployeeCode', EMP_NAME as 'Name',(select dept_name from dept_mst where dept_code=E.DEPT_CODE ) as 'Department',SHIFT_PAT_CODE as 'ShiftPattern',JOIN_DATE ,LEAVE_DATE  FROM EMP_MST E " +
                " WHERE EMP_CODE NOT IN (SELECT DISTINCT M.EMP_CODE FROM MTHSUM M , PUNCHRECORD P  " +
                " WHERE(M.EMP_CODE = P.EMP_CODE) " +
                " AND MONTH(PUNCHDATE)=M.MONTH " +
                " AND YEAR(PUNCHDATE)=M.YEAR " + Session("wr_schedule").ToString + " )" +
                " AND " + Session("wr").ToString + ""
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()

                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "Schedule_Not_Found.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If


            ElseIf Session("page") = "dar_rpt.aspx" Then
                'MEHUL DONE THIS...
                If (Session("MenuItem").ToString = "Daily Attendance Summary Report") Then

                    Dim qry As String = "SELECT  e.emp_code,e.emp_name,d.dept_code,d.dept_name,p.punchdate,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.schshift,s.shift_start as SHIFT_intime, s.shift_end as SHIFT_outtime, p.sfthrsworked as work_dur, p.overtime as ot, p.hrsworked as total_dur,p.latecome,p.earlyout,case when ((musthalf1  = 'AB' AND	musthalf2  = 'PR') OR	(musthalf1  = 'PR'	 AND	musthalf2  = 'AB')) then '1/2 Present' when musthalf1='AB' AND musthalf2='AB' then 'Absent' when musthalf1='PR' AND	musthalf2='PR' then 'Present' when musthalf1='WO' AND musthalf2='WO' then 'WO' when musthalf1='PH' AND musthalf2='PH' then 'PH' when musthalf1='RH' AND musthalf2='RH' then 'RH' end status,CASE ISNULL(P.MUSTHALF1, 'AB') WHEN 'PR' THEN 0.5 ELSE 0 END + CASE ISNULL(P.MUSTHALF2, 'AB') WHEN 'PR' THEN 0.5 ELSE 0 END TOTPRESENT,CASE ISNULL(P.MUSTHALF1, 'AB') WHEN 'AB' THEN 0.5 ELSE 0 END + CASE ISNULL(P.MUSTHALF2, 'AB') WHEN 'AB' THEN 0.5 ELSE 0 	END TOTABSENT,CASE P.SCHSTATUS 	WHEN 'WO' THEN 1 ELSE 0 END TOTWOFF, DBO.TIMETOSEC(P.HRSWORKED, 'Y') AS TOTHRSWORKED FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE	 (e.emp_code  = p.emp_code)AND l.loc_code  = p.loc_code AND	d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY d.dept_code,e.emp_code,e.emp_name,p.punchdate"
                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "summ_DailyAttSumRpt.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If
                ElseIf (Session("MenuItem").ToString = "Monthly Attendance Summary Report") Then
                    'MEHUL DONE THIS...

                    Dim qry As String = "SELECT CAST(e.emp_code AS VARCHAR) + '   ' + CAST(e.emp_name AS VARCHAR) as Emp,p.punchdate,d.dept_name,case when musthalf1 = musthalf2 then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  <> musthalf2 then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) end status,M.NUMPRES AS P,M.NUMABS AS A,M.NUMWO AS WO,(NUML1 + NUML2 + NUML3 + NUML4 + NUML5 + NUML6 + NUML7 + NUML8 + NUML9 + NUML10 + NUML11 + NUML12) AS L,M.HRSWORKED AS H FROM emp_mst e,punchrecord p,dept_mst d, MTHSUM M WHERE (e.emp_code  = p.emp_code AND d.dept_code = p.dept_code) AND p.emp_code  = m.emp_code AND M.MONTH  = DATEPART(month,P.PUNCHDATE) and " + Session("wr").ToString + " GROUP BY d.dept_code,E.EMP_CODE,EMP_NAME,p.PUNCHDATE,p.musthalf1,p.musthalf2,M.NUMPRES,M.NUMABS,M.NUMWO,M.NUML1,M.NUML2,M.NUML3,M.NUML4,M.NUML5,M.NUML6,M.NUML7,M.NUML8,M.NUML9,M.NUML10,M.NUML11,M.NUML12,M.HRSWORKED,d.dept_name ORDER BY d.dept_code,d.dept_name,e.emp_code,p.punchdate "

                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "summ_monAttSumRpt.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If
                ElseIf (Session("MenuItem").ToString = "Monthly Status Report") Then

                    Dim qry As String = "SELECT CAST(e.emp_code AS VARCHAR) + '    ' + CAST(e.emp_name AS VARCHAR) as Emp,p.punchdate,d.dept_name,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.hrsworked,p.latecome,p.earlycome,p.earlyout,p.overtime,p.shift_code,case when ((musthalf1='AB' AND musthalf2='PR') OR (musthalf1='PR' AND	musthalf2='AB')) then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1='AB' AND	musthalf2='AB' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1='PR' AND musthalf2='PR' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1 is not null AND musthalf2 is not null then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when p.schstatus  is not null then p.schstatus end status,M.NUMPRES AS P,M.NUMABS AS A,M.NUMWO AS WO,(NUML1 + NUML2 + NUML3 + NUML4 + NUML5 + NUML6 + NUML7 + NUML8 + NUML9 + NUML10 + NUML11 + NUML12) AS L,M.HRSWORKED AS H,m.earlycome as early_by,m.latecome as late_by,m.earlyout as earlyDeparture FROM emp_mst e,punchrecord p,dept_mst d,MTHSUM M WHERE e.emp_code=p.emp_code AND d.dept_code=p.dept_code AND p.emp_code=m.emp_code AND M.MONTH=DATEPART(month, P.PUNCHDATE) and " + Session("wr").ToString + " GROUP BY d.dept_code,E.EMP_CODE,EMP_NAME,p.PUNCHDATE,p.musthalf1,p.musthalf2,M.NUMPRES,M.NUMABS,M.NUMWO,M.NUML1,M.NUML2,M.NUML3,M.NUML4,M.NUML5,M.NUML6,M.NUML7,M.NUML8,M.NUML9,M.NUML10,M.NUML11,M.NUML12,M.HRSWORKED,d.dept_name,p.punch1,p.punch2,p.punch3,p.punch4,p.punch5,p.punch6,p.hrsworked,p.latecome,p.earlycome,p.overtime,p.shift_code,m.earlycome,m.latecome,m.earlyout,p.earlyout,p.schstatus ORDER BY d.dept_code,d.dept_name,e.emp_code,p.punchdate"
                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "summ_monStatusRpt.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If
                ElseIf Session("MenuItem").ToString = "Daily Attendance Report" Then    'MIHIR

                    Dim qry As String = "SELECT e.emp_code,e.emp_name,d.dept_code,p.punchdate,p.punch1,case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end Punch2,p.schshift,s.shift_start as SHIFT_intime,s.shift_end as SHIFT_outtime,p.sfthrsworked as work_dur,p.overtime as ot,p.hrsworked as total_dur,p.latecome,p.earlyout,case when (half1auth  is null AND	half2auth  is not null) then '--' + '  ' + CAST(CASE half2auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) when (half1auth  is not null AND half2auth  is null) then CAST(CASE half1auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + '--'  when half1auth  is not null AND	half2auth  is not null then CAST(CASE half1auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + CAST(CASE half2auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) end GatePass, CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR)AS STATUS	FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE e.emp_code  = p.emp_code AND l.loc_code  = p.loc_code  AND d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY e.emp_code,p.punchdate, d.dept_code"

                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND_1")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "rpt_dar.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If

                ElseIf Session("MenuItem").ToString = "Absent Report" Then
                    'MEHUL DONE THIS...
                    Dim qry As String = "select p.punchdate,e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.shift_code,p.loc_code,SCHSTATUS from emp_mst e,punchrecord p where e.emp_code=p.emp_code and (p.punch1 is null or p.punch1='' or (p.punch1<>'' and p.PUNCH2='')) and " + Session("wr").ToString + " order by p.dept_code,e.emp_code,p.punchdate"
                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "rpt_abs.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If

                ElseIf Session("MenuItem").ToString = "Absenteeism Report" Then      'MIHIR 17-06-2015 FROM MAIL DATED 16-06-2015
                    'MEHUL DONE THIS...
                    'Dim qry As String = "select p.punchdate,e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.shift_code,p.loc_code,SCHSTATUS " + _
                    '" from emp_mst e,punchrecord p " + _
                    '" where e.emp_code=p.emp_code and (p.punch1 is null or p.punch1='' or (p.punch1<>'' and p.PUNCH2=''))   " + _
                    '" and p.musthalf1 not in(select leave_code from leave_mst) and p.musthalf2 not in(select leave_code from leave_mst)  " + _
                    '" and p.musthalf1 not in ('WO') and p.musthalf2 not in ('WO')  and " + Session("wr").ToString + "  " + _
                    '" order by p.dept_code,e.emp_code,p.punchdate"

                    Dim qry As String = "select p.punchdate,e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.shift_code,p.loc_code,SCHSTATUS " +
                    " from emp_mst e,punchrecord p " +
                    " where e.emp_code=p.emp_code AND HALF1 ='AB' AND HALF2 ='AB' " +
                    " and p.musthalf1 not in(select leave_code from leave_mst) and p.musthalf2 not in(select leave_code from leave_mst)  " +
                    " and p.musthalf1 not in ('WO') and p.musthalf2 not in ('WO')  and " + Session("wr").ToString + "  " +
                    " order by p.dept_code,e.emp_code,p.punchdate"

                    da = New OleDbDataAdapter(qry, con)
                    da.Fill(ds, "COMMAND")
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                    If ds.Tables(0).Rows.Count > 0 Then
                        Session("rpt") = "rpt_emp_not_present.rpt"
                        rptgen()
                    Else
                        Response.Write("<script>alert('No Data Found...')</script>")
                        Response.Write("<script>self.close();</script>")
                    End If

                End If


            ElseIf Session("page") = "cr_absent.aspx" Then
                'MEHUL DONE THIS...
                Dim qry As String = "select p.emp_code,e.emp_name,p.dept_code,p.ctg_code,p.sec_code,e.last_att,count(*) as days from punchrecord p,emp_mst e where p.emp_code = e.emp_code and p.musthalf1='AB' and p.musthalf2='AB' and p.punchdate>=e.last_att and e.leave_date>=GETDATE() and (p.schstatus is null or p.schstatus='') and p.musthalf1 not in(select leave_code from leave_mst) and p.musthalf2 not in(select leave_code from leave_mst) and " + Session("wr").ToString + " group by p.emp_code,e.emp_name,p.dept_code,p.sec_code,e.last_att,p.ctg_code having count(*)>=3 order by p.emp_code,p.dept_code,p.ctg_code,p.sec_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_abs.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "misspunch_rpt.aspx" Then
                'MEHUL DONE THIS...
                Dim qry As String = "SELECT e.EMP_CODE,e.emp_name,p.dept_code,p.grd_code,CONVERT(VARCHAR, p.punchdate,106) as punchdate,p.PUNCH1,p.PUNCH2,p.PUNCH3,p.PUNCH4,p.PUNCH5,p.PUNCH6,p.hrsworked FROM PUNCHRECORD p,emp_mst e WHERE e.emp_code=p.emp_code and dbo.timetomin(hrsworked) < dbo.timetomin('08:00') and ((punch1<>'' and punch2='' and punch3='' and punch4='' and punch5='' and punch6='') or (punch1<>'' and punch2<>'' and punch3<>'' and punch4='' and punch5='' and punch6='') or (punch1<>'' and punch2<>'' and punch3<>'' and punch4<>'' and punch5<>'' and punch6='')) and (half1auth is null or half1auth='') and (half2auth is null or half2auth='') and " + Session("wr").ToString + " order by p.dept_code,e.emp_code,p.punchdate"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "cr_miss_punch.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "emp_sameshift_rpt.aspx" Then
                'MEHUL DONE THIS...
                Dim qry As String = "SELECT E.EMP_CODE,e.emp_name,p.shift_code,d.dept_code,count(*) as Total_Days FROM PUNCHRECORD p,emp_mst e,dept_mst d WHERE e.emp_code=p.emp_code and d.dept_code=e.dept_code and " + Session("wr").ToString + " GROUP BY E.EMP_CODE,p.shift_code ,e.emp_name,d.dept_name,d.dept_code having(count(p.shift_code) > 15) ORDER BY d.dept_code,E.EMP_CODE "
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_emp_sameshift.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_man_days_lost.aspx" Then
                Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
                Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
                'MEHUL Code 4th time...
                Dim qry As String = "select p.dept_code,p.sec_code,p.ctg_code,(dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','CL','CL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','PL','PL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','SL','SL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','AL','AL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','SP','SP')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','CO','CO')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','LT','LT')) as CLPLSLALSPCOLT,dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','AB','AB') as LOPmin,dbo.cnt_eg(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "')+dbo.cnt_lc(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as EGLCmin,dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','UL','UL') as UL from punchrecord p,emp_mst e where e.emp_code=p.emp_code and " + Session("wr").ToString + " group by p.dept_code,p.sec_code,p.ctg_code order by p.dept_code,p.sec_code,p.ctg_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_man_days_lost.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_leave_avail.aspx" Then
                Dim qry As String = "select l.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code,frm_no as Form_No,from_date,to_date,leave_code,posted as Leave_Days from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='Y' and " + Session("wr").ToString + " order by l.emp_code,from_date"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_leave_avail.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_lop_list.aspx" Then
                Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
                Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
                Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code,count(e.emp_code) as LOP_days,dbo.makeabs(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as Absenteeism_List from punchrecord p,emp_mst e where p.emp_code=e.emp_code and musthalf1='AB' and musthalf2='AB' and earlyout is null and latecome is null and " + Session("wr").ToString + " group by e.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code"
                da = New OleDbDataAdapter(qry, con)
                Try
                    da.Fill(ds, "COMMAND")
                Catch ex As Exception
                    Response.Write("<script>alert('Error " + "Note :-\n(1.) Selection must Max. 31 Days in between.\n(2.) Only 31 Continuous Absent Covered." + "')</script>")
                    Exit Sub
                End Try
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_lop_list.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_shift_detail.aspx" Then
                Dim qry As String = "SELECT e.emp_code,CONVERT(VARCHAR(5), p.punchdate,103) as punchdate, case when (p.schstatus  = 'WO' OR p.schstatus  = 'PH' OR p.schstatus  = 'RH') then p.schstatus when (musthalf1  in(SELECT leave_code FROM  leave_mst WHERE leave_code  = musthalf1)) then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when (musthalf2  in(SELECT leave_code FROM  leave_mst WHERE leave_code  = musthalf2 )) then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'AB' AND musthalf2  = 'AB' then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PR' AND musthalf2  = 'PR' then CAST(p.shift_code AS VARCHAR) + ' - ' + CAST(p.shift_code AS VARCHAR) when musthalf1  <> 'PR' AND musthalf2  = 'PR' then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(p.shift_code AS VARCHAR) when musthalf1  = 'PR' AND musthalf2  <> 'PR' then CAST(p.shift_code AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) end status FROM  emp_mst e,punchrecord p WHERE e.emp_code = p.emp_code and " + Session("wr").ToString + " ORDER BY e.emp_code,p.punchdate"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_shiftDetails.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_seperation.aspx" Then
                Dim qry As String = "select emp_code,emp_name,dept_code,ctg_code,dsg_code,sec_code,grd_code,birth_date,join_date,leave_date from emp_mst e where " + Session("wr").ToString + ""
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_seperation.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_consoledated.aspx" Then
                Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,dbo.timetomin2(m.earlycome) as earlyin,dbo.timetomin2(m.latecome) as latecome,dbo.timetomin2(m.earlyout) as earlyout,dbo.timetomin2(m.overstay) as overstay,dbo.timetomin2(m.overtime) as overtime,(dbo.timetomin2(m.earlyout)+dbo.timetomin2(m.latecome)) as EGLC,m.hrsworked,M.NUMPRES AS Present,M.NUMABS AS ABS,M.NUMWO AS WO,m.numph as ph,(NUML1+NUML2+NUML3+NUML4+NUML5+NUML6+NUML7+NUML8+NUML9+NUML10+NUML11+NUML12) AS Leave from emp_mst e,MTHSUM M where e.emp_code = m.emp_code and " + Session("wr").ToString + " order by e.dept_code,e.emp_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_consoledated.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_wo_present.aspx" Then
                Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,punch1,punch2,punch3,punch4,punch5,punch6,schstatus,punchdate from emp_mst e,punchrecord p where e.emp_code=p.emp_code and p.schstatus='WO' and (punch1 is not null or punch1<>'') and " + Session("wr").ToString + " order by e.dept_code,e.emp_code,p.punchdate"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_wo_present.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_shift_calculation.aspx" Then
                Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
                Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
                Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','1') as firstShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','2') as secondShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','3') as thirdShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','G') as genShift,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','WO') as WO,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','PH') as PH,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','RH') as RH,dbo.CntPRshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as DailyAtt from emp_mst e where " + Session("wr").ToString + " order by e.dept_code,e.emp_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_shift_total.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_gatepass.aspx" Then
                'oracle qry
                'Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code, p.punchdate,p.punch1,case when p.punch6 is not null then p.punch6 when p.punch5 is not null and p.punch6 is null then p.punch5 when p.punch4 is not null and p.punch5 is null then p.punch4 when p.punch3 is not null and p.punch4 is null then p.punch3 when p.punch2 is not null and p.punch3 is null then p.punch2 end punch2,p.schshift,p.sfthrsworked as work_dur,p.hrsworked as total_dur,p.latecome,p.earlyout,decode(p.half1auth,'A','Official','S','Personal','O','BusLate') as half1auth,decode(p.half2auth,'A','Official','S','Personal','O','BusLate') as half2auth,musthalf1||' '||musthalf2 as status from punchrecord p,emp_mst e where e.emp_code=p.emp_code and (half1auth is not null or half2auth is not null) and musthalf1 not in(select leave_code from leave_mst) and musthalf2 not in(select leave_code from leave_mst) and " + Session("wr").ToString + " order by p.dept_code,p.emp_code,punchdate"

                'sql qry done with no error
                Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code,p.punchdate,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.schshift,p.sfthrsworked as work_dur, p.hrsworked as total_dur, p.latecome, p.earlyout,CASE p.half1auth WHEN 'A' THEN 'Official' WHEN 'S' THEN 'Personal' WHEN 'O' THEN 'BusLate' END as half1auth,CASE p.half2auth WHEN 'A' THEN 'Official' WHEN 'S' THEN 'Personal' WHEN 'O' THEN 'BusLate' END as half2auth,CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) as status FROM punchrecord p,emp_mst e WHERE e.emp_code = p.emp_code AND (half1auth is not null OR half2auth is not null) AND musthalf1 not in (SELECT leave_code FROM leave_mst) AND musthalf2 not in(SELECT leave_code FROM leave_mst) and " + Session("wr").ToString + " ORDER BY p.dept_code,p.emp_code,p.PUNCHDATE "

                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND_1")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_gatepass.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "visitor_daily_rpt.aspx" Then
                Dim qry As String = "select m.v_code,m.v_name,CONVERT(char, visitdate,106) as visitdate,visitin,visitout,visitperson,d.dept1,d.dept2,d.dept3,items,to_see,purpose from visitor_dailyentry d,visitor_mst m where m.v_code=d.v_code and " + Session("wr").ToString + " order by visitdate,v_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "v_daily.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "visitor_master_rpt.aspx" Then
                Dim qry As String = "select v_code,v_name,company,address,CONVERT(char, birth_date,106) as birth_date,bld_group,contact_no,phone_no,email_id,pf_no,esi_no,dept1,dept2,dept3 from visitor_mst d where " + Session("wr").ToString + " order by v_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "v_master.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "visitor_plann_rpt.aspx" Then
                Dim qry As String = "select d.v_code,d.v_name,CONVERT(char, entrydate,106) as entrydate,entrytime,visitperson,coordinator,authorisedby,CONVERT(char, authoriseddate,106) as authoriseddate,authorisedtime from visitor_entryplan e,visitor_mst d where e.v_code=d.v_code and " + Session("wr").ToString + " order by d.v_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "v_plann.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "c_daily_rpt.aspx" Then
                Dim qry As String = "select c.emp_code,emp_name,i.itemcode,i.itemdesc,machineid,convert(char,punchdate,106) as punchdate,punchtime from canpunch c,canitem i,emp_mst e where e.emp_code=c.emp_code and " + Session("wr").ToString + " order by e.emp_code,i.itemcode,punchdate,punchtime"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "c_daily.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "c_master_rpt.aspx" Then
                Dim qry As String = "select * from canitem i where " + Session("wr").ToString + " order by itemcode"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "c_master.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            ElseIf Session("page") = "rpt_global_att.aspx" Then
                Dim qry As String = "SELECT e.EMP_NAME as 'Name', e.EMP_CODE as 'Employee Number', 'Vadodara' as 'Building/Site', replace(convert(varchar(10), p.PUNCHDATE, 126), '-', '/') + ' ' +convert(varchar(5),p.PUNCH1) as 'First Check in Date/Time',replace(convert(varchar(10), p.PUNCHDATE, 126), '-', '/') + ' ' + convert(varchar(5),(case when (isnull(PUNCH6,'')<>'') then PUNCH6 when (isnull(PUNCH5,'')<>'') and (isnull(PUNCH6,'')='') then punch5 when (isnull(PUNCH4,'')<>'') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH4 when (isnull(PUNCH3,'')<>'') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH3 when (isnull(PUNCH2,'')<>'') and (isnull(PUNCH3,'')='') and (isnull(PUNCH4,'')='') and (isnull(PUNCH5,'')='') and (isnull(PUNCH6,'')='') then PUNCH2 end)) as 'Last Check out Date/Time' FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE e.emp_code  = p.emp_code AND l.loc_code  = p.loc_code  AND d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY e.emp_code,p.punchdate, d.dept_code"
                da = New OleDbDataAdapter(qry, con)
                da.Fill(ds, "COMMAND")
                da.Dispose()
                con.Close()
                con.Dispose()
                If ds.Tables(0).Rows.Count > 0 Then
                    Session("rpt") = "rpt_global_att.rpt"
                    rptgen()
                Else
                    Response.Write("<script>alert('No Data Found...')</script>")
                    Response.Write("<script>self.close();</script>")
                End If

            Else
                Response.Write("<script>alert('REPORT DESIGN NOT AVAILABLE...')</script>")
                Response.Write("<script>self.close();</script>")
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
                con.Dispose()
            End If

        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'This all code move to page.init because in crystal report "Move Next Page" button not work after 2nd page

        'Try
        '    con = conn.RET_CONN()
        '    If con.State = ConnectionState.Closed Then con.Open()
        '    'ALL MASTER REPORT ARE WORKING PROPERLY .... MEHUL ....
        '    If Session("page") = "mst_loc_rpt.aspx" Then
        '        'MEHUL DONE
        '        da = New OleDbDataAdapter("select LOC_CODE,LOC_NAME from LOC_MST where LOC_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by LOC_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_loc_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_sect_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select SECT_CODE,SECT_NAME from SECT_MST where SECT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SECT_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_sect_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_dept_rpt.aspx" Then
        '        'DONE MEHUL
        '        da = New OleDbDataAdapter("select DEPT_CODE,DEPT_NAME,DEPT_DESC from DEPT_MST where DEPT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by DEPT_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_dept_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_dsg_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select DSG_CODE,DSG_NAME,DSG_DESC from DSG_MST where DSG_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by DSG_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_dsg_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_ctg_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select CTG_CODE,CTG_NAME,CTG_DESC from CATAGORY_MST where CTG_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by CTG_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_ctg_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_grade_rpt.aspx" Then
        '        'MEHUL DONE
        '        da = New OleDbDataAdapter("select GRD_CODE,GRD_NAME,GRD_ABBR from GRD_MST where GRD_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by GRD_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_grade_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_leave_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select LEAVE_CODE,LEAVE_NAME,LEAVE_MIN,LEAVE_MAX from LEAVE_MST where LEAVE_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by LEAVE_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_leave_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_redloc_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select RDRLOC_CODE,RDRLOC_NAME from RDRLOC_MST where RDRLOC_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by RDRLOC_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_redloc_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_company_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select COMP_CODE,COMP_NAME from COMP_MST where COMP_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by COMP_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_company_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_holiday_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select HOLI_DATE,HOLI_NAME,RH from HOLIDAY_MST where HOLI_NAME between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by HOLI_DATE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_holiday_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_shift_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select SHIFT_CODE,SHIFT_NAME,shift_start,shift_end,lunch_in,lunch_out from SHIFT_MST where SHIFT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SHIFT_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_shift_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_shiftpat_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select SHIFT_PAT_CODE,SHIFT_PAT_NAME from SHIFT_PAT_MST where SHIFT_PAT_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SHIFT_PAT_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_shiftpat_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    ElseIf Session("page") = "mst_emp_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select emp_code,emp_name,dept_code,dsg_code,grd_code,sec_code,birth_date,join_date,shift_pat_code,bld_group,auto_overtime,valid,address,phone_no from EMP_MST where EMP_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by EMP_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_emp_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "mst_area_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select AREA_CODE,AREA_NAME,AREA_DESC from AREA_MST where AREA_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by AREA_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_area_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "mst_sbu_rpt.aspx" Then
        '        da = New OleDbDataAdapter("select SBU_CODE,SBU_NAME,SBU_DESC from SBU_MST where SBU_CODE between '" + Session("frm").ToString + "' and '" + Session("to").ToString + "' order by SBU_CODE", con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_sbu_mst.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If


        '    ElseIf Session("page") = "punchdata_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,e.dept_code,p.punchdate,P.PUNCHTIME,P.machineid from PUNCHDATA P,EMP_MST E where P.EMP_CODE=E.EMP_CODE AND " + Session("wr").ToString + " order by P.EMP_CODE,P.PUNCHDATE,E.DEPT_CODE"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_pdr.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "overtime_rpt.aspx" Then 'Daily Overtime
        '        'MEHUL DONE THIS...
        '        'Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.PUNCHDATE,P.SCHSHIFT,p.punch1,p.punch2,OverStay,P.OVERTIME from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code and (P.OVERTIME<>'' or P.OVERTIME IS NOT NULL)  AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

        '        Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.PUNCHDATE,P.SCHSHIFT, punch1 as 'In',case when punch6<>'' then punch6 when punch6='' and punch5<>'' then punch5 when punch6='' and punch5='' and punch4<>'' then punch4 when punch6='' and punch5='' and punch4='' and punch3<>'' then punch3 when punch6='' and punch5='' and punch4='' and punch3='' and punch2<>'' then punch2 end 'Out',OverStay,OverTime from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code and (P.OVERTIME<>'' or P.OVERTIME IS NOT NULL)  AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_overtime.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "latecome_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        'Dim qry As String = "select P.EMP_CODE,E.EMP_NAME,d.dept_code,P.GRD_CODE,p.punchdate,P.SCHSHIFT,P.PUNCH1,P.LATECOME from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code AND (P.LATECOME<>'' or P.LATECOME IS NOT NULL) AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

        '        Dim qry As String = "select P.EMP_CODE as 'EmployeeCode',E.EMP_NAME as 'EmployeeName',p.PunchDate,P.SCHSHIFT as 'Shift',P.PUNCH1 as 'In',P.LateCome from PUNCHRECORD P,EMP_MST E ,dept_mst d where P.EMP_CODE = e.EMP_CODE and d.dept_code=e.dept_code AND (P.LATECOME<>'' or P.LATECOME IS NOT NULL) AND " + Session("wr").ToString + " order by d.dept_code,P.EMP_CODE,P.PUNCHDATE"

        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_latecome.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "earlygoing_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        'Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.schshift,p.punchdate,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.earlyout,CASE p.half2auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END GatePass from punchrecord p,emp_mst e where e.emp_code=p.emp_code and earlyout is not null and " + Session("wr").ToString + " order by dept_code,emp_code,punchdate"

        '        Dim qry As String = "select e.emp_code,e.emp_name,p.schshift,p.punchdate,case when punch6<>'' then punch6 when punch6='' and punch5<>'' then punch5 when punch6='' and punch5='' and punch4<>'' then punch4 when punch6='' and punch5='' and punch4='' and punch3<>'' then punch3 when punch6='' and punch5='' and punch4='' and punch3='' and punch2<>'' then punch2 end 'Out',p.earlyout from punchrecord p,emp_mst e where e.emp_code=p.emp_code and (earlyout is not NULL or earlyout<>'') and (P.overstay='' or P.overstay IS NULL) and " + Session("wr").ToString + " order by emp_code,punchdate"

        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_earlyout.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("MenuItem").ToString = "All Punch Report" Then   'MIHIR

        '        Dim qry As String = "select p.emp_code as 'EmployeeCode',emp_name as 'EmployeeName',PunchDate,punch1,punch2,punch3,punch4,punch5,punch6 from punchrecord p,emp_mst e where e.emp_code=p.emp_code and " + Session("wr").ToString + " order by p.emp_code "
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "all_punch_report.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("MenuItem").ToString = "Total Men Working Hours" Then   'MIHIR

        '        Dim qry As String = "SELECT count(distinct P.emp_code)as  'Total Emp',CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(HRSWORKED as datetime))) as bigint)))/60) AS VARCHAR)+':'+CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(HRSWORKED as datetime))) as bigint)))%60)AS VARCHAR) AS 'TOTAL HOUR WORK' , CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(OVERTIMEAUTH as datetime))) as bigint)))/60) AS VARCHAR)+':'+CAST(((sum(cast(LTRIM(DATEDIFF(MINUTE, 0, cast(OVERTIMEAUTH as datetime))) as bigint)))%60)AS VARCHAR) AS 'TOTAL OT WORK' FROM PUNCHRECORD P , emp_mst e where (HRSWORKED is not NULL or HRSWORKED<>'') and  HRSWORKED <= '23:59' and (punch1 is not NULL or punch1<>'') and p.emp_code=e.emp_code AND " + Session("wr").ToString + " "
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()

        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "total_men_hours_working.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("MenuItem").ToString = "Leave Wise Report" Then   'MIHIR

        '        Dim qry As String = "select E.EMP_CODE,EMP_NAME,P.PUNCHDATE,P.LOC_CODE,P.DEPT_CODE,p.musthalf1 AS 'HALF1', p.musthalf2 AS 'HALF2' from punchrecord P , EMP_MST E  where P.EMP_CODE=E.EMP_CODE AND " + Session("wr").ToString + " "
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()

        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "LEAVE_WISE_REPORT.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "dar_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        If (Session("MenuItem").ToString = "Daily Attendance Summary Report") Then

        '            Dim qry As String = "SELECT  e.emp_code,e.emp_name,d.dept_code,d.dept_name,p.punchdate,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.schshift,s.shift_start as SHIFT_intime, s.shift_end as SHIFT_outtime, p.sfthrsworked as work_dur, p.overtime as ot, p.hrsworked as total_dur,p.latecome,p.earlyout,case when ((musthalf1  = 'AB' AND	musthalf2  = 'PR') OR	(musthalf1  = 'PR'	 AND	musthalf2  = 'AB')) then '1/2 Present' when musthalf1='AB' AND musthalf2='AB' then 'Absent' when musthalf1='PR' AND	musthalf2='PR' then 'Present' when musthalf1='WO' AND musthalf2='WO' then 'WO' when musthalf1='PH' AND musthalf2='PH' then 'PH' when musthalf1='RH' AND musthalf2='RH' then 'RH' end status,CASE ISNULL(P.MUSTHALF1, 'AB') WHEN 'PR' THEN 0.5 ELSE 0 END + CASE ISNULL(P.MUSTHALF2, 'AB') WHEN 'PR' THEN 0.5 ELSE 0 END TOTPRESENT,CASE ISNULL(P.MUSTHALF1, 'AB') WHEN 'AB' THEN 0.5 ELSE 0 END + CASE ISNULL(P.MUSTHALF2, 'AB') WHEN 'AB' THEN 0.5 ELSE 0 	END TOTABSENT,CASE P.SCHSTATUS 	WHEN 'WO' THEN 1 ELSE 0 END TOTWOFF, DBO.TIMETOSEC(P.HRSWORKED, 'Y') AS TOTHRSWORKED FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE	 (e.emp_code  = p.emp_code)AND l.loc_code  = p.loc_code AND	d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY d.dept_code,e.emp_code,e.emp_name,p.punchdate"
        '            da = New OleDbDataAdapter(qry, con)
        '            da.Fill(ds, "COMMAND")
        '            da.Dispose()
        '            con.Close()
        '            con.Dispose()
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                Session("rpt") = "summ_DailyAttSumRpt.rpt"
        '                rptgen()
        '            Else
        '                Response.Write("<script>alert('No Data Found...')</script>")
        '                Response.Write("<script>self.close();</script>")
        '            End If
        '        ElseIf (Session("MenuItem").ToString = "Monthly Attendance Summary Report") Then
        '            'MEHUL DONE THIS...

        '            Dim qry As String = "SELECT CAST(e.emp_code AS VARCHAR) + '   ' + CAST(e.emp_name AS VARCHAR) as Emp,p.punchdate,d.dept_name,case when musthalf1 = musthalf2 then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  <> musthalf2 then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) end status,M.NUMPRES AS P,M.NUMABS AS A,M.NUMWO AS WO,(NUML1 + NUML2 + NUML3 + NUML4 + NUML5 + NUML6 + NUML7 + NUML8 + NUML9 + NUML10 + NUML11 + NUML12) AS L,M.HRSWORKED AS H FROM emp_mst e,punchrecord p,dept_mst d, MTHSUM M WHERE (e.emp_code  = p.emp_code AND d.dept_code = p.dept_code) AND p.emp_code  = m.emp_code AND M.MONTH  = DATEPART(month,P.PUNCHDATE) and " + Session("wr").ToString + " GROUP BY d.dept_code,E.EMP_CODE,EMP_NAME,p.PUNCHDATE,p.musthalf1,p.musthalf2,M.NUMPRES,M.NUMABS,M.NUMWO,M.NUML1,M.NUML2,M.NUML3,M.NUML4,M.NUML5,M.NUML6,M.NUML7,M.NUML8,M.NUML9,M.NUML10,M.NUML11,M.NUML12,M.HRSWORKED,d.dept_name ORDER BY d.dept_code,d.dept_name,e.emp_code,p.punchdate "

        '            da = New OleDbDataAdapter(qry, con)
        '            da.Fill(ds, "COMMAND")
        '            da.Dispose()
        '            con.Close()
        '            con.Dispose()
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                Session("rpt") = "summ_monAttSumRpt.rpt"
        '                rptgen()
        '            Else
        '                Response.Write("<script>alert('No Data Found...')</script>")
        '                Response.Write("<script>self.close();</script>")
        '            End If
        '        ElseIf (Session("MenuItem").ToString = "Monthly Status Report") Then

        '            Dim qry As String = "SELECT CAST(e.emp_code AS VARCHAR) + '    ' + CAST(e.emp_name AS VARCHAR) as Emp,p.punchdate,d.dept_name,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.hrsworked,p.latecome,p.earlycome,p.earlyout,p.overtime,p.shift_code,case when ((musthalf1='AB' AND musthalf2='PR') OR (musthalf1='PR' AND	musthalf2='AB')) then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1='AB' AND	musthalf2='AB' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1='PR' AND musthalf2='PR' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1 is not null AND musthalf2 is not null then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when p.schstatus  is not null then p.schstatus end status,M.NUMPRES AS P,M.NUMABS AS A,M.NUMWO AS WO,(NUML1 + NUML2 + NUML3 + NUML4 + NUML5 + NUML6 + NUML7 + NUML8 + NUML9 + NUML10 + NUML11 + NUML12) AS L,M.HRSWORKED AS H,m.earlycome as early_by,m.latecome as late_by,m.earlyout as earlyDeparture FROM emp_mst e,punchrecord p,dept_mst d,MTHSUM M WHERE e.emp_code=p.emp_code AND d.dept_code=p.dept_code AND p.emp_code=m.emp_code AND M.MONTH=DATEPART(month, P.PUNCHDATE) and " + Session("wr").ToString + " GROUP BY d.dept_code,E.EMP_CODE,EMP_NAME,p.PUNCHDATE,p.musthalf1,p.musthalf2,M.NUMPRES,M.NUMABS,M.NUMWO,M.NUML1,M.NUML2,M.NUML3,M.NUML4,M.NUML5,M.NUML6,M.NUML7,M.NUML8,M.NUML9,M.NUML10,M.NUML11,M.NUML12,M.HRSWORKED,d.dept_name,p.punch1,p.punch2,p.punch3,p.punch4,p.punch5,p.punch6,p.hrsworked,p.latecome,p.earlycome,p.overtime,p.shift_code,m.earlycome,m.latecome,m.earlyout,p.earlyout,p.schstatus ORDER BY d.dept_code,d.dept_name,e.emp_code,p.punchdate"
        '            da = New OleDbDataAdapter(qry, con)
        '            da.Fill(ds, "COMMAND")
        '            da.Dispose()
        '            con.Close()
        '            con.Dispose()
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                Session("rpt") = "summ_monStatusRpt.rpt"
        '                rptgen()
        '            Else
        '                Response.Write("<script>alert('No Data Found...')</script>")
        '                Response.Write("<script>self.close();</script>")
        '            End If
        '        ElseIf Session("MenuItem").ToString = "Daily Attendance Report" Then    'MIHIR

        '            'Dim qry As String = "SELECT e.emp_code,e.emp_name,d.dept_code,p.punchdate,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6  is null then p.punch5 when p.punch4<>'' AND	p.punch5='' then p.punch4 when p.punch3<>'' AND	p.punch4='' then p.punch3 when p.punch2<>'' AND	p.punch3='' then p.punch2 end punch2,p.schshift,s.shift_start as SHIFT_intime,s.shift_end as SHIFT_outtime,p.sfthrsworked as work_dur,p.overtime as ot,p.hrsworked as total_dur,p.latecome,p.earlyout,case when (half1auth  is null AND	half2auth  is not null) then '--' + '  ' + CAST(CASE half2auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) when (half1auth  is not null AND half2auth  is null) then CAST(CASE half1auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + '--'  when half1auth  is not null AND	half2auth  is not null then CAST(CASE half1auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + CAST(CASE half2auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) end GatePass,case when ((musthalf1  = 'AB' AND	musthalf2  = 'PR') OR (musthalf1 = 'PR' AND musthalf2  = 'AB')) then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'AB' AND	musthalf2  = 'AB' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PR'	 AND	musthalf2  = 'PR' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'WO'	AND musthalf2  = 'WO' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PH'	AND musthalf2  = 'PH' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'RH' AND	musthalf2  = 'RH' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) end status	FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE e.emp_code  = p.emp_code AND l.loc_code  = p.loc_code  AND d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY d.dept_code,e.emp_code,p.punchdate"


        '            Dim qry As String = "SELECT e.emp_code,e.emp_name,d.dept_code,p.punchdate,p.punch1,case when punch6<>'' or punch6 is not NULL then punch6 when (punch5<>'' or punch5 is not NULL) and (punch6='' or punch6 is NULL) THEN PUNCH5 WHEN (punch4<>'' or punch4 is not NULL) and (punch5='' or punch5 is NULL)  and (punch6='' or punch6 is NULL)  THEN PUNCH4 WHEN (punch3<>'' or punch3 is not NULL) and (punch4='' or punch4 is NULL)  and (punch5='' or punch5 is NULL)  and (punch6='' or punch6 is NULL)  THEN PUNCH3 WHEN (punch2<>'' or punch2 is not NULL) and (punch3='' or punch3 is NULL)  and (punch4='' or punch4 is NULL)  and (punch5='' or punch5 is NULL)  and (punch6='' or punch6 is NULL)  THEN PUNCH2 END PUNCH2,p.schshift,s.shift_start as SHIFT_intime,s.shift_end as SHIFT_outtime,p.sfthrsworked as work_dur,p.overtime as ot,p.hrsworked as total_dur,p.latecome,p.earlyout,case when (half1auth  is null AND	half2auth  is not null) then '--' + '  ' + CAST(CASE half2auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) when (half1auth  is not null AND half2auth  is null) then CAST(CASE half1auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + '--'  when half1auth  is not null AND	half2auth  is not null then CAST(CASE half1auth WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) + '  ' + CAST(CASE half2auth 	WHEN 'A' THEN 'Off' WHEN 'S' THEN 'Per' WHEN 'O' THEN 'Bus' END AS VARCHAR) end GatePass,case when ((musthalf1  = 'AB' AND	musthalf2  = 'PR') OR (musthalf1 = 'PR' AND musthalf2  = 'AB')) then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'AB' AND	musthalf2  = 'AB' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PR'	 AND	musthalf2  = 'PR' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'WO'	AND musthalf2  = 'WO' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PH'	AND musthalf2  = 'PH' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'RH' AND	musthalf2  = 'RH' then CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) end status	FROM  shift_mst s  RIGHT OUTER JOIN  punchrecord p  ON  s.shift_code  = p.shift_code ,loc_mst l,emp_mst e,dept_mst d WHERE e.emp_code  = p.emp_code AND l.loc_code  = p.loc_code  AND d.dept_code  = p.dept_code and " + Session("wr").ToString + " ORDER BY e.emp_code,p.punchdate, d.dept_code"

        '            da = New OleDbDataAdapter(qry, con)
        '            da.Fill(ds, "COMMAND_1")
        '            da.Dispose()
        '            con.Close()
        '            con.Dispose()
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                Session("rpt") = "rpt_dar.rpt"
        '                rptgen()
        '            Else
        '                Response.Write("<script>alert('No Data Found...')</script>")
        '                Response.Write("<script>self.close();</script>")
        '            End If

        '        ElseIf Session("MenuItem").ToString = "Absent Report" Then
        '            'MEHUL DONE THIS...
        '            Dim qry As String = "select p.punchdate,e.emp_code,e.emp_name,p.dept_code,p.grd_code,p.shift_code,p.loc_code from emp_mst e,punchrecord p where e.emp_code=p.emp_code and (p.punch1 is null or p.punch1='' or(p.punch1<>'' and p.PUNCH2='')) and (p.schstatus is null or p.schstatus='') and " + Session("wr").ToString + " order by p.dept_code,e.emp_code,p.punchdate"
        '            da = New OleDbDataAdapter(qry, con)
        '            da.Fill(ds, "COMMAND")
        '            da.Dispose()
        '            con.Close()
        '            con.Dispose()
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                Session("rpt") = "rpt_abs.rpt"
        '                rptgen()
        '            Else
        '                Response.Write("<script>alert('No Data Found...')</script>")
        '                Response.Write("<script>self.close();</script>")
        '            End If
        '        End If

        '    ElseIf Session("page") = "cr_absent.aspx" Then
        '        'MEHUL DONE THIS...
        '        Dim qry As String = "select p.emp_code,e.emp_name,p.dept_code,p.ctg_code,p.sec_code,e.last_att,count(*) as days from punchrecord p,emp_mst e where p.emp_code = e.emp_code and p.musthalf1='AB' and p.musthalf2='AB' and p.punchdate>=e.last_att and e.leave_date>=GETDATE() and (p.schstatus is null or p.schstatus='') and p.musthalf1 not in(select leave_code from leave_mst) and p.musthalf2 not in(select leave_code from leave_mst) and " + Session("wr").ToString + " group by p.emp_code,e.emp_name,p.dept_code,p.sec_code,e.last_att,p.ctg_code having count(*)>=3 order by p.emp_code,p.dept_code,p.ctg_code,p.sec_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_abs.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "misspunch_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        Dim qry As String = "SELECT e.EMP_CODE,e.emp_name,p.dept_code,p.grd_code,CONVERT(VARCHAR, p.punchdate,106) as punchdate,p.PUNCH1,p.PUNCH2,p.PUNCH3,p.PUNCH4,p.PUNCH5,p.PUNCH6,p.hrsworked FROM PUNCHRECORD p,emp_mst e WHERE e.emp_code=p.emp_code and dbo.timetomin(hrsworked) < dbo.timetomin('08:00') and ((punch1<>'' and punch2='' and punch3='' and punch4='' and punch5='' and punch6='') or (punch1<>'' and punch2<>'' and punch3<>'' and punch4='' and punch5='' and punch6='') or (punch1<>'' and punch2<>'' and punch3<>'' and punch4<>'' and punch5<>'' and punch6='')) and (half1auth is null or half1auth='') and (half2auth is null or half2auth='') and " + Session("wr").ToString + " order by p.dept_code,e.emp_code,p.punchdate"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "cr_miss_punch.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "emp_sameshift_rpt.aspx" Then
        '        'MEHUL DONE THIS...
        '        Dim qry As String = "SELECT E.EMP_CODE,e.emp_name,p.shift_code,d.dept_code,count(*) as Total_Days FROM PUNCHRECORD p,emp_mst e,dept_mst d WHERE e.emp_code=p.emp_code and d.dept_code=e.dept_code and " + Session("wr").ToString + " GROUP BY E.EMP_CODE,p.shift_code ,e.emp_name,d.dept_name,d.dept_code having(count(p.shift_code) > 15) ORDER BY d.dept_code,E.EMP_CODE "
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_emp_sameshift.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_man_days_lost.aspx" Then
        '        Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
        '        Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
        '        'MEHUL Code 4th time...
        '        Dim qry As String = "select p.dept_code,p.sec_code,p.ctg_code,(dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','CL','CL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','PL','PL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','SL','SL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','AL','AL')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','SP','SP')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','CO','CO')+dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','LT','LT')) as CLPLSLALSPCOLT,dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','AB','AB') as LOPmin,dbo.cnt_eg(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "')+dbo.cnt_lc(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as EGLCmin,dbo.man_day_lost(p.dept_code,p.sec_code,p.ctg_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','UL','UL') as UL from punchrecord p,emp_mst e where e.emp_code=p.emp_code and " + Session("wr").ToString + " group by p.dept_code,p.sec_code,p.ctg_code order by p.dept_code,p.sec_code,p.ctg_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_man_days_lost.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_leave_avail.aspx" Then
        '        Dim qry As String = "select l.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code,frm_no as Form_No,from_date,to_date,leave_code,posted as Leave_Days from lv_form l,emp_mst e where e.emp_code=l.emp_code and sanctioned='Y' and " + Session("wr").ToString + " order by l.emp_code,from_date"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_leave_avail.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_lop_list.aspx" Then
        '        Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
        '        Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
        '        Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code,count(e.emp_code) as LOP_days,dbo.makeabs(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as Absenteeism_List from punchrecord p,emp_mst e where p.emp_code=e.emp_code and musthalf1='AB' and musthalf2='AB' and earlyout is null and latecome is null and " + Session("wr").ToString + " group by e.emp_code,e.emp_name,e.dept_code,e.ctg_code,e.grd_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        Try
        '            da.Fill(ds, "COMMAND")
        '        Catch ex As Exception
        '            Response.Write("<script>alert('Error " + "Note :-\n(1.) Selection must Max. 31 Days in between.\n(2.) Only 31 Continuous Absent Covered." + "')</script>")
        '            Exit Sub
        '        End Try
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_lop_list.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_shift_detail.aspx" Then
        '        Dim qry As String = "SELECT e.emp_code,CONVERT(VARCHAR(5), p.punchdate,103) as punchdate, case when (p.schstatus  = 'WO' OR p.schstatus  = 'PH' OR p.schstatus  = 'RH') then p.schstatus when (musthalf1  in(SELECT leave_code FROM  leave_mst WHERE leave_code  = musthalf1)) then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when (musthalf2  in(SELECT leave_code FROM  leave_mst WHERE leave_code  = musthalf2 )) then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'AB' AND musthalf2  = 'AB' then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) when musthalf1  = 'PR' AND musthalf2  = 'PR' then CAST(p.shift_code AS VARCHAR) + ' - ' + CAST(p.shift_code AS VARCHAR) when musthalf1  <> 'PR' AND musthalf2  = 'PR' then CAST(musthalf1 AS VARCHAR) + ' - ' + CAST(p.shift_code AS VARCHAR) when musthalf1  = 'PR' AND musthalf2  <> 'PR' then CAST(p.shift_code AS VARCHAR) + ' - ' + CAST(musthalf2 AS VARCHAR) end status FROM  emp_mst e,punchrecord p WHERE e.emp_code = p.emp_code and " + Session("wr").ToString + " ORDER BY e.emp_code,p.punchdate"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_shiftDetails.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_seperation.aspx" Then
        '        Dim qry As String = "select emp_code,emp_name,dept_code,ctg_code,dsg_code,sec_code,grd_code,birth_date,join_date,leave_date from emp_mst e where " + Session("wr").ToString + ""
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_seperation.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_consoledated.aspx" Then
        '        Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,dbo.timetomin2(m.earlycome) as earlyin,dbo.timetomin2(m.latecome) as latecome,dbo.timetomin2(m.earlyout) as earlyout,dbo.timetomin2(m.overstay) as overstay,dbo.timetomin2(m.overtime) as overtime,(dbo.timetomin2(m.earlyout)+dbo.timetomin2(m.latecome)) as EGLC,m.hrsworked,M.NUMPRES AS Present,M.NUMABS AS ABS,M.NUMWO AS WO,m.numph as ph,(NUML1+NUML2+NUML3+NUML4+NUML5+NUML6+NUML7+NUML8+NUML9+NUML10+NUML11+NUML12) AS Leave from emp_mst e,MTHSUM M where e.emp_code = m.emp_code and " + Session("wr").ToString + " order by e.dept_code,e.emp_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_consoledated.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_wo_present.aspx" Then
        '        Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,punch1,punch2,punch3,punch4,punch5,punch6,schstatus,punchdate from emp_mst e,punchrecord p where e.emp_code=p.emp_code and p.schstatus='WO' and (punch1 is not null or punch1<>'') and " + Session("wr").ToString + " order by e.dept_code,e.emp_code,p.punchdate"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_wo_present.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_shift_calculation.aspx" Then
        '        Dim Date_F As String = Mid(Session("dt").ToString, 1, 11)
        '        Dim Date_T As String = Mid(Session("dt").ToString, 16, 26)
        '        Dim qry As String = "select e.emp_code,e.emp_name,e.dept_code,e.ctg_code,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','1') as firstShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','2') as secondShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','3') as thirdShift,dbo.cntshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','G') as genShift,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','WO') as WO,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','PH') as PH,dbo.CntWoPhRh(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "','RH') as RH,dbo.CntPRshift(e.emp_code,'" + Date_F.ToString + "','" + Date_T.ToString + "') as DailyAtt from emp_mst e where " + Session("wr").ToString + " order by e.dept_code,e.emp_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_shift_total.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "rpt_gatepass.aspx" Then
        '        'oracle qry
        '        'Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code, p.punchdate,p.punch1,case when p.punch6 is not null then p.punch6 when p.punch5 is not null and p.punch6 is null then p.punch5 when p.punch4 is not null and p.punch5 is null then p.punch4 when p.punch3 is not null and p.punch4 is null then p.punch3 when p.punch2 is not null and p.punch3 is null then p.punch2 end punch2,p.schshift,p.sfthrsworked as work_dur,p.hrsworked as total_dur,p.latecome,p.earlyout,decode(p.half1auth,'A','Official','S','Personal','O','BusLate') as half1auth,decode(p.half2auth,'A','Official','S','Personal','O','BusLate') as half2auth,musthalf1||' '||musthalf2 as status from punchrecord p,emp_mst e where e.emp_code=p.emp_code and (half1auth is not null or half2auth is not null) and musthalf1 not in(select leave_code from leave_mst) and musthalf2 not in(select leave_code from leave_mst) and " + Session("wr").ToString + " order by p.dept_code,p.emp_code,punchdate"

        '        'sql qry done with no error
        '        Dim qry As String = "select e.emp_code,e.emp_name,p.dept_code,p.punchdate,p.punch1,case when p.punch6<>'' then p.punch6 when p.punch5<>'' AND p.punch6 is null then p.punch5 when p.punch4<>'' AND p.punch5='' then p.punch4 when p.punch3<>'' AND p.punch4='' then p.punch3 when p.punch2<>'' AND p.punch3='' then p.punch2 end punch2,p.schshift,p.sfthrsworked as work_dur, p.hrsworked as total_dur, p.latecome, p.earlyout,CASE p.half1auth WHEN 'A' THEN 'Official' WHEN 'S' THEN 'Personal' WHEN 'O' THEN 'BusLate' END as half1auth,CASE p.half2auth WHEN 'A' THEN 'Official' WHEN 'S' THEN 'Personal' WHEN 'O' THEN 'BusLate' END as half2auth,CAST(musthalf1 AS VARCHAR) + ' ' + CAST(musthalf2 AS VARCHAR) as status FROM punchrecord p,emp_mst e WHERE e.emp_code = p.emp_code AND (half1auth is not null OR half2auth is not null) AND musthalf1 not in (SELECT leave_code FROM leave_mst) AND musthalf2 not in(SELECT leave_code FROM leave_mst) and " + Session("wr").ToString + " ORDER BY p.dept_code,p.emp_code,p.PUNCHDATE "

        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND_1")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "rpt_gatepass.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "visitor_daily_rpt.aspx" Then
        '        Dim qry As String = "select m.v_code,m.v_name,CONVERT(char, visitdate,106) as visitdate,visitin,visitout,visitperson,d.dept1,d.dept2,d.dept3,items,to_see,purpose from visitor_dailyentry d,visitor_mst m where m.v_code=d.v_code and " + Session("wr").ToString + " order by visitdate,v_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "v_daily.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "visitor_master_rpt.aspx" Then
        '        Dim qry As String = "select v_code,v_name,company,address,CONVERT(char, birth_date,106) as birth_date,bld_group,contact_no,phone_no,email_id,pf_no,esi_no,dept1,dept2,dept3 from visitor_mst d where " + Session("wr").ToString + " order by v_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "v_master.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "visitor_plann_rpt.aspx" Then
        '        Dim qry As String = "select d.v_code,d.v_name,CONVERT(char, entrydate,106) as entrydate,entrytime,visitperson,coordinator,authorisedby,CONVERT(char, authoriseddate,106) as authoriseddate,authorisedtime from visitor_entryplan e,visitor_mst d where e.v_code=d.v_code and " + Session("wr").ToString + " order by d.v_code"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "v_plann.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "c_daily_rpt.aspx" Then
        '        Dim qry As String = "select c.emp_code,emp_name,i.itemcode,i.itemdesc,machineid,convert(char,punchdate,106) as punchdate,punchtime from canpunch c,canitem i,emp_mst e where e.emp_code=c.emp_code and " + Session("wr").ToString + " order by e.emp_code,i.itemcode,punchdate,punchtime"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "c_daily.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If

        '    ElseIf Session("page") = "c_master_rpt.aspx" Then
        '        Dim qry As String = "select * from canitem i where " + Session("wr").ToString + " order by itemcode"
        '        da = New OleDbDataAdapter(qry, con)
        '        da.Fill(ds, "COMMAND")
        '        da.Dispose()
        '        con.Close()
        '        con.Dispose()
        '        If ds.Tables(0).Rows.Count > 0 Then
        '            Session("rpt") = "c_master.rpt"
        '            rptgen()
        '        Else
        '            Response.Write("<script>alert('No Data Found...')</script>")
        '            Response.Write("<script>self.close();</script>")
        '        End If
        '    Else
        '        Response.Write("<script>alert('REPORT DESIGN NOT AVAILABLE...')</script>")
        '        Response.Write("<script>self.close();</script>")
        '    End If
        '    If con.State = ConnectionState.Open Then
        '        con.Close()
        '        con.Dispose()
        '    End If

        'Catch ex As Exception
        '    Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        'End Try
    End Sub

    Protected Sub rptgen()
        Try
            Dim rptPath As String = "Report\"
            myReportDocument.Load(Server.MapPath(rptPath + Session("rpt").ToString))
            myReportDocument.SetDataSource(ds)

            'Report Heading
            Try
                If Not myReportDocument.ReportDefinition.Sections("Section2").ReportObjects.Item("VarHeader") Is Nothing Then
                    Dim tst As TextObject
                    tst = myReportDocument.ReportDefinition.Sections("Section2").ReportObjects.Item("VarHeader")
                    headerAdd = Session("dt").ToString
                    'tst.Text = tst.Text + "   " + headerAdd     'MEHUL
                    tst.Text = tst.Text      'MIHIR
                    tst.Width = 9500
                End If
            Catch ex1 As Exception
            End Try
            'Report Heading End
            'CrystalReportViewer1.ID = Session("MenuItem").ToString
            'CrystalReportViewer1.ID = myReportDocument.ReportDefinition.Sections("Section2").ReportObjects.Item("VarHeader").ToString
            CrystalReportViewer1.ReportSource = myReportDocument
            CrystalReportViewer1.DataBind()
        Catch ex As Exception
            Response.Write("<script>alert('Error " + ex.Message + "')</script>")
        End Try
    End Sub

    Private Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        ds.Dispose()
        Me.myReportDocument.Close()
        Me.myReportDocument.Dispose()
        Me.CrystalReportViewer1.Dispose()
        GC.Collect()
    End Sub

End Class