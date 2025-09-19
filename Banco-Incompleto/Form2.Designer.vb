<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Panel1 = New Panel()
        lblSaldo = New Label()
        Label2 = New Label()
        Panel2 = New Panel()
        txtImporte = New TextBox()
        Label1 = New Label()
        btnCerrarCuenta = New Button()
        BtnSalir = New Button()
        btnExtraccion = New Button()
        btnDeposito = New Button()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Panel1.Controls.Add(lblSaldo)
        Panel1.Controls.Add(Label2)
        Panel1.Location = New Point(104, 52)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(352, 67)
        Panel1.TabIndex = 0
        ' 
        ' lblSaldo
        ' 
        lblSaldo.AutoSize = True
        lblSaldo.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSaldo.ForeColor = Color.Yellow
        lblSaldo.Location = New Point(228, 15)
        lblSaldo.Name = "lblSaldo"
        lblSaldo.Size = New Size(0, 37)
        lblSaldo.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(33, 15)
        Label2.Name = "Label2"
        Label2.Size = New Size(155, 37)
        Label2.TabIndex = 0
        Label2.Text = "Saldo        $"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ActiveCaption
        Panel2.Controls.Add(txtImporte)
        Panel2.Controls.Add(Label1)
        Panel2.Location = New Point(104, 140)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(231, 115)
        Panel2.TabIndex = 1
        ' 
        ' txtImporte
        ' 
        txtImporte.Location = New Point(48, 63)
        txtImporte.Name = "txtImporte"
        txtImporte.Size = New Size(140, 23)
        txtImporte.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(71, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(88, 21)
        Label1.TabIndex = 0
        Label1.Text = "Importe  $"
        ' 
        ' btnCerrarCuenta
        ' 
        btnCerrarCuenta.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        btnCerrarCuenta.Location = New Point(104, 273)
        btnCerrarCuenta.Name = "btnCerrarCuenta"
        btnCerrarCuenta.Size = New Size(231, 41)
        btnCerrarCuenta.TabIndex = 2
        btnCerrarCuenta.Text = "Cerrar Cuenta"
        btnCerrarCuenta.UseVisualStyleBackColor = False
        ' 
        ' BtnSalir
        ' 
        BtnSalir.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        BtnSalir.Location = New Point(358, 273)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(98, 41)
        BtnSalir.TabIndex = 3
        BtnSalir.Text = "Salir"
        BtnSalir.UseVisualStyleBackColor = False
        ' 
        ' btnExtraccion
        ' 
        btnExtraccion.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        btnExtraccion.Location = New Point(358, 203)
        btnExtraccion.Name = "btnExtraccion"
        btnExtraccion.Size = New Size(98, 41)
        btnExtraccion.TabIndex = 4
        btnExtraccion.Text = "Extracción"
        btnExtraccion.UseVisualStyleBackColor = False
        ' 
        ' btnDeposito
        ' 
        btnDeposito.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        btnDeposito.Location = New Point(358, 140)
        btnDeposito.Name = "btnDeposito"
        btnDeposito.Size = New Size(98, 41)
        btnDeposito.TabIndex = 5
        btnDeposito.Text = "Depósito"
        btnDeposito.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(559, 450)
        Controls.Add(btnDeposito)
        Controls.Add(btnExtraccion)
        Controls.Add(BtnSalir)
        Controls.Add(btnCerrarCuenta)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Form2"
        Text = "Operaciones"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCerrarCuenta As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents btnExtraccion As Button
    Friend WithEvents btnDeposito As Button
    Friend WithEvents lblSaldo As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtImporte As TextBox
End Class
