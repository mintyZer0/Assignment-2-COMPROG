Imports System.DirectoryServices.ActiveDirectory

Public Class Form1

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim sizeVal = getSelectedRadioButtonValue(grpSize)
        Dim addonVal = getSelectedRadioButtonValue(grpAddon)

        If txtName.Text = String.Empty Then
            MessageBox.Show("Please enter customer name.")
            Return
        End If

        Dim currentName As String = txtName.Text
        Dim currentQty As Integer = getQty(txtQty)
        Dim unitPrice As Integer = sizeVal.Item2 + addonVal.Item2
        lblResName.Text = currentName
        lblResSize.Text = sizeVal.Item1
        lblResAddon.Text = addonVal.Item1
        lblResQty.Text = currentQty
        lblResUnit.Text = "₱" & unitPrice & ".00"
        lblResTotal.Text = "₱" & (unitPrice * currentQty) & ".00"

    End Sub
    Private Function getSelectedRadioButtonValue(grpBox As GroupBox)
        For Each ctrl As Control In grpBox.Controls
            If TypeOf ctrl Is RadioButton AndAlso DirectCast(ctrl, RadioButton).Checked Then
                Dim parts As String() = DirectCast(ctrl, RadioButton).Tag.Split(",")
                Dim currentVal = (Name:=parts(0), Price:=Integer.Parse(parts(1)))
                Return currentVal
            End If
        Next
        Return (Name:=String.Empty, Price:=0)

    End Function

    Private Function getQty(txtQty As TextBox) As Integer
        Dim qty As Integer
        If Integer.TryParse(txtQty.Text, qty) Then
            Dim convertedVal As Integer = Integer.Parse(qty)
            If convertedVal > 0 Then
                Return convertedVal
            Else
                MessageBox.Show("Quantity must be greater than zero.")
                Return 0
            End If
        Else
            MessageBox.Show("Please enter a valid quantity.")
            Return 0
        End If
    End Function

    Private Sub btnAddQnt_Click(sender As Object, e As EventArgs) Handles btnAddQnt.Click
        Dim currentQty As Integer = Integer.Parse(txtQty.Text) + 1
        txtQty.Text = currentQty

    End Sub

    Private Sub btnSubtrQnt_Click(sender As Object, e As EventArgs) Handles btnSubtrQnt.Click
        Dim currentQty As Integer = Integer.Parse(txtQty.Text)
        If currentQty > 0 Then
            currentQty -= 1
        Else
            MessageBox.Show("Quantity cannot be less than zero.")
            Return
        End If
        txtQty.Text = currentQty

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim selected As Integer = MsgBox("Are you sure?", MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Close Application")
        If selected = 6 Then
            Me.Close()
        ElseIf selected = 7 Then
            Return
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Text = String.Empty
        txtQty.Text = "0"
        lblResName.Text = String.Empty
        lblResSize.Text = String.Empty
        lblResAddon.Text = String.Empty
        lblResQty.Text = String.Empty
        lblResUnit.Text = String.Empty
        lblResTotal.Text = String.Empty

        For Each ctrl As Control In grpSize.Controls
            If TypeOf ctrl Is RadioButton Then
                DirectCast(ctrl, RadioButton).Checked = False
            End If
        Next

        For Each ctrl As Control In grpAddon.Controls
            If TypeOf ctrl Is RadioButton Then
                DirectCast(ctrl, RadioButton).Checked = False
            End If
        Next

    End Sub
End Class
