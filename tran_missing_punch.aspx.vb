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

Partial Public Class tran_missing_punch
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

    Public Sub Send_EMail()
        Try
            '------Send Mail---Start-----------------------

            lbl_mail.Visible = True

            Dim ds_mail As New System.Data.DataSet
            Dim da_mail As New System.Data.OleDb.OleDbDataAdapter
            Dim Officer1_EMAIL, Officer2_EMAIL As String

            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            da_mail = New System.Data.OleDb.OleDbDataAdapter("SELECT OFFICER1_EMAIL,OFFICER2_EMAIL FROM EMP_MST WHERE EMP_CODE='" + EMP_CODE.Text + "' ", con)
            da_mail.Fill(ds_mail)

            Officer1_EMAIL = ds_mail.Tables(0).Rows(0)("OFFICER1_EMAIL").ToString
            Officer2_EMAIL = ds_mail.Tables(0).Rows(0)("OFFICER2_EMAIL").ToString

            If Officer1_EMAIL.Length = 0 Then
                'lbl_mail.Text = "Mail Sending Failed"
                'Exit Sub
                Try
                    'if there are no officer1 and officer2 then punch will direct update in punchrecord no mail will send

                    cmd = New OleDbCommand("UPDATE PUNCHRECORD SET OLD_PUNCH1=PUNCH1 , OLD_PUNCH2=PUNCH2 , OLD_PUNCH3=PUNCH3 , OLD_PUNCH4=PUNCH4 , OLD_PUNCH5=PUNCH5 , OLD_PUNCH6=PUNCH6 , OLD_DA1=DA1 , OLD_DA2=DA2 , OLD_DA3=DA3 , OLD_DA4=DA4 , OLD_DA5=DA5 , OLD_DA6=DA6  WHERE EMP_CODE='" + EMP_CODE.Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "',103)", con)
                    cmd.ExecuteNonQuery()

                    cmd = New OleDbCommand("UPDATE PUNCHRECORD SET PUNCH1='" + PUNCH_IN.Text + "' , PUNCH2='" + PUNCH_OUT.Text + "'  WHERE EMP_CODE='" + EMP_CODE.Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "',103)", con)
                    cmd.ExecuteNonQuery()

                    lbl_mail.Text = "Request approved successfully"
                Catch ex As Exception

                End Try

                Exit Sub

            End If

            'Dim client As New SmtpClient("smtp.gmail.com")   
            'Dim client As New SmtpClient("smtp.global.sabic-ip.com", 25)
            Dim client As New SmtpClient("smtp-apac.sabiccorp.sabic.com", 25)       '---14-July-2015---Mail on 13-July-2015---

            'client.EnableSsl = True          'add by mihir
            'client.UseDefaultCredentials = False        'For OutLook
            Dim server As New SmtpAccess
            client.DeliveryMethod = SmtpDeliveryMethod.Network
            'client.Credentials = New System.Net.NetworkCredential("503050167", "Pa55word")

            strFrom = "accesscontrol.baroda@sabic-ip.com"

            strSubject = "Request From Employee for Miss Punch Regularization"

            StrBody = "Dear Manager, " + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

            StrBody = StrBody + "Your employee  " + EMP_NAME.Text.ToUpper + " has generated a request for Miss Punch Regularization on " + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + ". The reason cited by the employee is " + REMARK.Text + ". You are kindly requested to click the below link and log in to the system to approve / reject the same.  "
            StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
            StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

            StrBody = StrBody + "<a href=" + "http://sasng181v/SABIC_EARS/" + " >Visit Employee Attendance System</a>"
            StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
            StrBody = StrBody + "<B> Note : This Link will only work in Internet Explorer <B />"

            Dim insMail As New MailMessage()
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
            Dim toAdd As String = Officer1_EMAIL
            insMail.To.Add(toAdd)
            '-----------------------------------------

            insMail.Subject = strSubject
            insMail.Body = StrBody

            Try
                client.Send(insMail)
                'Mail_Status = True
                lbl_mail.Text = "Mail Send Sucessfully"

                Try
                    'UPDATE FLAG IN PUNCH_REQUEST TABLE AFTER MAIL SEND TO OFFICER1 SUCCESSFULLY
                    Dim CMD As New System.Data.OleDb.OleDbCommand("UPDATE PUNCH_REQUEST SET MAIL1_SEND='Y' WHERE EMP_CODE='" + EMP_CODE.Text + "' AND PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' ", con)
                    CMD.ExecuteNonQuery()
                    CMD.Dispose()
                Catch ex As Exception

                End Try


            Catch ex As Exception
                lbl_mail.Text = "Mail Sending Failed" + "--" + ex.Message
                'System.Diagnostics.EventLog.WriteEntry("Alert Email Shift Request-Mail Sending Failed", ex.Message, EventLogEntryType.Error)
            End Try
        Catch ex As Exception
