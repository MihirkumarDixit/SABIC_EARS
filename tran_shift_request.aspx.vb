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

Partial Public Class tran_shift_request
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
            da_mail = New System.Data.OleDb.OleDbDataAdapter("SELECT OFFICER1_EMAIL,OFFICER2_EMAIL FROM EMP_MST WHERE EMP_CODE='" + lbl_EMP_CODE.Text + "' ", con)
            da_mail.Fill(ds_mail)

            Officer1_EMAIL = ds_mail.Tables(0).Rows(0)("OFFICER1_EMAIL").ToString
            Officer2_EMAIL = ds_mail.Tables(0).Rows(0)("OFFICER2_EMAIL").ToString

            If Officer1_EMAIL.Length = 0 Then
                'lbl_mail.Text = "Mail Sending Failed"
                'Exit Sub
                Try
                    'if there are no officer1 and officer2 then shift will direct update in punchrecord no mail will send
                    cmd1 = New OleDbCommand("UPDATE PUNCHRECORD SET SCHSFT='" + SHIFT_CODE.Text + "',SHIFT_CODE='" + SHIFT_CODE.Text + "',SCHSHIFT='" + SHIFT_CODE.Text + "' WHERE EMP_CODE='" + lbl_EMP_CODE.Text + "' AND PUNCHDATE=CONVERT(VARCHAR,'" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "',103) ", con)
                    cmd1.ExecuteNonQuery()

                Catch ex As Exception

                End Try

                Exit Sub
            End If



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

            strSubject = "Request From Employee for Shift Change"

            StrBody = "Dear Manager, " + Environment.NewLine + Environment.NewLine + "<br />" + "<br />" + "<br />"

            'StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"
            StrBody = StrBody + "Your employee  " + lbl_EMP_NAME.Text.ToUpper + " has generated a request for shift change on " + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + ". The reason cited by the employee is " + REMARK_EMP.Text + ". You are kindly requested to click the below link and log in to the system to approve / reject the same.  "
            StrBody = StrBody + Environment.NewLine + Environment.NewLine + "<br />"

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
                    Dim CMD As New System.Data.OleDb.OleDbCommand("UPDATE SHIFT_REQUEST SET MAIL1_SEND='Y' WHERE EMP_CODE='" + lbl_EMP_CODE.Text + "' AND PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' ", con)
                    CMD.ExecuteNonQuery()
                    CMD.Dispose()
                Catch ex As Exception

                End Try


            Catch ex As Exception
                lbl_mail.Text = "Mail Sending Failed"
                'System.Diagnostics.EventLog.WriteEntry("Alert Email Shift Request-Mail Sending Failed", ex.Message, EventLogEntryType.Error)
            End Try
        Catch ex As Exception

        End Try
        '    '--------Mail End-----------------------------
    End Sub

    Private Sub tran_shift_request_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        FRMDATE.SelectedDate = Now.Date.AddDays(0)
        FRMDATE.MaxValidDate = Now.Date.AddDays(+30)
        FRMDATE.MinValidDate = Now.Date.AddDays(0)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not IsPostBack Then

                con = conn.RET_CONN()
                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("Select EMP_CODE,EMP_NAME from EMP_MST where EMP_CODE='" + Session("uid") + "'", con)
                da.Fill(ds, "EMP_MST")
                If ds.Tables("EMP_MST").Rows.Count > 0 Then
                    lbl_EMP_CODE.Text = ds.Tables("EMP_MST").Rows(0)("EMP_CODE").ToString
                    lbl_EMP_NAME.Text = ds.Tables("EMP_MST").Rows(0)("EMP_NAME").ToString
                End If
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                If con.State = ConnectionState.Closed Then con.Open()
                da = New OleDbDataAdapter("SELECT SCHSHIFT FROM PUNCHRECORD WHERE PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and EMP_CODE='" + Session("uid") + "'", con)
                da.Fill(ds, "PUNCHRECORD")
                If ds.Tables("PUNCHRECORD").Rows.Count > 0 Then
                    lbl_shift.Text = ds.Tables("PUNCHRECORD").Rows(0)("SCHSHIFT").ToString
                Else
                    lbl_shift.Text = "No Shift Found"
                End If
                ds.Clear()
                ds.Dispose()
                da.Dispose()

                con.Close()
                con.Dispose()

            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        If Session("utype") = "E" Then
            Response.Redirect("Emp_User.aspx")
        ElseIf Session("utype") = "D" Then
            Response.Redirect("Department_User.aspx")
        End If
    End Sub

   
    Protected Sub btn_find_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_find.Click
        Try
            REMARK_EMP.Text = ""
            lbl_mail.Visible = False
            'If lbl_shift.Text = "No Shift Found" Then
            '    Label3.Visible = True
            '    Label3.Text = "Schedule not Generated for selected Date."
            'Else
            Label3.Visible = False
            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            da = New OleDbDataAdapter("SELECT SCHSHIFT FROM PUNCHRECORD WHERE PUNCHDATE='" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "' and EMP_CODE='" + Session("uid") + "'", con)
            da.Fill(ds, "PUNCHRECORD")
            If ds.Tables("PUNCHRECORD").Rows.Count > 0 Then
                lbl_shift.Text = ds.Tables("PUNCHRECORD").Rows(0)("SCHSHIFT").ToString
            Else
                lbl_shift.Text = "Not Found"
            End If
            ds.Clear()
            ds.Dispose()
            da.Dispose()

            con = conn.RET_CONN()
            If con.State = ConnectionState.Closed Then con.Open()
            SHIFT_CODE.Items.Clear()
            Dim i As Integer = 0
            da = New OleDbDataAdapter("select isnull(SHIFT_CODE,'') as SHIFT_CODE from SHIFT_MST order by SHIFT_CODE asc", con)
            da.Fill(ds, "SHIFT_MST")
            c1 = ds.Tables("SHIFT_MST").Rows.Count
            If c1 > 0 Then
                For i = 0 To c1 - 1
                    SHIFT_CODE.Items.Add(ds.Tables("SHIFT_MST").Rows(i)("SHIFT_CODE").ToString)
                Next
            End If
            da.Dispose()
            ds.Clear()
            ds.Dispose()
            con.Close()
            con.Dispose()

            'End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_request_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_request.Click
        Try

            If lbl_shift.Text = "No Shift Found" Then
                Label3.Visible = True
                Label3.Text = "Schedule not Generated for selected Date."
            Else
                If REMARK_EMP.Text.Length > 0 Then
                    con = conn.RET_CONN()
                    If con.State = ConnectionState.Closed Then con.Open()
                    cmd = New OleDbCommand("INSERT INTO [SHIFT_REQUEST] ([EMP_CODE],[PUNCHDATE],[CURRENT_SHIFT],[NEW_SHIFT],[STATUS],[REMARK_EMP],[REQUEST_DATE]) VALUES ('" + lbl_EMP_CODE.Text + "','" + FRMDATE.SelectedDate.ToString("dd-MMM-yyyy") + "','" + lbl_shift.Text + "','" + SHIFT_CODE.Text + "',NULL,'" + REMARK_EMP.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')", con)
                    If cmd.ExecuteNonQuery = 1 Then
                        Label3.Visible = True
                        Label3.Text = "Request send sucessfully"
                        Send_EMail()
                    Else
                        Label3.Visible = True
                        Label3.Text = "Request sending Fail"
                    End If
                    con.Close()
                    con.Dispose()
                Else
                    Label3.Visible = True
                    Label3.Text = "Give Remark"
                End If
            End If

            '---------------------------------------------------------------------------------------------------------------------------------




        Catch ex As Exception
            Label3.Visible = True
            Label3.Text = "Request Already send"
        End Try
    End Sub
End Class