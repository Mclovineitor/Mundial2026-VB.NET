# Proyecto Mundial 2026 - Visual Basic .NET

## Descripción
Aplicación de escritorio en Visual Basic .NET conectada a MySQL para gestionar información del Mundial 2026.

## Requisitos
- Visual Studio 2019 o superior
- MySQL Server
- MySQL Workbench
- .NET Framework 4.7+
- Paquete NuGet: MySql.Data

## Estructura del Proyecto
```
Mundial2026/
├── Base de Datos/
│   └── mundial2026.sql
├── Formularios/
│   ├── frmBienvenida.vb
│   ├── frmMenuPrincipal.vb
│   ├── frmEquipos.vb
│   └── frmJugadores.vb
├── Clases/
│   ├── ConexionBD.vb
│   ├── Equipo.vb
│   └── Jugador.vb
└── README.md
```

## Instalación

### 1. Base de Datos
1. Abre MySQL Workbench
2. Ejecuta el script: `Base de Datos/mundial2026.sql`
3. Verifica que se creó la base de datos y las tablas

### 2. Visual Basic .NET
1. Abre Visual Studio
2. Crea un nuevo proyecto de Windows Forms
3. Descarga el paquete NuGet: `MySql.Data`
   - En Package Manager Console: `Install-Package MySql.Data`
4. Copia los archivos de las carpetas al proyecto
5. Configura la cadena de conexión en `ConexionBD.vb` si es necesario

## Características
- ✅ Formulario de Bienvenida animado
- ✅ Menú Principal
- ✅ Registro de Equipos
- ✅ Registro de Jugadores
- ✅ Validaciones de datos
- ✅ Conexión a MySQL
- ✅ DataGridView para ver registros
- ✅ Botón "Volver al Menú" en cada formulario

## Funcionalidades implementadas

### Programación
- ✅ Condiciones (If/Else)
- ✅ Controles variados (TextBox, ComboBox, DataGridView, DateTimePicker, Button, Label, Panel)
- ✅ Repeticiones (loops en carga de datos)
- ✅ Contenedores (Panel, GroupBox)
- ✅ Eventos (Click, Load)
- ✅ Variables Globales

## Autor
Mclovineitor
