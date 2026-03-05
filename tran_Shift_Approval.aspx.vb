Imports System.Data.OleDb
Imports System.Data

Imports System.IO
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlBulkCopyOptions
'Imports Microsoft.SqlServer.Management.Common
'Imports Microsoft.SqlServer.Management.Smo
'Imports System.ServiceProcess
Imports System.Net
Imports System.Reflection
Imports System.Net.Mail

Imports System.Text
Imports System.Web
'Imports System.Windows.Forms

Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class tran_Shift_Approval
    Inherits System.Web.UI.Page

    Dim con As OleDbConnection
    Dim conn As New Class1
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim cmd, cmd1 As OleDbCommand
    Dim c1 As Integer = 0
    Dim d As Date
    Dim d1 As Date

    '------------For Email---------------------
    Public D_UNAME, D_PWD, D_SERVER, D_Photo, D_Database, D_FTPServer, D_FTPServer2, D_FTPUsername, D_FTPPassword, D_BBSERVICENAME, D_BBUSERNAME, D_BBPASSWORD As String
    Public Edu_Email, Trb_Email As String
    Dim strFrom, strTo, strSubject, StrBody As String
    Dim Mail_Status As Boolean = False

    Private Sub tran_Shift_Approval_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'FRMDATE.SelectedDate = Now.Date.AddDays(+1)
        'FRMDATE.MaxValidDate = Now.Date.AddDays(+30)
        'FRMDATE.MinValidDate = Now.Date.AddDays(+1)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            fill_grid()
        End If

    End Sub
    Public Sub fill_grid()
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        da = New OleDbDataAdapter("SELECT E.EMP_CODE, EMP_NAME ,PUNCHDATE ,CURRENT_SHIFT,NEW_SHIFT,REMARK_EMP FROM SHIFT_REQUEST SR,EMP_MST E WHERE E.EMP_CODE=SR.EMP_CODE AND STATUS IS NULL AND  E.EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE OFFICER1='" + Session("USER_NAME") + "' OR OFFICER2='" + Session("USER_NAME") + "')", con)
        da.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            GV.DataSource = ds
            GV.DataBind()
        Else
            GV.DataSource = ds
            GV.DataBind()
            btn_accept.Enabled = False
            btn_reject.Enabled = False
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub


    'Private Sub btn_find_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_find.Click
    '    con = conn.RET_CONN
    '    If con.State = ConnectionState.Closed Then con.Open()
    '    da = New OleDbDataAdapter("SELECT E.EMP_CODE, EMP_NAME ,PUNCHDATE ,CURRENT_SHIFT,NEW_SHIFT FROM SHIFT_REQUEST SR,EMP_MST E WHERE E.EMP_CODE=SR.EMP_CODE AND STATUS IS NULL", con)
    '    da.Fill(ds)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        GV.DataSource = ds
    '        GV.DataBind()
    '    End If
    '    ds.Clear()
    '    ds.Dispose()
    '    da.Dispose()
    '    con.Close()
    '    con.Dispose()
    'End Sub

    Protected Sub btn_reject_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_reject.Click
        Dim i As Long = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        For Each row As GridViewRow In GV.Rows
            Dim cb As CheckBox = row.FindControl("chk")

            If cb IsNot Nothing AndAlso cb.Checked Then
                Dim v3 As TextBox = row.FindControl("REMARK")

                If v3.Text.Length > 0 Then

                    cmd = New OleDbCommand("UPDATE SHIFT_REQUEST SET STATUS='R',REMARK='" + v3.Text + "' WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103) ", con)
                    i += cmd.ExecuteNonQuery()


                    Try
                        '------Send Mail---Start-----------------------

                        lbl_mail.Visible = True

                        Dim ds_mail As New System.Data.DataSet
                        Dim da_mail As New System.Data.OleDb.OleDbDataAdapter
                        Dim EMPLOYEE_EMAIL As String

                        con = conn.RET_CONN()
                        If con.State = ConnectionState.Closed Then con.Open()
                        da_mail = New System.Data.OleDb.OleDbDataAdapter("SELECT EMAIL_ID FROM EMP_MST WHERE EMP_CODE='" + row.Cells(1).Text + "' ", con)
                        da_mail.Fill(ds_mail)
                        If ds.Tables(0).Rows.Count = 0 Then
                            Continue For
                        End If
                        EMPLOYEE_EMAIL = ds_mail.Tables(0).Rows(0)("EMAIL_ID").ToString

                        'Dim client As New SmtpClient("smtp.gmail.com")      'ketan sir
                        ' Dim client As New SmtpClient("smtp.global.sabic-ip.com", 25) 'mihir, without give port mail not send
                        Dim client As New SmtpClient("smtp-apac.sabiccorp.sabic.com", 25) '---14-July-2015---Mail on 13-July-2015---

                        'client.EnableSsl = False         'add by mihir
                        Dim server As New SmtpAccess
                        client.DeliveryMethod = SmtpDeliveryMethod.Network
                        'client.Credentials = New Net.NetworkCredential("accesscontrol.baroda@sabic-ip.com", "Pa55word")
                        'client.Credentials = New Net.NetworkCredential("shalushalu2012@gmail.com", "shalu@2012")    'MIHIR
                        'client.EnableSsl = True
                        'Dim strFrom, strTo, strSubject, StrBody As String
                        strFrom = "accesscontrol.baroda@sabic-ip.com"
                        'strFrom = "shalushalu2012@gmail.com"


                        strSubject = "Response For Employee for Shift Change Request"

                        StrBody = "Dear " + row.Cells(2).Text + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

                        'StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + "Your Shift Change request dated " + row.Cells(3).Text + " has been reject, Comment by you manager " + v3.Text + ""
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

                        StrBody = StrBody + "<a href=" + "http://sasng181v/SABIC_EARS/" + " >Visit Employee Attendance System</a>"
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + "<B> Note : This Link will only work in Internet Explorer <B />"

                        Dim insMail As New MailMessage()
                        insMail.From = New System.Net.Mail.MailAddress("accesscontrol.baroda@sabic-ip.com")
                        'insMail.From = New System.Net.Mail.MailAddress("shalushalu2012@gmail.com")
                        insMail.IsBodyHtml = True

                        ''-----for Multiple email address-------
                        'Dim toAdd() As String = Edu_Email.Split(";"c)
                        'Dim k As Integer
                        'For k = 0 To toAdd.Length - 1
                        '    insMail.To.Add(toAdd(k))
                        'Next
                        ''-----------------------------------------

                        '-----for single email address-------
                        Dim toAdd As String = EMPLOYEE_EMAIL
                        insMail.To.Add(toAdd)
                        '-----------------------------------------

                        insMail.Subject = strSubject
                        insMail.Body = StrBody

                        Try
                            client.Send(insMail)
                            'Mail_Status = True
                            lbl_mail.Text = "Mail Send Sucessfully"

                            Try
                                ''UPDATE FLAG IN PUNCH_REQUEST TABLE AFTER MAIL SEND TO OFFICER1 SUCCESSFULLY
                                'Dim CMD As New System.Data.OleDb.OleDbCommand("UPDATE PUNCH_REQUEST SET MAIL1_SEND='Y' WHERE EMP_CODE='" + EMP_CODE.Text + "' AND PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' ", con)
                                'CMD.ExecuteNonQuery()
                                'CMD.Dispose()
                            Catch ex As Exception

                            End Try


                        Catch ex As Exception
                            lbl_mail.Text = "Mail Sending Failed"
                            'System.Diagnostics.EventLog.WriteEntry("Alert Email Shift Request-Mail Sending Failed", ex.Message, EventLogEntryType.Error)
                        End Try
                    Catch ex As Exception

                    End Try
                    '    '--------Mail End-----------------------------

                Else
                    GoTo next_record    'for skip record in which REMARK not define
                End If

            End If
            cb.Checked = False
