Imports MySql.Data.MySqlClient

Public Class frmEquipos
    Private conexion As New ConexionBD()
    
    Private Sub frmEquipos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Registro de Equipos"
        Me.Width = 700
        Me.Height = 550
        Me.BackColor = Color.FromArgb(240, 240, 240)
        
        CrearControles()
        CargarEquipos()
    End Sub
    
    Private Sub CrearControles()
        ' Título
        Dim lblTitulo As New Label()
        lblTitulo.Text = "REGISTRO DE EQUIPOS"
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
        pnlDatos.Height = 180
        pnlDatos.BackColor = Color.White
        Me.Controls.Add(pnlDatos)
        
        ' Etiqueta y TextBox para Nombre del Equipo
        Dim lblNombre As New Label()
        lblNombre.Text = "Nombre del Equipo:"
        lblNombre.Top = 10
        lblNombre.Left = 10
        pnlDatos.Controls.Add(lblNombre)
        
        Dim txtNombre As New TextBox()
        txtNombre.Name = "txtNombre"
        txtNombre.Top = 30
        txtNombre.Left = 10
        txtNombre.Width = 200
        pnlDatos.Controls.Add(txtNombre)
        
        ' Etiqueta y TextBox para País
        Dim lblPais As New Label()
        lblPais.Text = "País:"
        lblPais.Top = 10
        lblPais.Left = 250
        pnlDatos.Controls.Add(lblPais)
        
        Dim txtPais As New TextBox()
        txtPais.Name = "txtPais"
        txtPais.Top = 30
        txtPais.Left = 250
        txtPais.Width = 200
        pnlDatos.Controls.Add(txtPais)
        
        ' Etiqueta y ComboBox para Confederación
        Dim lblConfederacion As New Label()
        lblConfederacion.Text = "Confederación:"
        lblConfederacion.Top = 70
        lblConfederacion.Left = 10
        pnlDatos.Controls.Add(lblConfederacion)
        
        Dim cmbConfederacion As New ComboBox()
        cmbConfederacion.Name = "cmbConfederacion"
        cmbConfederacion.Top = 90
        cmbConfederacion.Left = 10
        cmbConfederacion.Width = 200
        cmbConfederacion.Items.AddRange({"UEFA", "CONMEBOL", "CAF", "AFC", "CONCACAF", "OFC"})
        pnlDatos.Controls.Add(cmbConfederacion)
        
        ' Etiqueta y TextBox para Director Técnico
        Dim lblDirector As New Label()
        lblDirector.Text = "Director Técnico:"
        lblDirector.Top = 70
        lblDirector.Left = 250
        pnlDatos.Controls.Add(lblDirector)
        
        Dim txtDirector As New TextBox()
        txtDirector.Name = "txtDirector"
        txtDirector.Top = 90
        txtDirector.Left = 250
        txtDirector.Width = 200
        pnlDatos.Controls.Add(txtDirector)
        
        ' Botón Guardar
        Dim btnGuardar As New Button()
        btnGuardar.Text = "Guardar"
        btnGuardar.BackColor = Color.FromArgb(0, 150, 255)
        btnGuardar.ForeColor = Color.White
        btnGuardar.Width = 100
        btnGuardar.Top = 130
        btnGuardar.Left = 10
        AddHandler btnGuardar.Click, AddressOf btnGuardar_Click
        pnlDatos.Controls.Add(btnGuardar)
        
        ' Botón Limpiar
        Dim btnLimpiar As New Button()
        btnLimpiar.Text = "Limpiar"
        btnLimpiar.BackColor = Color.FromArgb(150, 150, 150)
        btnLimpiar.ForeColor = Color.White
        btnLimpiar.Width = 100
        btnLimpiar.Top = 130
        btnLimpiar.Left = 120
        AddHandler btnLimpiar.Click, AddressOf btnLimpiar_Click
        pnlDatos.Controls.Add(btnLimpiar)
        
        ' DataGridView
        Dim dgvEquipos As New DataGridView()
        dgvEquipos.Name = "dgvEquipos"
        dgvEquipos.Top = 270
        dgvEquipos.Left = 20
        dgvEquipos.Width = Me.Width - 60
        dgvEquipos.Height = 180
        dgvEquipos.ReadOnly = True
        Me.Controls.Add(dgvEquipos)
        
        ' Botón Volver al Menú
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
    
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Dim pnl = Me.Controls("pnlDatos")
        Dim txtNombre = pnl.Controls("txtNombre")
        Dim txtPais = pnl.Controls("txtPais")
        Dim cmbConfederacion = pnl.Controls("cmbConfederacion")
        Dim txtDirector = pnl.Controls("txtDirector")
        
        ' Validación
        If String.IsNullOrEmpty(txtNombre.Text) Or String.IsNullOrEmpty(txtPais.Text) Then
            MessageBox.Show("Por favor completa todos los campos", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        Try
            conexion.AbrirConexion()
            Dim query = "INSERT INTO Equipos (NombreEquipo, Pais, Confederacion, DirectorTecnico) VALUES (@nombre, @pais, @confederacion, @director)"
            Dim cmd As New MySqlCommand(query, conexion.Conexion)
            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@pais", txtPais.Text)
            cmd.Parameters.AddWithValue("@confederacion", cmbConfederacion.SelectedItem)
            cmd.Parameters.AddWithValue("@director", txtDirector.Text)
            cmd.ExecuteNonQuery()
            conexion.CerrarConexion()
            
            MessageBox.Show("Equipo registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEquipos()
            LimpiarFormulario()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub
    
    Private Sub LimpiarFormulario()
        Dim pnl = Me.Controls("pnlDatos")
        pnl.Controls("txtNombre").Text = ""
        pnl.Controls("txtPais").Text = ""
        pnl.Controls("cmbConfederacion").SelectedIndex = -1
        pnl.Controls("txtDirector").Text = ""
    End Sub
    
    Private Sub CargarEquipos()
        Try
            conexion.AbrirConexion()
            Dim query = "SELECT IdEquipo, NombreEquipo, Pais, Confederacion, DirectorTecnico FROM Equipos"
            Dim adapter As New MySqlDataAdapter(query, conexion.Conexion)
            Dim table As New DataTable()
            adapter.Fill(table)
            conexion.CerrarConexion()
            
            Me.Controls("dgvEquipos").DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error al cargar equipos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub btnVolver_Click(sender As Object, e As EventArgs)
        Dim menuPrincipal As New frmMenuPrincipal()
        menuPrincipal.Show()
        Me.Close()
    End Sub
End Class
