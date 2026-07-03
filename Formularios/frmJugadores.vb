Imports MySql.Data.MySqlClient

Public Class frmJugadores
    Private conexion As New ConexionBD()
    
    Private Sub frmJugadores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Registro de Jugadores"
        Me.Width = 750
        Me.Height = 600
        Me.BackColor = Color.FromArgb(240, 240, 240)
        
        CrearControles()
        CargarEquipos()
        CargarJugadores()
    End Sub
    
    Private Sub CrearControles()
        ' Título
        Dim lblTitulo As New Label()
        lblTitulo.Text = "REGISTRO DE JUGADORES"
        lblTitulo.Font = New Font("Arial", 18, FontStyle.Bold)
        lblTitulo.ForeColor = Color.FromArgb(10, 50, 100)
        lblTitulo.Top = 20
        lblTitulo.Left = 20
        Me.Controls.Add(lblTitulo)
        
        ' Panel de entrada de datos
        Dim pnlDatos As New Panel()
        pnlDatos.Name = "pnlDatos"
        pnlDatos.BorderStyle = BorderStyle.FixedSingle
        pnlDatos.Top = 70
        pnlDatos.Left = 20
        pnlDatos.Width = Me.Width - 60
        pnlDatos.Height = 210
        pnlDatos.BackColor = Color.White
        Me.Controls.Add(pnlDatos)
        
        ' Fila 1: Nombre y Apellido
        Dim lblNombre As New Label()
        lblNombre.Text = "Nombre:"
        lblNombre.Top = 10
        lblNombre.Left = 10
        pnlDatos.Controls.Add(lblNombre)
        
        Dim txtNombre As New TextBox()
        txtNombre.Name = "txtNombre"
        txtNombre.Top = 30
        txtNombre.Left = 10
        txtNombre.Width = 150
        pnlDatos.Controls.Add(txtNombre)
        
        Dim lblApellido As New Label()
        lblApellido.Text = "Apellido:"
        lblApellido.Top = 10
        lblApellido.Left = 200
        pnlDatos.Controls.Add(lblApellido)
        
        Dim txtApellido As New TextBox()
        txtApellido.Name = "txtApellido"
        txtApellido.Top = 30
        txtApellido.Left = 200
        txtApellido.Width = 150
        pnlDatos.Controls.Add(txtApellido)
        
        Dim lblEquipo As New Label()
        lblEquipo.Text = "Equipo:"
        lblEquipo.Top = 10
        lblEquipo.Left = 390
        pnlDatos.Controls.Add(lblEquipo)
        
        Dim cmbEquipo As New ComboBox()
        cmbEquipo.Name = "cmbEquipo"
        cmbEquipo.Top = 30
        cmbEquipo.Left = 390
        cmbEquipo.Width = 150
        pnlDatos.Controls.Add(cmbEquipo)
        
        ' Fila 2: Posición y Número
        Dim lblPosicion As New Label()
        lblPosicion.Text = "Posición:"
        lblPosicion.Top = 70
        lblPosicion.Left = 10
        pnlDatos.Controls.Add(lblPosicion)
        
        Dim cmbPosicion As New ComboBox()
        cmbPosicion.Name = "cmbPosicion"
        cmbPosicion.Top = 90
        cmbPosicion.Left = 10
        cmbPosicion.Width = 150
        cmbPosicion.Items.AddRange({"Portero", "Defensa", "Centrocampista", "Delantero", "Extremo"})
        pnlDatos.Controls.Add(cmbPosicion)
        
        Dim lblNumero As New Label()
        lblNumero.Text = "Número de Camiseta:"
        lblNumero.Top = 70
        lblNumero.Left = 200
        pnlDatos.Controls.Add(lblNumero)
        
        Dim txtNumero As New TextBox()
        txtNumero.Name = "txtNumero"
        txtNumero.Top = 90
        txtNumero.Left = 200
        txtNumero.Width = 150
        pnlDatos.Controls.Add(txtNumero)
        
        ' Fila 3: Fecha de Nacimiento
        Dim lblFecha As New Label()
        lblFecha.Text = "Fecha de Nacimiento:"
        lblFecha.Top = 130
        lblFecha.Left = 10
        pnlDatos.Controls.Add(lblFecha)
        
        Dim dtpFecha As New DateTimePicker()
        dtpFecha.Name = "dtpFecha"
        dtpFecha.Top = 150
        dtpFecha.Left = 10
        dtpFecha.Width = 150
        pnlDatos.Controls.Add(dtpFecha)
        
        ' Botones
        Dim btnGuardar As New Button()
        btnGuardar.Text = "Guardar"
        btnGuardar.BackColor = Color.FromArgb(0, 150, 255)
        btnGuardar.ForeColor = Color.White
        btnGuardar.Width = 100
        btnGuardar.Top = 150
        btnGuardar.Left = 200
        AddHandler btnGuardar.Click, AddressOf btnGuardar_Click
        pnlDatos.Controls.Add(btnGuardar)
        
        Dim btnLimpiar As New Button()
        btnLimpiar.Text = "Limpiar"
        btnLimpiar.BackColor = Color.FromArgb(150, 150, 150)
        btnLimpiar.ForeColor = Color.White
        btnLimpiar.Width = 100
        btnLimpiar.Top = 150
        btnLimpiar.Left = 310
        AddHandler btnLimpiar.Click, AddressOf btnLimpiar_Click
        pnlDatos.Controls.Add(btnLimpiar)
        
        ' DataGridView
        Dim dgvJugadores As New DataGridView()
        dgvJugadores.Name = "dgvJugadores"
        dgvJugadores.Top = 300
        dgvJugadores.Left = 20
        dgvJugadores.Width = Me.Width - 60
        dgvJugadores.Height = 200
        dgvJugadores.ReadOnly = True
        Me.Controls.Add(dgvJugadores)
        
        ' Botón Volver
        Dim btnVolver As New Button()
        btnVolver.Text = "Volver al Menú"
        btnVolver.BackColor = Color.FromArgb(255, 150, 0)
        btnVolver.ForeColor = Color.White
        btnVolver.Width = 150
        btnVolver.Height = 40
        btnVolver.Top = Me.Height - 80
        btnVolver.Left = (Me.Width - btnVolver.Width) \ 2
        AddHandler btnVolver.Click, AddressOf btnVolver_Click
        Me.Controls.Add(btnVolver)
    End Sub
    
    Private Sub CargarEquipos()
        Try
            conexion.AbrirConexion()
            Dim query = "SELECT IdEquipo, NombreEquipo FROM Equipos"
            Dim adapter As New MySqlDataAdapter(query, conexion.Conexion)
            Dim table As New DataTable()
            adapter.Fill(table)
            conexion.CerrarConexion()
            
            Dim cmbEquipo = Me.Controls("pnlDatos").Controls("cmbEquipo")
            cmbEquipo.DisplayMember = "NombreEquipo"
            cmbEquipo.ValueMember = "IdEquipo"
            cmbEquipo.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error al cargar equipos: " & ex.Message, "Error")
        End Try
    End Sub
    
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Dim pnl = Me.Controls("pnlDatos")
        Dim txtNombre = pnl.Controls("txtNombre")
        Dim txtApellido = pnl.Controls("txtApellido")
        Dim cmbEquipo = pnl.Controls("cmbEquipo")
        Dim cmbPosicion = pnl.Controls("cmbPosicion")
        Dim txtNumero = pnl.Controls("txtNumero")
        Dim dtpFecha = pnl.Controls("dtpFecha")
        
        ' Validación
        If String.IsNullOrEmpty(txtNombre.Text) Or String.IsNullOrEmpty(txtApellido.Text) Then
            MessageBox.Show("Por favor completa todos los campos", "Validación")
            Return
        End If
        
        Try
            conexion.AbrirConexion()
            Dim query = "INSERT INTO Jugadores (NombreJugador, Apellido, Posicion, Numero, FechaNacimiento, IdEquipo) VALUES (@nombre, @apellido, @posicion, @numero, @fecha, @equipo)"
            Dim cmd As New MySqlCommand(query, conexion.Conexion)
            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@apellido", txtApellido.Text)
            cmd.Parameters.AddWithValue("@posicion", cmbPosicion.SelectedItem)
            cmd.Parameters.AddWithValue("@numero", Integer.Parse(txtNumero.Text))
            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date)
            cmd.Parameters.AddWithValue("@equipo", cmbEquipo.SelectedValue)
            cmd.ExecuteNonQuery()
            conexion.CerrarConexion()
            
            MessageBox.Show("Jugador registrado exitosamente", "Éxito")
            CargarJugadores()
            LimpiarFormulario()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error")
        End Try
    End Sub
    
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub
    
    Private Sub LimpiarFormulario()
        Dim pnl = Me.Controls("pnlDatos")
        pnl.Controls("txtNombre").Text = ""
        pnl.Controls("txtApellido").Text = ""
        pnl.Controls("cmbPosicion").SelectedIndex = -1
        pnl.Controls("txtNumero").Text = ""
    End Sub
    
    Private Sub CargarJugadores()
        Try
            conexion.AbrirConexion()
            Dim query = "SELECT j.IdJugador, j.NombreJugador, j.Apellido, e.NombreEquipo, j.Posicion, j.Numero FROM Jugadores j INNER JOIN Equipos e ON j.IdEquipo = e.IdEquipo"
            Dim adapter As New MySqlDataAdapter(query, conexion.Conexion)
            Dim table As New DataTable()
            adapter.Fill(table)
            conexion.CerrarConexion()
            
            Me.Controls("dgvJugadores").DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error al cargar jugadores: " & ex.Message, "Error")
        End Try
    End Sub
    
    Private Sub btnVolver_Click(sender As Object, e As EventArgs)
        Dim menuPrincipal As New frmMenuPrincipal()
        menuPrincipal.Show()
        Me.Close()
    End Sub
End Class
