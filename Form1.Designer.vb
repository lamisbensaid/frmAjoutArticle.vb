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
        lblcode = New Label()
        lblesignation = New Label()
        lblprix = New Label()
        lblquantite = New Label()
        txtdesignation = New TextBox()
        txtcode = New TextBox()
        txtprix = New TextBox()
        txtquantite = New TextBox()
        btnajouter = New Button()
        btncalcul = New Button()
        btnannuler = New Button()
        lblajout = New Label()
        SuspendLayout()
        ' 
        ' lblcode
        ' 
        lblcode.AutoSize = True
        lblcode.Font = New Font("Broadway", 21.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblcode.ForeColor = SystemColors.ActiveCaption
        lblcode.Location = New Point(-4, 97)
        lblcode.Name = "lblcode"
        lblcode.Size = New Size(97, 32)
        lblcode.TabIndex = 0
        lblcode.Text = "code:"
        ' 
        ' lblesignation
        ' 
        lblesignation.AutoSize = True
        lblesignation.Font = New Font("Broadway", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblesignation.ForeColor = SystemColors.ActiveCaption
        lblesignation.Location = New Point(-4, 160)
        lblesignation.Name = "lblesignation"
        lblesignation.Size = New Size(173, 27)
        lblesignation.TabIndex = 1
        lblesignation.Text = "designation:"
        ' 
        ' lblprix
        ' 
        lblprix.AutoSize = True
        lblprix.Font = New Font("Broadway", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblprix.ForeColor = SystemColors.ActiveCaption
        lblprix.Location = New Point(-4, 219)
        lblprix.Name = "lblprix"
        lblprix.Size = New Size(87, 31)
        lblprix.TabIndex = 2
        lblprix.Text = "prix:"
        ' 
        ' lblquantite
        ' 
        lblquantite.AutoSize = True
        lblquantite.Font = New Font("Broadway", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblquantite.ForeColor = SystemColors.ActiveCaption
        lblquantite.Location = New Point(-4, 265)
        lblquantite.Name = "lblquantite"
        lblquantite.Size = New Size(153, 31)
        lblquantite.TabIndex = 3
        lblquantite.Text = "quantite:"
        ' 
        ' txtdesignation
        ' 
        txtdesignation.Location = New Point(175, 164)
        txtdesignation.Name = "txtdesignation"
        txtdesignation.Size = New Size(127, 23)
        txtdesignation.TabIndex = 4
        ' 
        ' txtcode
        ' 
        txtcode.Location = New Point(175, 107)
        txtcode.Name = "txtcode"
        txtcode.Size = New Size(127, 23)
        txtcode.TabIndex = 5
        ' 
        ' txtprix
        ' 
        txtprix.Location = New Point(175, 219)
        txtprix.Name = "txtprix"
        txtprix.Size = New Size(127, 23)
        txtprix.TabIndex = 6
        ' 
        ' txtquantite
        ' 
        txtquantite.Location = New Point(175, 275)
        txtquantite.Name = "txtquantite"
        txtquantite.Size = New Size(127, 23)
        txtquantite.TabIndex = 7
        ' 
        ' btnajouter
        ' 
        btnajouter.BackColor = SystemColors.ActiveCaption
        btnajouter.Font = New Font("Broadway", 20.25F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnajouter.ForeColor = SystemColors.ButtonHighlight
        btnajouter.Location = New Point(370, 87)
        btnajouter.Name = "btnajouter"
        btnajouter.Size = New Size(182, 52)
        btnajouter.TabIndex = 8
        btnajouter.Text = "ajouter"
        btnajouter.UseVisualStyleBackColor = False
        ' 
        ' btncalcul
        ' 
        btncalcul.BackColor = SystemColors.ActiveCaption
        btncalcul.Font = New Font("Broadway", 20.25F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btncalcul.ForeColor = SystemColors.ButtonHighlight
        btncalcul.Location = New Point(370, 164)
        btncalcul.Name = "btncalcul"
        btncalcul.Size = New Size(182, 48)
        btncalcul.TabIndex = 9
        btncalcul.Text = "calcul total"
        btncalcul.UseVisualStyleBackColor = False
        ' 
        ' btnannuler
        ' 
        btnannuler.BackColor = SystemColors.ActiveCaption
        btnannuler.Font = New Font("Broadway", 21.75F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnannuler.ForeColor = SystemColors.ButtonHighlight
        btnannuler.Location = New Point(370, 232)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(182, 44)
        btnannuler.TabIndex = 2
        btnannuler.Text = "annuler"
        btnannuler.UseVisualStyleBackColor = False
        ' 
        ' lblajout
        ' 
        lblajout.AutoSize = True
        lblajout.Font = New Font("Gill Sans Ultra Bold", 26.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblajout.ForeColor = SystemColors.ActiveCaption
        lblajout.Location = New Point(201, 18)
        lblajout.Name = "lblajout"
        lblajout.Size = New Size(373, 49)
        lblajout.TabIndex = 10
        lblajout.Text = "Ajout un article"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblajout)
        Controls.Add(btnannuler)
        Controls.Add(btncalcul)
        Controls.Add(btnajouter)
        Controls.Add(txtquantite)
        Controls.Add(txtprix)
        Controls.Add(txtcode)
        Controls.Add(txtdesignation)
        Controls.Add(lblquantite)
        Controls.Add(lblprix)
        Controls.Add(lblesignation)
        Controls.Add(lblcode)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblcode As Label
    Friend WithEvents lblesignation As Label
    Friend WithEvents lblprix As Label
    Friend WithEvents lblquantite As Label
    Friend WithEvents txtdesignation As TextBox
    Friend WithEvents txtcode As TextBox
    Friend WithEvents txtprix As TextBox
    Friend WithEvents txtquantite As TextBox
    Friend WithEvents btnajouter As Button
    Friend WithEvents btncalcul As Button
    Friend WithEvents btnannuler As Button
    Friend WithEvents lblajout As Label

End Class
