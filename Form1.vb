Imports System.ComponentModel
Imports System.Net.Security

Public Class Form1

    Dim num1, num2 As Decimal
    Dim num1S, num2S As String
    Dim flagNum1Stored, flagP, flagMin, flagMul, flagDiv, flagTotal As Boolean

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        flagNum1Stored = False
        flagP = False
        flagMin = False
        flagMul = False
        flagDiv = False
        flagTotal = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If flagTotal = False Then
            TextBox1.Text += Button1.Text
        Else
            TextBox1.Text = Button1.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If flagTotal = False Then
            TextBox1.Text += Button2.Text
        Else
            TextBox1.Text = Button2.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If flagTotal = False Then
            TextBox1.Text += Button3.Text
        Else
            TextBox1.Text = Button3.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If flagTotal = False Then
            TextBox1.Text += Button4.Text
        Else
            TextBox1.Text = Button4.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If flagTotal = False Then
            TextBox1.Text += Button5.Text
        Else
            TextBox1.Text = Button5.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If flagTotal = False Then
            TextBox1.Text += Button6.Text
        Else
            TextBox1.Text = Button6.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If flagTotal = False Then
            TextBox1.Text += Button7.Text
        Else
            TextBox1.Text = Button7.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If flagTotal = False Then
            TextBox1.Text += 8
        Else
            TextBox1.Text = 8
            flagTotal = False
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If flagTotal = False Then
            TextBox1.Text += Button9.Text
        Else
            TextBox1.Text = Button9.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If flagTotal = False Then
            TextBox1.Text += Button10.Text
        Else

            TextBox1.Text = Button10.Text
            flagTotal = False
        End If
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If flagNum1Stored = False Then
            flagNum1Stored = True
            num1S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 1 stored: " + num1S
        Else
            flagNum1Stored = False
            num2S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 2 stored: " + num2S
        End If

        flagP = True

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If flagNum1Stored = False Then
            flagNum1Stored = True
            num1S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 1 stored: " + num1S
        Else
            flagNum1Stored = False
            num2S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 2 stored: " + num2S
        End If

        flagMin = True
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If flagNum1Stored = False Then
            flagNum1Stored = True
            num1S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 1 stored: " + num1S
        Else
            flagNum1Stored = False
            num2S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 2 stored: " + num2S
        End If

        flagMul = True

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim textbox1int As Integer
        If TextBox1.Text = "" Then
            TextBox1.Text = "0" + Button11.Text
        ElseIf Integer.TryParse(TextBox1.Text, textbox1int) Then
            TextBox1.Text = TextBox1.Text + Button11.Text
            '            MessageBox.Show(Integer.TryParse(TextBox1.Text, textbox1int))
        End If
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        num2S = TextBox1.Text
        '        MessageBox.Show(num1S)
        '        MessageBox.Show(num2S)
        num1 = Double.Parse(num1S)
        num2 = Double.Parse(num2S)
        If (flagP = True) Then
            TextBox1.Text = num1 + num2
        End If
        If (flagMin = True) Then
            TextBox1.Text = num1 - num2
        End If
        If (flagMul = True) Then
            TextBox1.Text = num1 * num2
        End If
        If (flagDiv = True) Then
            TextBox1.Text = num1 / num2
        End If

        flagTotal = True
        num1S = ""
        num2S = ""
        flagNum1Stored = False
        flagP = False
        flagMin = False
        flagMul = False
        flagDiv = False
        lbstatus.Text = ""



    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If TextBox1.Text = "" Then
            TextBox1.Text = ""
        ElseIf TextBox1.Text < 0 Then
            TextBox1.Text = Replace(TextBox1.Text, "-", "")
        ElseIf TextBox1.Text > 0 Then
            TextBox1.Text = "-" + TextBox1.Text
        End If
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        If flagNum1Stored = False Then
            flagNum1Stored = True
            num1S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 1 stored: " + num1S
        Else
            flagNum1Stored = False
            num2S = TextBox1.Text
            TextBox1.Text = ""
            lbstatus.Text = "No. 2 stored: " + num2S
        End If

        flagDiv = True
    End Sub
End Class
