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

Partial Public Class tran_miss_punch_approval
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


    Public Sub fill_grid()
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        da = New OleDbDataAdapter("SELECT E.EMP_CODE,EMP_NAME,PUNCHDATE,PUNCH1,PUNCH2,REMARK FROM PUNCH_REQUEST PR,EMP_MST E WHERE E.EMP_CODE=PR.EMP_CODE  AND  E.EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE OFFICER1='" + Session("USER_NAME") + "' OR OFFICER2='" + Session("USER_NAME") + "')  AND (STATUS IS NULL OR STATUS = 'R')", con)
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            fill_grid()
        End If
    End Sub

    Private Sub btn_exit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
    End Sub

    Private Sub btn_reject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_reject.Click
        Dim i As Long = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        For Each row As GridViewRow In GV.Rows
            Dim cb As CheckBox = row.FindControl("chk")
            If cb IsNot Nothing AndAlso cb.Checked Then
                '----------------Update Status Flag--------------------------------
                cmd = New OleDbCommand("UPDATE PUNCH_REQUEST SET STATUS='R' WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(varchar,'" + row.Cells(3).Text + "',103) ", con)
                i += cmd.ExecuteNonQuery()
                row.Cells(1).BackColor = Drawing.Color.Blue
                row.Cells(1).ForeColor = Drawing.Color.Blue
                '-----------------------------------------------------------------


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

                    If EMPLOYEE_EMAIL.Length = 0 Then
                        lbl_mail.Text = "Mail Sending Failed"
                        Exit Try
                    End If

                    'Dim client As New SmtpClient("smtp.gmail.com")      'ketan sir
                    'Dim client As New SmtpClient("smtp.global.sabic-ip.com", 25) 'mihir, without give port mail not send
                    Dim client As New SmtpClient("smtp-apac.sabiccorp.sabic.com", 25) '---14-July-2015---Mail on 13-July-2015---

                    'client.EnableSsl = False         'add by mihir
                    Dim server As New SmtpAccess
                    client.DeliveryMethod = SmtpDeliveryMethod.Network
                    'client.Credentials = New Net.NetworkCredential("gnr.bacals@gmail.com", "bacals@gnr")
                    'client.Credentials = New Net.NetworkCredential("accesscontrol.baroda@sabic-ip.com", "Pa55word")    'MIHIR
                    ' client.EnableSsl = True
                    'Dim strFrom, strTo, strSubject, StrBody As String
                    'strFrom = "gnr.bacals@gmail.com"
                    strFrom = "accesscontrol.baroda@sabic-ip.com"


                    strSubject = "Response For Employee for Miss Punch Regularization"

                    StrBody = "Dear " + row.Cells(2).Text + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

                    'StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + "Your Miss Punch Regularization request dated " + row.Cells(3).Text + " has been reject by your manager"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

                    StrBody = StrBody + "<a href=" + "http://sasng181v/SABIC_EARS/" + " >Visit Employee Attendance System</a>"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + "<B> Note : This Link will only work in Internet Explorer <B />"

                    Dim insMail As New MailMessage()
                    'insMail.From = New System.Net.Mail.MailAddress("gnr.bacals@gmail.com")
                    insMail.From = New System.Net.Mail.MailAddress("accesscontrol.baroda@sabic-ip.com")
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


            End If

            '6:
            cb.Checked = False
        Next
        fill_grid()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub btn_accept_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_accept.Click
        Dim i As Long = 0
        con = conn.RET_CONN()
        If con.State = ConnectionState.Closed Then con.Open()

        For Each row As GridViewRow In GV.Rows
            Dim cb As CheckBox = row.FindControl("chk")
            If cb IsNot Nothing AndAlso cb.Checked Then

                cmd = New OleDbCommand("UPDATE PUNCHRECORD SET OLD_PUNCH1=PUNCH1 , OLD_PUNCH2=PUNCH2 , OLD_PUNCH3=PUNCH3 , OLD_PUNCH4=PUNCH4 , OLD_PUNCH5=PUNCH5 , OLD_PUNCH6=PUNCH6 , OLD_DA1=DA1 , OLD_DA2=DA2 , OLD_DA3=DA3 , OLD_DA4=DA4 , OLD_DA5=DA5 , OLD_DA6=DA6  WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103)", con)
                i += cmd.ExecuteNonQuery()

                If row.Cells(4).Text > row.Cells(5).Text Then   '---MIHIR---16-JULY-2015---
                    '---FOR NIGNT SHIFT SET 'N' IN DA2---
                    cmd = New OleDbCommand("UPDATE PUNCHRECORD SET PUNCH1='" + row.Cells(4).Text + "' , PUNCH2='" + row.Cells(5).Text + "' ,PUNCH3='',PUNCH4='',PUNCH5='',PUNCH6='',DA2='N'  WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103)", con)
                    i += cmd.ExecuteNonQuery()
                Else
                    cmd = New OleDbCommand("UPDATE PUNCHRECORD SET PUNCH1='" + row.Cells(4).Text + "' , PUNCH2='" + row.Cells(5).Text + "' ,PUNCH3='',PUNCH4='',PUNCH5='',PUNCH6=''  WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103)", con)
                    i += cmd.ExecuteNonQuery()
                End If

                'cmd = New OleDbCommand("UPDATE PUNCHRECORD SET PUNCH1='" + row.Cells(4).Text + "' , PUNCH2='" + row.Cells(5).Text + "' ,PUNCH3='',PUNCH4='',PUNCH5='',PUNCH6=''  WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103)", con)
                'i += cmd.ExecuteNonQuery()

                cmd = New OleDbCommand("UPDATE PUNCH_REQUEST SET STATUS='A' WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103) ", con)
                i += cmd.ExecuteNonQuery()

                cmd = New OleDbCommand("UPDATE PUNCHRECORD SET OVERSTAY=NULL WHERE EMP_CODE='" + row.Cells(1).Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + row.Cells(3).Text + "',103) ", con)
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
                    'If ds.Tables(0).Rows.Count <> 0 Then

                    'End If
                    EMPLOYEE_EMAIL = ds_mail.Tables(0).Rows(0)("EMAIL_ID").ToString

                    'Dim client As New SmtpClient("smtp.gmail.com")      'ketan sir
                    'Dim client As New SmtpClient("smtp.global.sabic-ip.com", 25) 'mihir, without give port mail not send
                    Dim client As New SmtpClient("smtp-apac.sabiccorp.sabic.com", 25) '---14-July-2015---Mail on 13-July-2015---

                    'client.EnableSsl = False         'add by mihir
                    Dim server As New SmtpAccess
                    client.DeliveryMethod = SmtpDeliveryMethod.Network
                    'client.Credentials = New Net.NetworkCredential("gnr.bacals@gmail.com", "bacals@gnr")
                    'client.Credentials = New Net.NetworkCredential("accesscontrol.baroda@sabic-ip.com", "Pa55word")    'MIHIR
                    'client.EnableSsl = True
                    'Dim strFrom, strTo, strSubject, StrBody As String
                    'strFrom = "gnr.bacals@gmail.com"
                    strFrom = "accesscontrol.baroda@sabic-ip.com"

                    strSubject = "Response For Employee for Miss Punch Regularization"

                    StrBody = "Dear " + row.Cells(2).Text + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

                    'StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + "Your Miss Punch Regularization request dated " + row.Cells(3).Text + " has been Accept by your manager"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

                    StrBody = StrBody + "<a href=" + "http://sasng181v/SABIC_EARS/" + " >Visit Employee Attendance System</a>"
                    StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
                    StrBody = StrBody + "<B> Note : This Link will only work in Internet Explorer <B />"

                    Dim insMail As New MailMessage()
                    'insMail.From = New System.Net.Mail.MailAddress("gnr.bacals@gmail.com")
                    insMail.From = New System.Net.Mail.MailAddress("accesscontrol.baroda@sabic-ip.com")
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



            End If
            cb.Checked = False
        Next
        'fill_grid()
        con.Close()
        con.Dispose()
    End Sub
End Class