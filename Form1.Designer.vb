<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        txtName = New TextBox()
        lblName = New Label()
        txtQty = New TextBox()
        lblQty = New Label()
        rbSmall = New RadioButton()
        rbMedium = New RadioButton()
        rbLarge = New RadioButton()
        rbNata = New RadioButton()
        rbPearls = New RadioButton()
        rbNone = New RadioButton()
        rbCheese = New RadioButton()
        lblTitle = New Label()
        btnSubtrQnt = New Button()
        btnAddQnt = New Button()
        grpSize = New GroupBox()
        grpAddon = New GroupBox()
        btnCompute = New Button()
        btnExit = New Button()
        btnClear = New Button()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label12 = New Label()
        lblResName = New Label()
        Label14 = New Label()
        Label16 = New Label()
        Label18 = New Label()
        Label20 = New Label()
        Label22 = New Label()
        lblResSize = New Label()
        lblResQty = New Label()
        lblResAddon = New Label()
        lblResTotal = New Label()
        lblResUnit = New Label()
        grpSize.SuspendLayout()
        grpAddon.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtName
        ' 
        txtName.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtName.Location = New Point(594, 87)
        txtName.Margin = New Padding(4, 3, 4, 3)
        txtName.Name = "txtName"
        txtName.Size = New Size(165, 22)
        txtName.TabIndex = 0
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Inter", 9F)
        lblName.Location = New Point(474, 90)
        lblName.Margin = New Padding(4, 0, 4, 0)
        lblName.Name = "lblName"
        lblName.Size = New Size(104, 17)
        lblName.TabIndex = 1
        lblName.Text = "Customer Name:"
        ' 
        ' txtQty
        ' 
        txtQty.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtQty.Location = New Point(629, 152)
        txtQty.Margin = New Padding(4, 3, 4, 3)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(100, 22)
        txtQty.TabIndex = 2
        txtQty.Text = "0"
        txtQty.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblQty
        ' 
        lblQty.AutoSize = True
        lblQty.Font = New Font("Inter", 9F)
        lblQty.Location = New Point(496, 155)
        lblQty.Margin = New Padding(4, 0, 4, 0)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(59, 17)
        lblQty.TabIndex = 3
        lblQty.Text = "Quantity:"
        ' 
        ' rbSmall
        ' 
        rbSmall.AutoSize = True
        rbSmall.Font = New Font("Inter", 9F)
        rbSmall.Location = New Point(6, 24)
        rbSmall.Margin = New Padding(4, 3, 4, 3)
        rbSmall.Name = "rbSmall"
        rbSmall.Size = New Size(92, 21)
        rbSmall.TabIndex = 6
        rbSmall.TabStop = True
        rbSmall.Tag = "Small,49"
        rbSmall.Text = "Small (₱49)"
        rbSmall.UseVisualStyleBackColor = True
        ' 
        ' rbMedium
        ' 
        rbMedium.AutoSize = True
        rbMedium.Font = New Font("Inter", 9F)
        rbMedium.Location = New Point(6, 53)
        rbMedium.Margin = New Padding(4, 3, 4, 3)
        rbMedium.Name = "rbMedium"
        rbMedium.Size = New Size(105, 21)
        rbMedium.TabIndex = 7
        rbMedium.TabStop = True
        rbMedium.Tag = "Medium,69"
        rbMedium.Text = "Medium (₱69)"
        rbMedium.UseVisualStyleBackColor = True
        ' 
        ' rbLarge
        ' 
        rbLarge.AutoSize = True
        rbLarge.Font = New Font("Inter", 9F)
        rbLarge.Location = New Point(6, 84)
        rbLarge.Margin = New Padding(4, 3, 4, 3)
        rbLarge.Name = "rbLarge"
        rbLarge.Size = New Size(92, 21)
        rbLarge.TabIndex = 8
        rbLarge.TabStop = True
        rbLarge.Tag = "Large,89"
        rbLarge.Text = "Large (₱89)"
        rbLarge.UseVisualStyleBackColor = True
        ' 
        ' rbNata
        ' 
        rbNata.AutoSize = True
        rbNata.Font = New Font("Inter", 9F)
        rbNata.Location = New Point(9, 86)
        rbNata.Margin = New Padding(4, 3, 4, 3)
        rbNata.Name = "rbNata"
        rbNata.Size = New Size(143, 21)
        rbNata.TabIndex = 11
        rbNata.TabStop = True
        rbNata.Tag = "Nata de Coco,10"
        rbNata.Text = "Nata de Coco (+₱10)"
        rbNata.UseVisualStyleBackColor = True
        ' 
        ' rbPearls
        ' 
        rbPearls.AutoSize = True
        rbPearls.Font = New Font("Inter", 9F)
        rbPearls.Location = New Point(9, 55)
        rbPearls.Margin = New Padding(4, 3, 4, 3)
        rbPearls.Name = "rbPearls"
        rbPearls.Size = New Size(99, 21)
        rbPearls.TabIndex = 10
        rbPearls.TabStop = True
        rbPearls.Tag = "Pearls,10"
        rbPearls.Text = "Pearls(+₱10)"
        rbPearls.UseVisualStyleBackColor = True
        ' 
        ' rbNone
        ' 
        rbNone.AutoSize = True
        rbNone.Font = New Font("Inter", 9F)
        rbNone.Location = New Point(9, 24)
        rbNone.Margin = New Padding(4, 3, 4, 3)
        rbNone.Name = "rbNone"
        rbNone.Size = New Size(83, 21)
        rbNone.TabIndex = 9
        rbNone.TabStop = True
        rbNone.Tag = "None,0"
        rbNone.Text = "None (₱0)"
        rbNone.UseVisualStyleBackColor = True
        ' 
        ' rbCheese
        ' 
        rbCheese.AutoSize = True
        rbCheese.Font = New Font("Inter", 9F)
        rbCheese.Location = New Point(9, 117)
        rbCheese.Margin = New Padding(4, 3, 4, 3)
        rbCheese.Name = "rbCheese"
        rbCheese.Size = New Size(153, 21)
        rbCheese.TabIndex = 12
        rbCheese.TabStop = True
        rbCheese.Tag = "Cream Cheese,20"
        rbCheese.Text = "Cream Cheese (+₱20)"
        rbCheese.UseVisualStyleBackColor = True
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.FromArgb(CByte(101), CByte(148), CByte(177))
        lblTitle.BorderStyle = BorderStyle.FixedSingle
        lblTitle.Font = New Font("Inter", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(0, 0)
        lblTitle.Margin = New Padding(4, 0, 4, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(800, 46)
        lblTitle.TabIndex = 13
        lblTitle.Text = "MILK TEA ORDERING SYSTEM"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnSubtrQnt
        ' 
        btnSubtrQnt.BackColor = Color.White
        btnSubtrQnt.Font = New Font("Century Gothic", 9F)
        btnSubtrQnt.Location = New Point(663, 180)
        btnSubtrQnt.Margin = New Padding(4, 3, 4, 3)
        btnSubtrQnt.Name = "btnSubtrQnt"
        btnSubtrQnt.Size = New Size(29, 27)
        btnSubtrQnt.TabIndex = 15
        btnSubtrQnt.Text = "-"
        btnSubtrQnt.UseVisualStyleBackColor = False
        ' 
        ' btnAddQnt
        ' 
        btnAddQnt.BackColor = Color.White
        btnAddQnt.Font = New Font("Century Gothic", 9F)
        btnAddQnt.Location = New Point(663, 121)
        btnAddQnt.Margin = New Padding(4, 3, 4, 3)
        btnAddQnt.Name = "btnAddQnt"
        btnAddQnt.Size = New Size(29, 27)
        btnAddQnt.TabIndex = 16
        btnAddQnt.Text = "+"
        btnAddQnt.UseVisualStyleBackColor = False
        ' 
        ' grpSize
        ' 
        grpSize.Controls.Add(rbSmall)
        grpSize.Controls.Add(rbMedium)
        grpSize.Controls.Add(rbLarge)
        grpSize.Location = New Point(33, 69)
        grpSize.Margin = New Padding(4, 3, 4, 3)
        grpSize.Name = "grpSize"
        grpSize.Padding = New Padding(4, 3, 4, 3)
        grpSize.Size = New Size(200, 114)
        grpSize.TabIndex = 17
        grpSize.TabStop = False
        grpSize.Text = "Cup Size"
        ' 
        ' grpAddon
        ' 
        grpAddon.Controls.Add(rbNone)
        grpAddon.Controls.Add(rbPearls)
        grpAddon.Controls.Add(rbNata)
        grpAddon.Controls.Add(rbCheese)
        grpAddon.Location = New Point(254, 67)
        grpAddon.Margin = New Padding(4, 3, 4, 3)
        grpAddon.Name = "grpAddon"
        grpAddon.Padding = New Padding(4, 3, 4, 3)
        grpAddon.Size = New Size(200, 156)
        grpAddon.TabIndex = 18
        grpAddon.TabStop = False
        grpAddon.Text = "Add-On"
        ' 
        ' btnCompute
        ' 
        btnCompute.BackColor = Color.FromArgb(CByte(197), CByte(216), CByte(157))
        btnCompute.FlatStyle = FlatStyle.Flat
        btnCompute.Font = New Font("Inter", 14.25F)
        btnCompute.ForeColor = Color.WhiteSmoke
        btnCompute.Location = New Point(39, 261)
        btnCompute.Margin = New Padding(4, 3, 4, 3)
        btnCompute.Name = "btnCompute"
        btnCompute.Size = New Size(231, 38)
        btnCompute.TabIndex = 19
        btnCompute.Text = "Compute"
        btnCompute.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(234), CByte(123), CByte(123))
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Font = New Font("Inter", 14.25F)
        btnExit.ForeColor = Color.WhiteSmoke
        btnExit.Location = New Point(517, 261)
        btnExit.Margin = New Padding(4, 3, 4, 3)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(231, 38)
        btnExit.TabIndex = 20
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(255), CByte(116), CByte(68))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Inter", 14.25F)
        btnClear.ForeColor = Color.WhiteSmoke
        btnClear.Location = New Point(278, 261)
        btnClear.Margin = New Padding(4, 3, 4, 3)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(231, 38)
        btnClear.TabIndex = 21
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.FromArgb(CByte(221), CByte(174), CByte(211))
        Label4.BorderStyle = BorderStyle.FixedSingle
        Label4.Font = New Font("Inter SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(0, 313)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(800, 46)
        Label4.TabIndex = 22
        Label4.Text = "ORDER SUMMARY"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(39, 380)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(72, 18)
        Label5.TabIndex = 24
        Label5.Text = "Customer:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(39, 409)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(67, 18)
        Label6.TabIndex = 25
        Label6.Text = "Cup Size:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(39, 438)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(61, 18)
        Label7.TabIndex = 26
        Label7.Text = "Add-On:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(39, 469)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(63, 18)
        Label8.TabIndex = 27
        Label8.Text = "Quantity:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(39, 499)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(72, 18)
        Label9.TabIndex = 28
        Label9.Text = "Unit Price:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Inter", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(39, 543)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(62, 22)
        Label10.TabIndex = 29
        Label10.Text = "TOTAL:"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(219, 381)
        Label12.Name = "Label12"
        Label12.Size = New Size(143, 17)
        Label12.TabIndex = 31
        Label12.Text = "                                             "
        ' 
        ' lblResName
        ' 
        lblResName.BackColor = Color.Transparent
        lblResName.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResName.Location = New Point(219, 380)
        lblResName.Name = "lblResName"
        lblResName.Size = New Size(143, 16)
        lblResName.TabIndex = 32
        lblResName.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(219, 410)
        Label14.Name = "Label14"
        Label14.Size = New Size(143, 17)
        Label14.TabIndex = 33
        Label14.Text = "                                             "
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.BackColor = Color.Transparent
        Label16.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(219, 470)
        Label16.Name = "Label16"
        Label16.Size = New Size(143, 17)
        Label16.TabIndex = 37
        Label16.Text = "                                             "
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(219, 441)
        Label18.Name = "Label18"
        Label18.Size = New Size(143, 17)
        Label18.TabIndex = 35
        Label18.Text = "                                             "
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.BackColor = Color.Transparent
        Label20.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(219, 545)
        Label20.Name = "Label20"
        Label20.Size = New Size(143, 17)
        Label20.TabIndex = 41
        Label20.Text = "                                             "
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.BackColor = Color.Transparent
        Label22.Font = New Font("Inter", 9F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(219, 501)
        Label22.Name = "Label22"
        Label22.Size = New Size(143, 17)
        Label22.TabIndex = 39
        Label22.Text = "                                             "
        ' 
        ' lblResSize
        ' 
        lblResSize.BackColor = Color.Transparent
        lblResSize.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResSize.Location = New Point(219, 409)
        lblResSize.Name = "lblResSize"
        lblResSize.Size = New Size(143, 16)
        lblResSize.TabIndex = 47
        lblResSize.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblResQty
        ' 
        lblResQty.BackColor = Color.Transparent
        lblResQty.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResQty.Location = New Point(219, 469)
        lblResQty.Name = "lblResQty"
        lblResQty.Size = New Size(143, 16)
        lblResQty.TabIndex = 49
        lblResQty.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblResAddon
        ' 
        lblResAddon.BackColor = Color.Transparent
        lblResAddon.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResAddon.Location = New Point(219, 440)
        lblResAddon.Name = "lblResAddon"
        lblResAddon.Size = New Size(143, 16)
        lblResAddon.TabIndex = 48
        lblResAddon.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblResTotal
        ' 
        lblResTotal.BackColor = Color.Transparent
        lblResTotal.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResTotal.Location = New Point(219, 544)
        lblResTotal.Name = "lblResTotal"
        lblResTotal.Size = New Size(143, 16)
        lblResTotal.TabIndex = 51
        lblResTotal.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblResUnit
        ' 
        lblResUnit.BackColor = Color.Transparent
        lblResUnit.Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResUnit.Location = New Point(219, 500)
        lblResUnit.Name = "lblResUnit"
        lblResUnit.Size = New Size(143, 16)
        lblResUnit.TabIndex = 50
        lblResUnit.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(800, 629)
        Controls.Add(lblResTotal)
        Controls.Add(lblResUnit)
        Controls.Add(lblResQty)
        Controls.Add(lblResAddon)
        Controls.Add(lblResSize)
        Controls.Add(Label20)
        Controls.Add(Label22)
        Controls.Add(Label16)
        Controls.Add(Label18)
        Controls.Add(Label14)
        Controls.Add(lblResName)
        Controls.Add(Label12)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(btnClear)
        Controls.Add(btnExit)
        Controls.Add(btnCompute)
        Controls.Add(grpAddon)
        Controls.Add(grpSize)
        Controls.Add(btnAddQnt)
        Controls.Add(btnSubtrQnt)
        Controls.Add(lblTitle)
        Controls.Add(lblQty)
        Controls.Add(txtQty)
        Controls.Add(lblName)
        Controls.Add(txtName)
        Font = New Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ForeColor = SystemColors.ControlText
        Margin = New Padding(4, 3, 4, 3)
        Name = "Form1"
        Text = "Milk Tea Ordering System"
        grpSize.ResumeLayout(False)
        grpSize.PerformLayout()
        grpAddon.ResumeLayout(False)
        grpAddon.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtName As TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents lblQty As Label
    Friend WithEvents rbSmall As RadioButton
    Friend WithEvents rbMedium As RadioButton
    Friend WithEvents rbLarge As RadioButton
    Friend WithEvents rbNata As RadioButton
    Friend WithEvents rbPearls As RadioButton
    Friend WithEvents rbNone As RadioButton
    Friend WithEvents rbCheese As RadioButton
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnSubtrQnt As Button
    Friend WithEvents btnAddQnt As Button
    Friend WithEvents grpSize As GroupBox
    Friend WithEvents grpAddon As GroupBox
    Friend WithEvents btnCompute As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblResName As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents lblResSize As Label
    Friend WithEvents lblResQty As Label
    Friend WithEvents lblResAddon As Label
    Friend WithEvents lblResTotal As Label
    Friend WithEvents lblResUnit As Label

End Class
