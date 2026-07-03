Imports MySql.Data.MySqlClient

Public Class ConexionBD
    Public Conexion As MySqlConnection
    
    ' Configura estos datos según tu servidor MySQL
    Private servidor As String = "localhost"
    Private usuario As String = "root"
    Private contrasena As String = "" ' Deja vacío si no tienes contraseña
    Private baseDatos As String = "mundial2026"
    
    Public Sub New()
        Dim cadenaConexion As String = String.Format("Server={0};User Id={1};Password={2};Database={3}", servidor, usuario, contrasena, baseDatos)
        Conexion = New MySqlConnection(cadenaConexion)
    End Sub
    
    Public Sub AbrirConexion()
        Try
            If Conexion.State = ConnectionState.Closed Then
                Conexion.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al conectar a la base de datos: " & ex.Message, "Error de Conexión")
        End Try
    End Sub
    
    Public Sub CerrarConexion()
        Try
            If Conexion.State = ConnectionState.Open Then
                Conexion.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cerrar la conexión: " & ex.Message, "Error")
        End Try
    End Sub
End Class
