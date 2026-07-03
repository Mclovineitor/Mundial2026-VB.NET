Public Class frmBienvenida
    Private Sub frmBienvenida_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar el formulario
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Bienvenida - Mundial 2026"
        Me.BackColor = Color.FromArgb(10, 50, 100)
        Me.Size = New Size(600, 500)
        
        ' Crear etiqueta de título
        Dim lblTitulo As New Label()
        lblTitulo.Text = "MUNDIAL 2026"
        lblTitulo.Font = New Font("Arial", 36, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.AutoSize = False
        lblTitulo.Width = Me.Width
        lblTitulo.Height = 80
        lblTitulo.Top = 50
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblTitulo)
        
        ' Crear etiqueta de subtítulo
        Dim lblSubtitulo As New Label()
        lblSubtitulo.Text = "Sistema de Gestión de Información"
        lblSubtitulo.Font = New Font("Arial", 14)
        lblSubtitulo.ForeColor = Color.LightGray
        lblSubtitulo.AutoSize = False
        lblSubtitulo.Width = Me.Width
        lblSubtitulo.Height = 40
        lblSubtitulo.Top = lblTitulo.Top + lblTitulo.Height + 20
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblSubtitulo)
        
        ' Crear botón de inicio
        Dim btnInicio As New Button()
        btnInicio.Text = "Ingresar al Sistema"
        btnInicio.Font = New Font("Arial", 12, FontStyle.Bold)
        btnInicio.BackColor = Color.FromArgb(0, 150, 255)
        btnInicio.ForeColor = Color.White
        btnInicio.Width = 200
        btnInicio.Height = 50
        btnInicio.Top = lblSubtitulo.Top + lblSubtitulo.Height + 100
        btnInicio.Left = (Me.Width - btnInicio.Width) \ 2
        AddHandler btnInicio.Click, AddressOf btnInicio_Click
        Me.Controls.Add(btnInicio)
        
        ' Crear botón salir
        Dim btnSalir As New Button()
        btnSalir.Text = "Salir"
        btnSalir.Font = New Font("Arial", 12, FontStyle.Bold)
        btnSalir.BackColor = Color.FromArgb(255, 100, 100)
        btnSalir.ForeColor = Color.White
        btnSalir.Width = 200
        btnSalir.Height = 50
        btnSalir.Top = btnInicio.Top + btnInicio.Height + 20
        btnSalir.Left = (Me.Width - btnSalir.Width) \ 2
        AddHandler btnSalir.Click, AddressOf btnSalir_Click
        Me.Controls.Add(btnSalir)
    End Sub
    
    Private Sub btnInicio_Click(sender As Object, e As EventArgs)
        Dim menuPrincipal As New frmMenuPrincipal()
        menuPrincipal.Show()
        Me.Hide()
    End Sub
    
    Private Sub btnSalir_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub
End Class
