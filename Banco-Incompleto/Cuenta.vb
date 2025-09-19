Public Class Cuenta
    Private id As Integer
    Private nya As String
    Private direccion As String
    Private dni As String
    Private telefono As String
    Private tc As Char
    Private descubierto As Integer
    Private saldo As Integer

    Public Property _Id As Integer
        Get
            Return id
        End Get
        Set(value As Integer)

            id = id + 1



        End Set
    End Property
    Public Property _nya As String
        Get
            Return nya
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Then
                MsgBox("Error con el nombre y apellido")
            Else
                nya = value
            End If
        End Set
    End Property
    Public Property _direccion As String
        Get
            Return direccion
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Then
                MsgBox("Error con la direccion")
            Else
                direccion = value
            End If
        End Set
    End Property
    Public Property _dni As String
        Get
            Return dni
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Then
                MsgBox("Error con el dni")
            Else
                dni = value
            End If
        End Set
    End Property
    Public Property _tel As String
        Get
            Return telefono
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Then
                MsgBox("Error con el telefono")
            Else
                telefono = value
            End If
        End Set
    End Property
    Public Property _tc As String
        Get
            Return tc
        End Get
        Set(value As String)
            If value <> "A" And value <> "C" Then
                MsgBox("Error con el tipo de cuenta")
            Else
                tc = value
            End If
        End Set
    End Property
    Public Property _descubierto As Integer
        Get
            Return descubierto
        End Get
        Set(value As Integer)

            descubierto = value



        End Set
    End Property
    Public Property _saldo As Integer
        Get
            Return saldo
        End Get
        Set(value As Integer)

            saldo = value



        End Set
    End Property
    Public Sub New()

    End Sub
    Public Sub New(id As Integer, nya As String, direccion As String, dni As String, telefono As String, tc As Char, descubierto As Integer, saldo As Integer)

        Me._Id = id
        Me._nya = nya
        Me._direccion = direccion
        Me._dni = dni
        Me._tel = telefono
        Me._tc = tc
        Me._descubierto = descubierto
        Me._saldo = saldo

    End Sub
    Public Function Datos()
        Dim dato As String
        dato = "Id " & id & " " & nya & " - " & direccion & " - " & telefono & " - " & " Tipo Cta " & tc
        Return dato
    End Function
    Public Sub Depositar(monto As Integer)
        saldo = saldo + monto
    End Sub
    Public Function Extraer(monto As Integer)
        If saldo < monto Then
            Return False
        Else
            saldo = saldo - monto
            Return True
        End If
    End Function
    Public Function Extraer()
        If (saldo <= 0) Then
            Return False
        Else
            saldo = 0
            Return True
        End If
    End Function
End Class
