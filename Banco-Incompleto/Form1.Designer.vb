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
        Panel1 = New Panel()
        rbCuentaCorriente = New RadioButton()
        rbCajaAhorros = New RadioButton()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        lblDesc = New Label()
        txtNya = New TextBox()
        txtDireccion = New TextBox()
        txtDni = New TextBox()
        txtTel = New TextBox()
        txtDescubierto = New TextBox()
        btnAlta = New Button()
        btnCancelar = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Yellow
        Panel1.Controls.Add(rbCuentaCorriente)
        Panel1.Controls.Add(rbCajaAhorros)
        Panel1.Controls.Add(Label1)
        Panel1.ForeColor = Color.ForestGreen
        Panel1.Location = New Point(1, -3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(517, 72)
        Panel1.TabIndex = 0
        ' 
        ' rbCuentaCorriente
        ' 
        rbCuentaCorriente.AutoSize = True
        rbCuentaCorriente.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbCuentaCorriente.ForeColor = Color.Red
        rbCuentaCorriente.Location = New Point(291, 28)
        rbCuentaCorriente.Name = "rbCuentaCorriente"
        rbCuentaCorriente.Size = New Size(174, 29)
        rbCuentaCorriente.TabIndex = 1
        rbCuentaCorriente.TabStop = True
        rbCuentaCorriente.Text = "Cuenta Corriente"
        rbCuentaCorriente.UseVisualStyleBackColor = True
        ' 
        ' rbCajaAhorros
        ' 
        rbCajaAhorros.AutoSize = True
        rbCajaAhorros.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbCajaAhorros.Location = New Point(59, 28)
        rbCajaAhorros.Name = "rbCajaAhorros"
        rbCajaAhorros.Size = New Size(165, 29)
        rbCajaAhorros.TabIndex = 0
        rbCajaAhorros.TabStop = True
        rbCajaAhorros.Text = "Caja de Ahorros"
        rbCajaAhorros.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(98, 15)
        Label1.TabIndex = 0
        Label1.Text = "TIPO DE CUENTA"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.Location = New Point(80, 115)
        Label2.Name = "Label2"
        Label2.Size = New Size(141, 21)
        Label2.TabIndex = 1
        Label2.Text = "Nombre y Apellido"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.Location = New Point(80, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(75, 21)
        Label3.TabIndex = 2
        Label3.Text = "Dirección"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.Location = New Point(80, 190)
        Label4.Name = "Label4"
        Label4.Size = New Size(37, 21)
        Label4.TabIndex = 3
        Label4.Text = "DNI"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.Location = New Point(80, 232)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 21)
        Label5.TabIndex = 4
        Label5.Text = "Teléfono"
        ' 
        ' lblDesc
        ' 
        lblDesc.AutoSize = True
        lblDesc.Font = New Font("Segoe UI", 12F)
        lblDesc.Location = New Point(80, 275)
        lblDesc.Name = "lblDesc"
        lblDesc.Size = New Size(118, 21)
        lblDesc.TabIndex = 5
        lblDesc.Text = "Descubierto    $"
        lblDesc.Visible = False
        ' 
        ' txtNya
        ' 
        txtNya.Location = New Point(282, 115)
        txtNya.Name = "txtNya"
        txtNya.Size = New Size(150, 23)
        txtNya.TabIndex = 6
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Location = New Point(282, 154)
        txtDireccion.Name = "txtDireccion"
        txtDireccion.Size = New Size(150, 23)
        txtDireccion.TabIndex = 7
        ' 
        ' txtDni
        ' 
        txtDni.Location = New Point(282, 190)
        txtDni.Name = "txtDni"
        txtDni.Size = New Size(150, 23)
        txtDni.TabIndex = 8
        ' 
        ' txtTel
        ' 
        txtTel.Location = New Point(282, 232)
        txtTel.Name = "txtTel"
        txtTel.Size = New Size(150, 23)
        txtTel.TabIndex = 9
        ' 
        ' txtDescubierto
        ' 
        txtDescubierto.Location = New Point(282, 277)
        txtDescubierto.Name = "txtDescubierto"
        txtDescubierto.Size = New Size(150, 23)
        txtDescubierto.TabIndex = 10
        txtDescubierto.Visible = False
        ' 
        ' btnAlta
        ' 
        btnAlta.Location = New Point(88, 327)
        btnAlta.Name = "btnAlta"
        btnAlta.Size = New Size(110, 39)
        btnAlta.TabIndex = 11
        btnAlta.Text = "Alta Cliente"
        btnAlta.UseVisualStyleBackColor = True
        ' 
        ' btnCancelar
        ' 
        btnCancelar.Location = New Point(310, 327)
        btnCancelar.Name = "btnCancelar"
        btnCancelar.Size = New Size(110, 39)
        btnCancelar.TabIndex = 12
        btnCancelar.Text = "Cancelar"
        btnCancelar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveBorder
        ClientSize = New Size(518, 378)
        Controls.Add(btnCancelar)
        Controls.Add(btnAlta)
        Controls.Add(txtDescubierto)
        Controls.Add(txtTel)
        Controls.Add(txtDni)
        Controls.Add(txtDireccion)
        Controls.Add(txtNya)
        Controls.Add(lblDesc)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Name = "Form1"
        Text = "Datos"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents rbCuentaCorriente As RadioButton
    Friend WithEvents rbCajaAhorros As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDesc As Label
    Friend WithEvents txtNya As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtDni As TextBox
    Friend WithEvents txtTel As TextBox
    Friend WithEvents txtDescubierto As TextBox
    Friend WithEvents btnAlta As Button
    Friend WithEvents btnCancelar As Button

End Class
