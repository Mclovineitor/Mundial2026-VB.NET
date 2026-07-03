Public Class Jugador
    Public Property IdJugador As Integer
    Public Property NombreJugador As String
    Public Property Apellido As String
    Public Property Posicion As String
    Public Property Numero As Integer
    Public Property FechaNacimiento As DateTime
    Public Property IdEquipo As Integer
    Public Property FechaRegistro As DateTime
    
    Public Sub New()
    End Sub
    
    Public Sub New(id As Integer, nombre As String, apellido As String, posicion As String, numero As Integer, fechaNac As DateTime, idEquipo As Integer, fecha As DateTime)
        IdJugador = id
        NombreJugador = nombre
        Apellido = apellido
        Posicion = posicion
        Numero = numero
        FechaNacimiento = fechaNac
        IdEquipo = idEquipo
        FechaRegistro = fecha
    End Sub
End Class
