Public Class FrmLandingPage
    Private Sub btnGetStarted_Click(sender As Object, e As EventArgs) Handles btnGetStarted.Click
        Using mainForm As New Form1()
            Me.Hide()
            mainForm.ShowDialog()
        End Using

        Me.Close()
    End Sub

    Private Sub btnAbout_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MessageBox.Show("PUP Student Information System" & vbCrLf & "This System manages students information,
profiles, and enrolled courses", "About System ", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class