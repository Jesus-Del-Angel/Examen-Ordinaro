<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.mas1 = New System.Windows.Forms.Button()
        Me.menos1 = New System.Windows.Forms.Button()
        Me.btnsubtotal = New System.Windows.Forms.Button()
        Me.btntotal = New System.Windows.Forms.Button()
        Me.btniva = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.subtotal = New System.Windows.Forms.Label()
        Me.IVA = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.total = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(122, 118)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(100, 29)
        Me.TextBox1.TabIndex = 0
        Me.TextBox1.Text = "0"
        '
        'TextBox2
        '
        Me.TextBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(169, 178)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(100, 29)
        Me.TextBox2.TabIndex = 1
        Me.TextBox2.Text = "0"
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 40.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(530, 63)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Aplicación de Tienda"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Precio:    $"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 178)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 25)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Cantidad:"
        '
        'mas1
        '
        Me.mas1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mas1.Location = New System.Drawing.Point(275, 172)
        Me.mas1.Name = "mas1"
        Me.mas1.Size = New System.Drawing.Size(48, 41)
        Me.mas1.TabIndex = 5
        Me.mas1.Text = "+1"
        Me.mas1.UseVisualStyleBackColor = True
        '
        'menos1
        '
        Me.menos1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menos1.Location = New System.Drawing.Point(115, 172)
        Me.menos1.Name = "menos1"
        Me.menos1.Size = New System.Drawing.Size(48, 41)
        Me.menos1.TabIndex = 6
        Me.menos1.Text = "-1"
        Me.menos1.UseVisualStyleBackColor = True
        '
        'btnsubtotal
        '
        Me.btnsubtotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsubtotal.Location = New System.Drawing.Point(18, 248)
        Me.btnsubtotal.Name = "btnsubtotal"
        Me.btnsubtotal.Size = New System.Drawing.Size(145, 37)
        Me.btnsubtotal.TabIndex = 7
        Me.btnsubtotal.Text = "Calcular subtotal"
        Me.btnsubtotal.UseVisualStyleBackColor = True
        '
        'btntotal
        '
        Me.btntotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btntotal.Location = New System.Drawing.Point(18, 334)
        Me.btntotal.Name = "btntotal"
        Me.btntotal.Size = New System.Drawing.Size(145, 37)
        Me.btntotal.TabIndex = 8
        Me.btntotal.Text = "Calcular total"
        Me.btntotal.UseVisualStyleBackColor = True
        '
        'btniva
        '
        Me.btniva.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btniva.Location = New System.Drawing.Point(18, 291)
        Me.btniva.Name = "btniva"
        Me.btniva.Size = New System.Drawing.Size(145, 37)
        Me.btniva.TabIndex = 9
        Me.btniva.Text = "Calcular IVA"
        Me.btniva.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(184, 256)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(118, 20)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Subtotal:         $"
        '
        'subtotal
        '
        Me.subtotal.AutoSize = True
        Me.subtotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.subtotal.Location = New System.Drawing.Point(305, 256)
        Me.subtotal.Name = "subtotal"
        Me.subtotal.Size = New System.Drawing.Size(18, 20)
        Me.subtotal.TabIndex = 11
        Me.subtotal.Text = "0"
        '
        'IVA
        '
        Me.IVA.AutoSize = True
        Me.IVA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IVA.Location = New System.Drawing.Point(305, 299)
        Me.IVA.Name = "IVA"
        Me.IVA.Size = New System.Drawing.Size(18, 20)
        Me.IVA.TabIndex = 13
        Me.IVA.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(184, 299)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 20)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "IVA(16%):       $"
        '
        'total
        '
        Me.total.AutoSize = True
        Me.total.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.total.Location = New System.Drawing.Point(305, 342)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(18, 20)
        Me.total.TabIndex = 15
        Me.total.Text = "0"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(184, 342)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(117, 20)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Total:               $"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(538, 380)
        Me.Controls.Add(Me.total)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.IVA)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.subtotal)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btniva)
        Me.Controls.Add(Me.btntotal)
        Me.Controls.Add(Me.btnsubtotal)
        Me.Controls.Add(Me.menos1)
        Me.Controls.Add(Me.mas1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents mas1 As Button
    Friend WithEvents menos1 As Button
    Friend WithEvents btnsubtotal As Button
    Friend WithEvents btntotal As Button
    Friend WithEvents btniva As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents subtotal As Label
    Friend WithEvents IVA As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents total As Label
    Friend WithEvents Label8 As Label
End Class
