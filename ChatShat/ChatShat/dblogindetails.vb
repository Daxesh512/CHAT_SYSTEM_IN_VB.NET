Public Class dblogindetails

    Dim loggedin As Boolean = False

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles man_db.CheckedChanged
        If (man_db.Checked = True And edit.Checked = True) Then
            db_text.Enabled = True
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles auto_db.CheckedChanged
        If (auto_db.Checked = True) Then
            db_text.Enabled = False
        End If
    End Sub

    Private Sub login_btn_Click(sender As Object, e As EventArgs) Handles login_btn.Click

        My.Settings.host = host_Text.Text
        My.Settings.user = user_Text.Text
        My.Settings.password = pass_Text.Text
        If (auto_db.Checked = True) Then
            My.Settings.auto_db = True
            My.Settings.man_db = True
        Else
            My.Settings.auto_db = False
            My.Settings.man_db = True
        End If
        My.Settings.dbname = db_text.Text
        My.Settings.Save()

        If (auto_db.Checked = True) Then
            Dim confirm = MsgBox("You have selected auto database, it means application will try to create a new database with name 'db_chatshat' at provided host. It can only create database if the user provided above has enough priviledges. Use manual database if you want to connect to existing database." + vbNewLine + "Do you wish to continue?", MsgBoxStyle.YesNo, "Confirmation")

            If (confirm = vbYes) Then
                loggedin = True
                Close()
            End If
        Else
            loggedin = True
            Close()
        End If

    End Sub

    Private Sub dblogindetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If (loggedin = False) Then
            Application.Exit()
            End
        End If

    End Sub

    Private Sub close_btn_Click(sender As Object, e As EventArgs) Handles close_btn.Click
        Application.Exit()
        End

    End Sub

    Private Sub edit_CheckedChanged(sender As Object, e As EventArgs) Handles edit.CheckedChanged
        If (edit.Checked = True) Then
            host_Text.Enabled = True
            port_Text.Enabled = True
            user_Text.Enabled = True
            pass_Text.Enabled = True
            auto_db.Enabled = True
            man_db.Enabled = True

            If (man_db.Checked = True) Then
                db_text.Enabled = True
            End If
        Else
            host_Text.Enabled = False
            port_Text.Enabled = False
            user_Text.Enabled = False
            pass_Text.Enabled = False
            auto_db.Enabled = False
            man_db.Enabled = False
            db_text.Enabled = False
        End If
    End Sub

    Private Sub dblogindetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        host_Text.Text = My.Settings.host
        port_Text.Text = My.Settings.port
        user_Text.Text = My.Settings.user
        pass_Text.Text = My.Settings.password
        If (My.Settings.auto_db = True) Then
            auto_db.Checked = True
        Else
            man_db.Checked = True
        End If
        db_text.Text = My.Settings.dbname


    End Sub
End Class