Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.OleDb
Imports System.Globalization

Public Class Class1

    Public Function RET_CONN() As OleDbConnection
        Try
            Dim CON As OleDbConnection
            CON = New OleDbConnection(ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString.ToString)
            Return CON
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error")
            Return Nothing
        End Try
    End Function


    Public Function NEW_DATE_FORMAT(dt As Date)

        'This function is add for handle date format

        Try
            'below statement use to convert string to date
            'dt = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture)

            Return CDate(dt).ToString("M/d/yyyy")
        Catch ex As Exception
            Return CDate(dt).ToString("M/d/yyyy")
        End Try

    End Function

    Public Function ReplaceInvalidChars(Str As String) As String
        'TAKE INPUT AS STRING AND CONVERT IN BYTE ARRAY
        Dim rawStr As Byte() = Encoding.ASCII.GetBytes(Str)

        For i As Integer = 0 To rawStr.Length - 1
            If (rawStr(i) >= 33 AndAlso rawStr(i) <= 47) OrElse (rawStr(i) >= 58 AndAlso rawStr(i) <= 64) OrElse (rawStr(i) >= 91 AndAlso rawStr(i) <= 96) OrElse (rawStr(i) >= 123 AndAlso rawStr(i) <= 126) Then
                rawStr(i) = 32
            End If
        Next
        'RETURN AS STRING
        Return System.Text.Encoding.UTF8.GetString(rawStr)
    End Function

End Class