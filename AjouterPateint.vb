Public Class frmPatient
    Private Sub frm(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub frmPatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblDate.Text = Date.Today.ToLongDateString()
    End Sub
End Class
