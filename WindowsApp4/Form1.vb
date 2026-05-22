Public Class Form1
    Dim cuenta = 0
    Private Sub mas1_Click(sender As Object, e As EventArgs) Handles mas1.Click
        cuenta += 1
        TextBox2.Text As Integer = cuenta
        

    End Sub

    Private Sub btnsubtotal_Click(sender As Object, e As EventArgs) Handles btnsubtotal.Click
        Dim precio As Integer = TextBox1.Text
        Dim cantidad As Integer = TextBox2.Text
        subtotal.Text = (precio * cantidad)
    End Sub

    Private Sub menos1_Click(sender As Object, e As EventArgs) Handles menos1.Click
        cuenta -= 1
        TextBox2.Text = cuenta
        If cuenta = 0 Then
            cuenta = 0
        End If
    End Sub

    Private Sub btniva_Click(sender As Object, e As EventArgs) Handles btniva.Click
        Dim precio As Integer = subtotal.Text
        IVA.Text = (precio * 0.16)
    End Sub

    Private Sub btntotal_Click(sender As Object, e As EventArgs) Handles btntotal.Click
        Dim precio As Integer = subtotal.Text
        Dim masiva As Integer = IVA.Text
        total.Text = (precio + masiva)
    End Sub
End Class
