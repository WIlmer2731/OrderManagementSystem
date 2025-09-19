
Public Class Form1
        Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
            Dim name As String = txtName.Text
            Dim beverage As String = cboBeverage.Text
            Dim qty As Integer = nudQty.Value
        Dim price As Decimal = 0

        Select Case beverage
                Case "Espresso"
                    price = 120D
                Case "Latte"
                    price = 150D
                Case "Mocha"
                    price = 170D
                Case "Cappuccino"
                    price = 160D
                Case "Americano"
                    price = 130D
                Case Else
                    MessageBox.Show("Please select a beverage.")
                    Exit Sub
            End Select

            Dim subtotal As Decimal = price * qty
            Dim discount As Decimal = If(chkDiscount.Checked, subtotal * 0.1D, 0D)
            Dim total As Decimal = subtotal - discount


        Dim cultureInfo As New System.Globalization.CultureInfo("en-PH")

            MessageBox.Show("Customer: " & name & vbCrLf &
                            "Beverage: " & beverage & vbCrLf &
                            "Quantity: " & qty & vbCrLf &
                            "Subtotal: " & subtotal.ToString("C2", cultureInfo) & vbCrLf &
                            "Discount: " & discount.ToString("C2", cultureInfo) & vbCrLf &
                            "Total: " & total.ToString("C2", cultureInfo))
        End Sub
    End Class