next_record:
        Next
        fill_grid()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub btn_accept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_accept.Click
        Dim i As Long = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        For Each row As GridViewRow In GV.Rows
            Dim cb As CheckBox = row.FindControl("chk")
            If cb IsNot Nothing AndAlso cb.Checked Then
                Dim v3 As TextBox = row.FindControl("REMARK")

                If v3.Text.Length > 0 Then
                    cmd = New OleDbCommand("UPDATE SHIFT_REQUEST SET STATUS='A',REMARK='" + v3.Text + "' WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103) ", con)
                    i += cmd.ExecuteNonQuery()

                    cmd1 = New OleDbCommand("UPDATE PUNCHRECORD SET SCHSFT='" + row.Cells(5).Text + "',SHIFT_CODE='" + row.Cells(5).Text + "',SCHSHIFT='" + row.Cells(5).Text + "' WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103) ", con)
                    i += cmd1.ExecuteNonQuery()


                    Try
                        '------Send Mail---Start-----------------------

                        lbl_mail.Visible = True

                        Dim ds_mail As New System.Data.DataSet
                        Dim da_mail As New System.Data.OleDb.OleDbDataAdapter
                        Dim EMPLOYEE_EMAIL As String

                        con = conn.RET_CONN()
                        If con.State = ConnectionState.Closed Then con.Open()
                        da_mail = New System.Data.OleDb.OleDbDataAdapter("SELECT EMAIL_ID FROM EMP_MST WHERE EMP_CODE='" + row.Cells(1).Text + "' ", con)
                        da_mail.Fill(ds_mail)
                        'If ds.Tables(0).Rows.Count <> 0 Then

                        'End If
                        EMPLOYEE_EMAIL = ds_mail.Tables(0).Rows(0)("EMAIL_ID").ToString

                        'Dim client As New SmtpClient("smtp.gmail.com")      'ketan sir
                        'Dim client As New SmtpClient("smtp.global.sabic-ip.com", 25) 'mihir, without give port mail not send
                        Dim client As New SmtpClient("smtp-apac.sabiccorp.sabic.com", 25) '---14-July-2015---Mail on 13-July-2015---

                        ' client.EnableSsl = False         'add by mihir
                        Dim server As New SmtpAccess
                        client.DeliveryMethod = SmtpDeliveryMethod.Network
                        'client.Credentials = New Net.NetworkCredential("accesscontrol.baroda@sabic-ip.com", "Pa55word")
                        'client.Credentials = New Net.NetworkCredential("shalushalu2012@gmail.com", "shalu@2012")    'MIHIR
                        'client.EnableSsl = True
                        'Dim strFrom, strTo, strSubject, StrBody As String
                        strFrom = "accesscontrol.baroda@sabic-ip.com"
                        'strFrom = "shalushalu2012@gmail.com"


                        strSubject = "Response For Employee for Shift Change Request"

                        StrBody = "Dear " + row.Cells(2).Text + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

                        'StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + "Your Shift Change request dated " + row.Cells(3).Text + " has been Accept, Comment by you manager " + v3.Text + ""
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

                        StrBody = StrBody + "<a href=" + "http://sasng181v/SABIC_EARS/" + " >Visit Employee Attendance System</a>"
                        StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                        StrBody = StrBody + "<B> Note : This Link will only work in Internet Explorer <B />"

                        Dim insMail As New MailMessage()
                        insMail.From = New System.Net.Mail.MailAddress("accesscontrol.baroda@sabic-ip.com")
                        'insMail.From = New System.Net.Mail.MailAddress("shalushalu2012@gmail.com")
                        insMail.IsBodyHtml = True

                        ''-----for Multiple email address-------
                        'Dim toAdd() As String = Edu_Email.Split(";"c)
                        'Dim k As Integer
                        'For k = 0 To toAdd.Length - 1
                        '    insMail.To.Add(toAdd(k))
                        'Next
                        ''-----------------------------------------

                        '-----for single email address-------
                        Dim toAdd As String = EMPLOYEE_EMAIL
                        insMail.To.Add(toAdd)
                        '-----------------------------------------

                        insMail.Subject = strSubject
                        insMail.Body = StrBody

                        Try
                            client.Send(insMail)
                            'Mail_Status = True
                            lbl_mail.Text = "Mail Send Sucessfully"

                            Try
                                ''UPDATE FLAG IN PUNCH_REQUEST TABLE AFTER MAIL SEND TO OFFICER1 SUCCESSFULLY
                                'Dim CMD As New System.Data.OleDb.OleDbCommand("UPDATE PUNCH_REQUEST SET MAIL1_SEND='Y' WHERE EMP_CODE='" + EMP_CODE.Text + "' AND PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' ", con)
                                'CMD.ExecuteNonQuery()
                                'CMD.Dispose()
                            Catch ex As Exception

                            End Try


                        Catch ex As Exception
                            lbl_mail.Text = "Mail Sending Failed"
                            'System.Diagnostics.EventLog.WriteEntry("Alert Email Shift Request-Mail Sending Failed", ex.Message, EventLogEntryType.Error)
                        End Try
                    Catch ex As Exception

                    End Try
                    '    '--------Mail End-----------------------------



                Else
                    GoTo next_record    'for skip record in which REMARK not define
                End If

            End If
            cb.Checked = False
next_record:
        Next
        fill_grid()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub btn_exit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
    End Sub
End Class