<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.cboBeverage = New System.Windows.Forms.ComboBox()
        Me.nudQty = New System.Windows.Forms.NumericUpDown()
        Me.btnOrder = New System.Windows.Forms.Button()
        Me.chkDiscount = New System.Windows.Forms.CheckBox()
        Me.lblfinaltotal = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboBeverage
        '
        Me.cboBeverage.FormattingEnabled = True
        Me.cboBeverage.Items.AddRange(New Object() {"Esperesso", "Latte", "Cappuccino", "Americano", "Mocha"})
        Me.cboBeverage.Location = New System.Drawing.Point(305, 52)
        Me.cboBeverage.Name = "cboBeverage"
        Me.cboBeverage.Size = New System.Drawing.Size(121, 21)
        Me.cboBeverage.TabIndex = 0
        '
        'nudQty
        '
        Me.nudQty.Location = New System.Drawing.Point(567, 53)
        Me.nudQty.Name = "nudQty"
        Me.nudQty.Size = New System.Drawing.Size(120, 20)
        Me.nudQty.TabIndex = 2
        '
        'btnOrder
        '
        Me.btnOrder.Location = New System.Drawing.Point(583, 113)
        Me.btnOrder.Name = "btnOrder"
        Me.btnOrder.Size = New System.Drawing.Size(75, 23)
        Me.btnOrder.TabIndex = 3
        Me.btnOrder.Text = "Place Order"
        Me.btnOrder.UseVisualStyleBackColor = True
        '
        'chkDiscount
        '
        Me.chkDiscount.AutoSize = True
        Me.chkDiscount.Location = New System.Drawing.Point(583, 90)
        Me.chkDiscount.Name = "chkDiscount"
        Me.chkDiscount.Size = New System.Drawing.Size(96, 17)
        Me.chkDiscount.TabIndex = 4
        Me.chkDiscount.Text = "10% Disscount"
        Me.chkDiscount.UseVisualStyleBackColor = True
        '
        'lblfinaltotal
        '
        Me.lblfinaltotal.AutoSize = True
        Me.lblfinaltotal.Location = New System.Drawing.Point(210, 212)
        Me.lblfinaltotal.Name = "lblfinaltotal"
        Me.lblfinaltotal.Size = New System.Drawing.Size(0, 13)
        Me.lblfinaltotal.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(316, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Beverage Selection"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(35, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Customers Name"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(29, 52)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(101, 20)
        Me.txtName.TabIndex = 8
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(606, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Quantity"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblfinaltotal)
        Me.Controls.Add(Me.chkDiscount)
        Me.Controls.Add(Me.btnOrder)
        Me.Controls.Add(Me.nudQty)
        Me.Controls.Add(Me.cboBeverage)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboBeverage As ComboBox
    Friend WithEvents nudQty As NumericUpDown
    Friend WithEvents btnOrder As Button
    Friend WithEvents chkDiscount As CheckBox
    Friend WithEvents lblfinaltotal As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label3 As Label
End Class