label_fail:
            lbl_mail.Text = "Mail Sending Failed" + "--" + ex.Message
        End Try
        '    '--------Mail End-----------------------------
    End Sub

    Public Sub fill_grid()
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()
        'da = New OleDbDataAdapter("SELECT P.EMP_CODE,E.EMP_NAME,PUNCHDATE,PUNCH1,PUNCH2 FROM PUNCHRECORD P, EMP_MST E WHERE ((PUNCH1 IS NOT NULL AND PUNCH2 IS NULL) OR PUNCH1 IS NULL ) AND SCHSHIFT <>'WO' AND E.EMP_CODE=P.EMP_CODE AND  E.EMP_CODE IN (SELECT EMP_CODE FROM EMP_MST WHERE OFFICER1='" + Session("USER_NAME") + "' OR OFFICER2='" + Session("USER_NAME") + "')", con)
        da = New OleDbDataAdapter("SELECT EMP_CODE,EMP_NAME FROM EMP_MST WHERE EMP_CODE='" + Session("USER_NAME") + "'", con)
        da.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            EMP_CODE.Text = ds.Tables(0).Rows(0)("EMP_CODE").ToString
            EMP_NAME.Text = ds.Tables(0).Rows(0)("EMP_NAME").ToString
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            FRMDATE.SelectedDate = Now.Date

            fill_grid()
        End If

    End Sub

    Private Sub btn_request_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_request.Click
        Try
            If PUNCH_IN.Text.Length = 0 Or PUNCH_OUT.Text.Length = 0 Or REMARK.Text.Length = 0 Then
                LBL_STATUS.Visible = True
                LBL_STATUS.Text = "Enter Proper Value"
            Else
                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()

                Dim DT As Date = DateTime.Now.ToString("dd-MMM-yyyy")

                cmd = New OleDbCommand("INSERT INTO [PUNCH_REQUEST]([EMP_CODE],[PUNCHDATE],[PUNCH1],[PUNCH2],[REMARK],[REQUEST_DATE]) VALUES ('" + EMP_CODE.Text + "','" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "','" + PUNCH_IN.Text + "','" + PUNCH_OUT.Text + "','" + REMARK.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')", con)
                If cmd.ExecuteNonQuery() = 1 Then
                    LBL_STATUS.Visible = True
                    LBL_STATUS.Text = "Request Send Sucessfully"
                    Send_EMail()
                Else
                    LBL_STATUS.Visible = True
                    LBL_STATUS.Text = "Request already Send"
                End If

                con.Close()
                con.Dispose()
            End If
        Catch ex As Exception

            If InStr(ex.Message.ToString.Trim, "Violation of PRIMARY KEY constraint") > 0 Then
                LBL_STATUS.Visible = True
                LBL_STATUS.Text = "Request already Send"
            End If

            'LBL_STATUS.Text = ex.Message.ToString
        End Try

    End Sub

    Private Sub btn_exit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
    End Sub

    Protected Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        con = conn.RET_CONN
        If con.State = ConnectionState.Closed Then con.Open()

        da = New OleDbDataAdapter("SELECT PUNCH1,PUNCH2,PUNCH3,PUNCH4,PUNCH5,PUNCH6 FROM PUNCHRECORD WHERE PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' AND EMP_CODE='" + Session("USER_NAME") + "'", con)
        da.Fill(ds)
        If ds.Tables(0).Rows.Count > 0 Then
            PUNCH1.Text = ds.Tables(0).Rows(0)("PUNCH1").ToString
            PUNCH2.Text = ds.Tables(0).Rows(0)("PUNCH2").ToString
            PUNCH3.Text = ds.Tables(0).Rows(0)("PUNCH3").ToString
            PUNCH4.Text = ds.Tables(0).Rows(0)("PUNCH4").ToString
            PUNCH5.Text = ds.Tables(0).Rows(0)("PUNCH5").ToString
            PUNCH6.Text = ds.Tables(0).Rows(0)("PUNCH6").ToString
        End If
        ds.Clear()
        ds.Dispose()
        da.Dispose()
        con.Close()
        con.Dispose()
    End Sub
End Class