Imports MySql.Data.MySqlClient
Public Class image_dp

    Private Sub image_dp_Load() Handles MyBase.Load
        displayDP()
    End Sub

    Private Sub displayDP()
        Dim mems As System.IO.MemoryStream = New System.IO.MemoryStream(Convert.FromBase64String(My.Settings.displaypic))
        pp.Image = Drawing.Image.FromStream(mems)

    End Sub
    Private Sub chnagedp_Click() Handles chnagedp.Click
        If imgchoose.ShowDialog = vbOK Then
            Try
                Dim updatepic As New MySqlCommand("UPDATE tb_users SET dp='" & My.Settings.displaypic & "' WHERE username='" & My.Settings.username & "'", connection)
                updatepic.ExecuteNonQuery()
                My.Settings.displaypic = imgtobytes(imgchoose.FileName)
                My.Settings.Save()
                displayDP()
            Catch ex As Exception
                If ex.Message.Contains("Packets larger") Then
                    MsgBox("Piture dimensions are too large to store in database. Please use picture of lower dimensions like 640x480.", MsgBoxStyle.Critical, "Invalid Picture Dimensions")
                ElseIf (ex.Message = "Connection must be valid and open.") Then
                    MsgBox(ex.Message + vbNewLine + "Lost connection to database. Try again.", MsgBoxStyle.Critical, "Connection Lost")
                    Close()
                Else
                    MsgBox(ex.Message, MsgBoxStyle.Critical, "Database Error")
                End If

            End Try

        End If

    End Sub
End Class