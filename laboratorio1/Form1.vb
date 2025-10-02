Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim cadena1 As String

        cadena1 = TextBox1.Text

        MessageBox.Show("La cadena es: " & cadena1)

        If RadioButton1.Checked Then
            Label1.Text = "Opcion 1 seleccionada"
        End If
        If RadioButton2.Checked Then
            Label1.Text = "Opcion 2 seleccionada"
        End If
        If RadioButton3.Checked Then
            Label1.Text = "Opcion 3 seleccionada"
        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim precio, itbms As Double
        precio = TextBox2.Text

        itbms = precio * 0.07

        ' Redondear itbms
        itbms = Math.Round(itbms, 2)

        ' MessageBox.Show("El ITBMS es: " & itbms)
        Label1.Text = "El itmbs es: " & itbms

        If itbms > 30 Then
            MessageBox.Show("El ITBMS es mayor a 3, está caro")
        End If

        Label2.Text = "El precio total es: " & itbms + precio

    End Sub
End Class
