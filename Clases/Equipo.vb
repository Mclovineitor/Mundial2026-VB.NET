Public Class Equipo
    Public Property IdEquipo As Integer
    Public Property NombreEquipo As String
    Public Property Pais As String
    Public Property Confederacion As String
    Public Property DirectorTecnico As String
    Public Property FechaRegistro As DateTime
    
    Public Sub New()
    End Sub
    
    Public Sub New(id As Integer, nombre As String, pais As String, confederacion As String, director As String, fecha As DateTime)
        IdEquipo = id
        NombreEquipo = nombre
        Pais = pais
        Confederacion = confederacion
        DirectorTecnico = director
        FechaRegistro = fecha
    End Sub
End Class
