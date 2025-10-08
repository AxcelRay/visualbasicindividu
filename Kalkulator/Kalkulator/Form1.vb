Public Class Form1

    Dim angka1 As Double = 0
    Dim operasi As String = ""
    Dim angkaBaru As Boolean = False
    Private Sub ButtonKlik(sender As Object, e As EventArgs) Handles Button8.Click, Button9.Click, Button10.Click, Button11.Click,
        Button12.Click, Button13.Click, Button14.Click, Button15.Click,
        Button16.Click, Button17.Click, Button18.Click
        Dim tombol As Button = CType(sender, Button)

        Button4.Enabled = True
        Button3.Visible = True
        Button19.Enabled = True

        If angkaBaru Then
            TextBox1.Text = ""
            angkaBaru = False
        End If

        TextBox1.Text &= tombol.Text

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text.Length > 0 Then
            TextBox1.Text = TextBox1.Text.Substring(0, TextBox1.Text.Length - 1)
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBox1.Clear()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim huruf As Char = TextBox1.Text.Chars(0)
        If TextBox1.Text.Length > 0 Then
            If huruf = "-" Then
                TextBox1.Text = TextBox1.Text.Substring(1)
            Else
                TextBox1.Text = "-" & TextBox1.Text
            End If
        End If
    End Sub

    Private Sub Button_Operator(sender As Object, e As EventArgs) Handles Button2.Click, Button5.Click, Button6.Click, Button7.Click
        Dim tombol As Button = CType(sender, Button)
        If TextBox1.Text.Length > 0 Then
            Button4.Enabled = False
            Button3.Visible = False
            Button19.Enabled = False
            angka1 = Convert.ToDouble(TextBox1.Text)
            operasi = tombol.Text
            angkaBaru = True
            TextBox1.Text &= " " & operasi & " "
        End If
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Dim angka2 As Double = Val(TextBox1.Text)
        Dim hasil As Double = 0

        Select Case operasi
            Case "+"
                hasil = angka1 + angka2
            Case "-"
                hasil = angka1 - angka2
            Case "×", "*", "X"
                hasil = angka1 * angka2
            Case "÷", "/"
                If angka2 <> 0 Then
                    hasil = angka1 / angka2
                Else
                    MessageBox.Show("Tidak bisa dibagi 0!")
                    Exit Sub
                End If
        End Select

        TextBox1.Text = hasil.ToString()
        angkaBaru = True
    End Sub
End Class
