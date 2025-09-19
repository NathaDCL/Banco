Public Class Form1
    Dim cta As Cuenta
    Private Sub rbCajaAhorros_CheckedChanged(sender As Object, e As EventArgs) Handles rbCajaAhorros.CheckedChanged
        If rbCajaAhorros.Checked = True Then
            lblDesc.Visible = False
            txtDescubierto.Visible = False
        End If
    End Sub

    Private Sub rbCuentaCorriente_CheckedChanged(sender As Object, e As EventArgs) Handles rbCuentaCorriente.CheckedChanged
        If rbCuentaCorriente.Checked = True Then
            lblDesc.Visible = True
            txtDescubierto.Visible = True
        End If
    End Sub

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If (txtNya.Text = "" Or txtDireccion.Text = "" Or txtDni.Text = "" Or txtTel.Text = "" Or Val(txtDescubierto.Text) < 0) Then
            MsgBox("Error, datos incorrectos o faltantes", vbOKOnly + vbExclamation)
        Else
            If rbCajaAhorros.Checked = True Then
                cta = New Cuenta(cta._dni, txtNya.Text, txtDireccion.Text, txtDni.Text, txtTel.Text, "A", 0, cta._saldo)
            End If
            If rbCuentaCorriente.Checked = True Then
                cta = New Cuenta(cta._dni, txtNya.Text, txtDireccion.Text, txtDni.Text, txtTel.Text, "C", Val(txtDescubierto.Text), cta._saldo)
            End If
            MsgBox(cta.Datos())

        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        End
    End Sub
End Class
