Public Class Form1
    Private Sub btnAge_Click(sender As Object, e As EventArgs) Handles btnAge.Click
        Try
            Dim age As Integer = Convert.ToInt32(txtAge.Text())
            lblDisplay.Text = "Age: " & age.ToString()

            If (age < 0) Then
                Throw New Exception("Age cannot be negative.")
            End If
        Catch ex As FormatException
            lblDisplay.Text = "Invalid input! Please enter a number."
        Catch ex As Exception
            lblDisplay.Text = ex.Message
        End Try
    End Sub
End Class
