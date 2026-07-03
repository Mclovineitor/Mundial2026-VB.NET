Public Class frmMenuPrincipal
    Private Sub frmMenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Menú Principal - Mundial 2026"
        Me.BackColor = Color.FromArgb(240, 240, 240)
        Me.Width = 600
        Me.Height = 400
        
        ' Título
        Dim lblTitulo As New Label()
        lblTitulo.Text = "MENÚ PRINCIPAL"
        lblTitulo.Font = New Font("Arial", 24, FontStyle.Bold)
        lblTitulo.ForeColor = Color.FromArgb(10, 50, 100)
        lblTitulo.AutoSize = False
        lblTitulo.Width = Me.Width
        lblTitulo.Height = 50
        lblTitulo.Top = 20
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblTitulo)
        
        ' Botón Equipos
        Dim btnEquipos As New Button()
        btnEquipos.Text = "Registrar Equipos"
        btnEquipos.Font = New Font("Arial", 12)
        btnEquipos.BackColor = Color.FromArgb(0, 150, 255)
        btnEquipos.ForeColor = Color.White
        btnEquipos.Width = 200
        btnEquipos.Height = 50
        btnEquipos.Top = 100
        btnEquipos.Left = (Me.Width - btnEquipos.Width) \ 2
        AddHandler btnEquipos.Click, AddressOf btnEquipos_Click
        Me.Controls.Add(btnEquipos)
        
        ' Botón Jugadores
        Dim btnJugadores As New Button()
        btnJugadores.Text = "Registrar Jugadores"
        btnJugadores.Font = New Font("Arial", 12)
        btnJugadores.BackColor = Color.FromArgb(0, 180, 100)
        btnJugadores.ForeColor = Color.White
        btnJugadores.Width = 200
        btnJugadores.Height = 50
        btnJugadores.Top = btnEquipos.Top + 70
        btnJugadores.Left = (Me.Width - btnJugadores.Width) \ 2
        AddHandler btnJugadores.Click, AddressOf btnJugadores_Click
        Me.Controls.Add(btnJugadores)
        
        ' Botón Salir
        Dim btnSalir As New Button()
        btnSalir.Text = "Salir"
        btnSalir.Font = New Font("Arial", 12)
        btnSalir.BackColor = Color.FromArgb(255, 100, 100)
        btnSalir.ForeColor = Color.White
        btnSalir.Width = 200
        btnSalir.Height = 50
        btnSalir.Top = btnJugadores.Top + 70
        btnSalir.Left = (Me.Width - btnSalir.Width) \ 2
        AddHandler btnSalir.Click, AddressOf btnSalir_Click
        Me.Controls.Add(btnSalir)
    End Sub
    
    Private Sub btnEquipos_Click(sender As Object, e As EventArgs)
        Dim formEquipos As New frmEquipos()
        formEquipos.Show()
        Me.Hide()
    End Sub
    
    Private Sub btnJugadores_Click(sender As Object, e As EventArgs)
        Dim formJugadores As New frmJugadores()
        formJugadores.Show()
        Me.Hide()
    End Sub
    
    Private Sub btnSalir_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub
End Class
