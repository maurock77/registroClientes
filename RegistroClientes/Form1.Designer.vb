<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LabelTitulo = New System.Windows.Forms.Label()
        Me.TabPageRegistro = New System.Windows.Forms.TabPage()
        Me.LabelRegistrosEncontrados = New System.Windows.Forms.Label()
        Me.LabelBusqueda = New System.Windows.Forms.Label()
        Me.TextBoxBuscar = New System.Windows.Forms.TextBox()
        Me.ButtonBuscar = New System.Windows.Forms.Button()
        Me.ListViewRegistro = New System.Windows.Forms.ListView()
        Me.ColumnID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnFechaRegistro = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnNombreCliente = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnDireccion = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnCiudad = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnEmail = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnTelefono = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPageDatos = New System.Windows.Forms.TabPage()
        Me.GroupBoxDireccion2 = New System.Windows.Forms.GroupBox()
        Me.TextBoxCodigoPostal2 = New System.Windows.Forms.TextBox()
        Me.LabelCodigoPostal2 = New System.Windows.Forms.Label()
        Me.TextBoxRegion2 = New System.Windows.Forms.TextBox()
        Me.LabelRegion2 = New System.Windows.Forms.Label()
        Me.TextBoxCiudad2 = New System.Windows.Forms.TextBox()
        Me.LabelCiudad2 = New System.Windows.Forms.Label()
        Me.TextBoxComuna2 = New System.Windows.Forms.TextBox()
        Me.LabelComuna2 = New System.Windows.Forms.Label()
        Me.TextBoxCasaDepto2 = New System.Windows.Forms.TextBox()
        Me.LabelCasaDepto2 = New System.Windows.Forms.Label()
        Me.TextBoxCalle2 = New System.Windows.Forms.TextBox()
        Me.LabelCalle2 = New System.Windows.Forms.Label()
        Me.GroupBoxDireccion = New System.Windows.Forms.GroupBox()
        Me.TextBoxCodigoPostal = New System.Windows.Forms.TextBox()
        Me.LabelCodigoPostal = New System.Windows.Forms.Label()
        Me.TextBoxRegion = New System.Windows.Forms.TextBox()
        Me.LabelRegion = New System.Windows.Forms.Label()
        Me.TextBoxCiudad = New System.Windows.Forms.TextBox()
        Me.LabelCiudad = New System.Windows.Forms.Label()
        Me.TextBoxComuna = New System.Windows.Forms.TextBox()
        Me.LabelComuna = New System.Windows.Forms.Label()
        Me.TextBoxCasaDepto = New System.Windows.Forms.TextBox()
        Me.LabelCasaDepto = New System.Windows.Forms.Label()
        Me.TextCalle = New System.Windows.Forms.TextBox()
        Me.LabelCalle = New System.Windows.Forms.Label()
        Me.GroupBoxDatosPersonales = New System.Windows.Forms.GroupBox()
        Me.TextBoxEmail2 = New System.Windows.Forms.TextBox()
        Me.LabelEmail2 = New System.Windows.Forms.Label()
        Me.TextBoxEmail = New System.Windows.Forms.TextBox()
        Me.LabelEmail = New System.Windows.Forms.Label()
        Me.TextBoxTelefono2 = New System.Windows.Forms.TextBox()
        Me.LabelTelefono2 = New System.Windows.Forms.Label()
        Me.TextTelefono = New System.Windows.Forms.TextBox()
        Me.LabelTelefono = New System.Windows.Forms.Label()
        Me.DateTimePickerFechaNacimiento = New System.Windows.Forms.DateTimePicker()
        Me.LabelFechaNacimiento = New System.Windows.Forms.Label()
        Me.ComboBoxSexo = New System.Windows.Forms.ComboBox()
        Me.LabelSexo = New System.Windows.Forms.Label()
        Me.TextRut = New System.Windows.Forms.TextBox()
        Me.LabelNombre = New System.Windows.Forms.Label()
        Me.LabelRut = New System.Windows.Forms.Label()
        Me.TextApellidos = New System.Windows.Forms.TextBox()
        Me.TextNombre = New System.Windows.Forms.TextBox()
        Me.LabelApellidos = New System.Windows.Forms.Label()
        Me.ButtonCancelar = New System.Windows.Forms.Button()
        Me.ButtonNuevo = New System.Windows.Forms.Button()
        Me.ButtonGuardar = New System.Windows.Forms.Button()
        Me.ButtonEditar = New System.Windows.Forms.Button()
        Me.TabPageRegistro.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPageDatos.SuspendLayout()
        Me.GroupBoxDireccion2.SuspendLayout()
        Me.GroupBoxDireccion.SuspendLayout()
        Me.GroupBoxDatosPersonales.SuspendLayout()
        Me.SuspendLayout()
        '
        'LabelTitulo
        '
        Me.LabelTitulo.AutoSize = True
        Me.LabelTitulo.Font = New System.Drawing.Font("Arial Rounded MT Bold", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTitulo.Location = New System.Drawing.Point(270, 9)
        Me.LabelTitulo.Name = "LabelTitulo"
        Me.LabelTitulo.Size = New System.Drawing.Size(280, 32)
        Me.LabelTitulo.TabIndex = 5
        Me.LabelTitulo.Text = "Registro de Clientes"
        '
        'TabPageRegistro
        '
        Me.TabPageRegistro.Controls.Add(Me.LabelRegistrosEncontrados)
        Me.TabPageRegistro.Controls.Add(Me.LabelBusqueda)
        Me.TabPageRegistro.Controls.Add(Me.TextBoxBuscar)
        Me.TabPageRegistro.Controls.Add(Me.ButtonBuscar)
        Me.TabPageRegistro.Controls.Add(Me.ListViewRegistro)
        Me.TabPageRegistro.Location = New System.Drawing.Point(4, 22)
        Me.TabPageRegistro.Name = "TabPageRegistro"
        Me.TabPageRegistro.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageRegistro.Size = New System.Drawing.Size(723, 337)
        Me.TabPageRegistro.TabIndex = 1
        Me.TabPageRegistro.Text = "Registro"
        Me.TabPageRegistro.UseVisualStyleBackColor = True
        '
        'LabelRegistrosEncontrados
        '
        Me.LabelRegistrosEncontrados.AutoSize = True
        Me.LabelRegistrosEncontrados.Location = New System.Drawing.Point(68, 310)
        Me.LabelRegistrosEncontrados.Name = "LabelRegistrosEncontrados"
        Me.LabelRegistrosEncontrados.Size = New System.Drawing.Size(150, 13)
        Me.LabelRegistrosEncontrados.TabIndex = 4
        Me.LabelRegistrosEncontrados.Text = "N° de registros encontrados: 0"
        '
        'LabelBusqueda
        '
        Me.LabelBusqueda.AutoSize = True
        Me.LabelBusqueda.Location = New System.Drawing.Point(28, 30)
        Me.LabelBusqueda.Name = "LabelBusqueda"
        Me.LabelBusqueda.Size = New System.Drawing.Size(89, 13)
        Me.LabelBusqueda.TabIndex = 3
        Me.LabelBusqueda.Text = "Busqueda cliente"
        '
        'TextBoxBuscar
        '
        Me.TextBoxBuscar.Location = New System.Drawing.Point(150, 25)
        Me.TextBoxBuscar.Name = "TextBoxBuscar"
        Me.TextBoxBuscar.Size = New System.Drawing.Size(192, 20)
        Me.TextBoxBuscar.TabIndex = 2
        '
        'ButtonBuscar
        '
        Me.ButtonBuscar.Location = New System.Drawing.Point(380, 23)
        Me.ButtonBuscar.Name = "ButtonBuscar"
        Me.ButtonBuscar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonBuscar.TabIndex = 1
        Me.ButtonBuscar.Text = "Buscar"
        Me.ButtonBuscar.UseVisualStyleBackColor = True
        '
        'ListViewRegistro
        '
        Me.ListViewRegistro.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnID, Me.ColumnFechaRegistro, Me.ColumnNombreCliente, Me.ColumnDireccion, Me.ColumnCiudad, Me.ColumnEmail, Me.ColumnTelefono})
        Me.ListViewRegistro.FullRowSelect = True
        Me.ListViewRegistro.GridLines = True
        Me.ListViewRegistro.HideSelection = False
        Me.ListViewRegistro.Location = New System.Drawing.Point(3, 61)
        Me.ListViewRegistro.Name = "ListViewRegistro"
        Me.ListViewRegistro.Size = New System.Drawing.Size(717, 243)
        Me.ListViewRegistro.TabIndex = 0
        Me.ListViewRegistro.UseCompatibleStateImageBehavior = False
        Me.ListViewRegistro.View = System.Windows.Forms.View.Details
        '
        'ColumnID
        '
        Me.ColumnID.Text = "ID"
        '
        'ColumnFechaRegistro
        '
        Me.ColumnFechaRegistro.Text = "Fecha registro"
        Me.ColumnFechaRegistro.Width = 80
        '
        'ColumnNombreCliente
        '
        Me.ColumnNombreCliente.Text = "Nombre cliente"
        Me.ColumnNombreCliente.Width = 116
        '
        'ColumnDireccion
        '
        Me.ColumnDireccion.DisplayIndex = 4
        Me.ColumnDireccion.Text = "Dirección"
        Me.ColumnDireccion.Width = 148
        '
        'ColumnCiudad
        '
        Me.ColumnCiudad.DisplayIndex = 3
        Me.ColumnCiudad.Text = "Ciudad"
        Me.ColumnCiudad.Width = 73
        '
        'ColumnEmail
        '
        Me.ColumnEmail.Text = "Email"
        Me.ColumnEmail.Width = 120
        '
        'ColumnTelefono
        '
        Me.ColumnTelefono.Text = "Teléfono"
        Me.ColumnTelefono.Width = 119
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPageDatos)
        Me.TabControl1.Controls.Add(Me.TabPageRegistro)
        Me.TabControl1.Location = New System.Drawing.Point(34, 54)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(731, 363)
        Me.TabControl1.TabIndex = 9
        '
        'TabPageDatos
        '
        Me.TabPageDatos.AutoScroll = True
        Me.TabPageDatos.Controls.Add(Me.GroupBoxDireccion2)
        Me.TabPageDatos.Controls.Add(Me.GroupBoxDireccion)
        Me.TabPageDatos.Controls.Add(Me.GroupBoxDatosPersonales)
        Me.TabPageDatos.Location = New System.Drawing.Point(4, 22)
        Me.TabPageDatos.Name = "TabPageDatos"
        Me.TabPageDatos.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageDatos.Size = New System.Drawing.Size(723, 337)
        Me.TabPageDatos.TabIndex = 0
        Me.TabPageDatos.Text = "Datos"
        Me.TabPageDatos.UseVisualStyleBackColor = True
        '
        'GroupBoxDireccion2
        '
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxCodigoPostal2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelCodigoPostal2)
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxRegion2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelRegion2)
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxCiudad2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelCiudad2)
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxComuna2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelComuna2)
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxCasaDepto2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelCasaDepto2)
        Me.GroupBoxDireccion2.Controls.Add(Me.TextBoxCalle2)
        Me.GroupBoxDireccion2.Controls.Add(Me.LabelCalle2)
        Me.GroupBoxDireccion2.Location = New System.Drawing.Point(26, 418)
        Me.GroupBoxDireccion2.Name = "GroupBoxDireccion2"
        Me.GroupBoxDireccion2.Size = New System.Drawing.Size(654, 128)
        Me.GroupBoxDireccion2.TabIndex = 21
        Me.GroupBoxDireccion2.TabStop = False
        Me.GroupBoxDireccion2.Text = "Dirección 2"
        '
        'TextBoxCodigoPostal2
        '
        Me.TextBoxCodigoPostal2.Location = New System.Drawing.Point(442, 93)
        Me.TextBoxCodigoPostal2.Name = "TextBoxCodigoPostal2"
        Me.TextBoxCodigoPostal2.Size = New System.Drawing.Size(159, 20)
        Me.TextBoxCodigoPostal2.TabIndex = 43
        '
        'LabelCodigoPostal2
        '
        Me.LabelCodigoPostal2.AutoSize = True
        Me.LabelCodigoPostal2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCodigoPostal2.Location = New System.Drawing.Point(335, 93)
        Me.LabelCodigoPostal2.Name = "LabelCodigoPostal2"
        Me.LabelCodigoPostal2.Size = New System.Drawing.Size(90, 16)
        Me.LabelCodigoPostal2.TabIndex = 42
        Me.LabelCodigoPostal2.Text = "Codigo postal:"
        '
        'TextBoxRegion2
        '
        Me.TextBoxRegion2.Location = New System.Drawing.Point(115, 89)
        Me.TextBoxRegion2.Name = "TextBoxRegion2"
        Me.TextBoxRegion2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxRegion2.TabIndex = 41
        '
        'LabelRegion2
        '
        Me.LabelRegion2.AutoSize = True
        Me.LabelRegion2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelRegion2.Location = New System.Drawing.Point(42, 93)
        Me.LabelRegion2.Name = "LabelRegion2"
        Me.LabelRegion2.Size = New System.Drawing.Size(51, 16)
        Me.LabelRegion2.TabIndex = 40
        Me.LabelRegion2.Text = "Región:"
        '
        'TextBoxCiudad2
        '
        Me.TextBoxCiudad2.Location = New System.Drawing.Point(408, 57)
        Me.TextBoxCiudad2.Name = "TextBoxCiudad2"
        Me.TextBoxCiudad2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxCiudad2.TabIndex = 39
        '
        'LabelCiudad2
        '
        Me.LabelCiudad2.AutoSize = True
        Me.LabelCiudad2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCiudad2.Location = New System.Drawing.Point(335, 58)
        Me.LabelCiudad2.Name = "LabelCiudad2"
        Me.LabelCiudad2.Size = New System.Drawing.Size(51, 16)
        Me.LabelCiudad2.TabIndex = 38
        Me.LabelCiudad2.Text = "Ciudad:"
        '
        'TextBoxComuna2
        '
        Me.TextBoxComuna2.Location = New System.Drawing.Point(115, 57)
        Me.TextBoxComuna2.Name = "TextBoxComuna2"
        Me.TextBoxComuna2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxComuna2.TabIndex = 37
        '
        'LabelComuna2
        '
        Me.LabelComuna2.AutoSize = True
        Me.LabelComuna2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelComuna2.Location = New System.Drawing.Point(42, 58)
        Me.LabelComuna2.Name = "LabelComuna2"
        Me.LabelComuna2.Size = New System.Drawing.Size(59, 16)
        Me.LabelComuna2.TabIndex = 36
        Me.LabelComuna2.Text = "Comuna:"
        '
        'TextBoxCasaDepto2
        '
        Me.TextBoxCasaDepto2.Location = New System.Drawing.Point(442, 23)
        Me.TextBoxCasaDepto2.Name = "TextBoxCasaDepto2"
        Me.TextBoxCasaDepto2.Size = New System.Drawing.Size(159, 20)
        Me.TextBoxCasaDepto2.TabIndex = 35
        '
        'LabelCasaDepto2
        '
        Me.LabelCasaDepto2.AutoSize = True
        Me.LabelCasaDepto2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCasaDepto2.Location = New System.Drawing.Point(335, 27)
        Me.LabelCasaDepto2.Name = "LabelCasaDepto2"
        Me.LabelCasaDepto2.Size = New System.Drawing.Size(101, 16)
        Me.LabelCasaDepto2.TabIndex = 34
        Me.LabelCasaDepto2.Text = "N° casa / depto:"
        '
        'TextBoxCalle2
        '
        Me.TextBoxCalle2.Location = New System.Drawing.Point(115, 23)
        Me.TextBoxCalle2.Name = "TextBoxCalle2"
        Me.TextBoxCalle2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxCalle2.TabIndex = 33
        '
        'LabelCalle2
        '
        Me.LabelCalle2.AutoSize = True
        Me.LabelCalle2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCalle2.Location = New System.Drawing.Point(42, 27)
        Me.LabelCalle2.Name = "LabelCalle2"
        Me.LabelCalle2.Size = New System.Drawing.Size(40, 16)
        Me.LabelCalle2.TabIndex = 32
        Me.LabelCalle2.Text = "Calle:"
        '
        'GroupBoxDireccion
        '
        Me.GroupBoxDireccion.Controls.Add(Me.TextBoxCodigoPostal)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelCodigoPostal)
        Me.GroupBoxDireccion.Controls.Add(Me.TextBoxRegion)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelRegion)
        Me.GroupBoxDireccion.Controls.Add(Me.TextBoxCiudad)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelCiudad)
        Me.GroupBoxDireccion.Controls.Add(Me.TextBoxComuna)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelComuna)
        Me.GroupBoxDireccion.Controls.Add(Me.TextBoxCasaDepto)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelCasaDepto)
        Me.GroupBoxDireccion.Controls.Add(Me.TextCalle)
        Me.GroupBoxDireccion.Controls.Add(Me.LabelCalle)
        Me.GroupBoxDireccion.Location = New System.Drawing.Point(26, 250)
        Me.GroupBoxDireccion.Name = "GroupBoxDireccion"
        Me.GroupBoxDireccion.Size = New System.Drawing.Size(654, 147)
        Me.GroupBoxDireccion.TabIndex = 20
        Me.GroupBoxDireccion.TabStop = False
        Me.GroupBoxDireccion.Text = "Dirección"
        '
        'TextBoxCodigoPostal
        '
        Me.TextBoxCodigoPostal.Location = New System.Drawing.Point(438, 101)
        Me.TextBoxCodigoPostal.Name = "TextBoxCodigoPostal"
        Me.TextBoxCodigoPostal.Size = New System.Drawing.Size(159, 20)
        Me.TextBoxCodigoPostal.TabIndex = 31
        '
        'LabelCodigoPostal
        '
        Me.LabelCodigoPostal.AutoSize = True
        Me.LabelCodigoPostal.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCodigoPostal.Location = New System.Drawing.Point(331, 101)
        Me.LabelCodigoPostal.Name = "LabelCodigoPostal"
        Me.LabelCodigoPostal.Size = New System.Drawing.Size(90, 16)
        Me.LabelCodigoPostal.TabIndex = 30
        Me.LabelCodigoPostal.Text = "Codigo postal:"
        '
        'TextBoxRegion
        '
        Me.TextBoxRegion.Location = New System.Drawing.Point(111, 97)
        Me.TextBoxRegion.Name = "TextBoxRegion"
        Me.TextBoxRegion.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxRegion.TabIndex = 29
        '
        'LabelRegion
        '
        Me.LabelRegion.AutoSize = True
        Me.LabelRegion.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelRegion.Location = New System.Drawing.Point(38, 101)
        Me.LabelRegion.Name = "LabelRegion"
        Me.LabelRegion.Size = New System.Drawing.Size(51, 16)
        Me.LabelRegion.TabIndex = 28
        Me.LabelRegion.Text = "Región:"
        '
        'TextBoxCiudad
        '
        Me.TextBoxCiudad.Location = New System.Drawing.Point(404, 65)
        Me.TextBoxCiudad.Name = "TextBoxCiudad"
        Me.TextBoxCiudad.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxCiudad.TabIndex = 27
        '
        'LabelCiudad
        '
        Me.LabelCiudad.AutoSize = True
        Me.LabelCiudad.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCiudad.Location = New System.Drawing.Point(331, 66)
        Me.LabelCiudad.Name = "LabelCiudad"
        Me.LabelCiudad.Size = New System.Drawing.Size(51, 16)
        Me.LabelCiudad.TabIndex = 26
        Me.LabelCiudad.Text = "Ciudad:"
        '
        'TextBoxComuna
        '
        Me.TextBoxComuna.Location = New System.Drawing.Point(111, 65)
        Me.TextBoxComuna.Name = "TextBoxComuna"
        Me.TextBoxComuna.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxComuna.TabIndex = 25
        '
        'LabelComuna
        '
        Me.LabelComuna.AutoSize = True
        Me.LabelComuna.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelComuna.Location = New System.Drawing.Point(38, 66)
        Me.LabelComuna.Name = "LabelComuna"
        Me.LabelComuna.Size = New System.Drawing.Size(59, 16)
        Me.LabelComuna.TabIndex = 24
        Me.LabelComuna.Text = "Comuna:"
        '
        'TextBoxCasaDepto
        '
        Me.TextBoxCasaDepto.Location = New System.Drawing.Point(438, 31)
        Me.TextBoxCasaDepto.Name = "TextBoxCasaDepto"
        Me.TextBoxCasaDepto.Size = New System.Drawing.Size(159, 20)
        Me.TextBoxCasaDepto.TabIndex = 23
        '
        'LabelCasaDepto
        '
        Me.LabelCasaDepto.AutoSize = True
        Me.LabelCasaDepto.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCasaDepto.Location = New System.Drawing.Point(331, 35)
        Me.LabelCasaDepto.Name = "LabelCasaDepto"
        Me.LabelCasaDepto.Size = New System.Drawing.Size(101, 16)
        Me.LabelCasaDepto.TabIndex = 22
        Me.LabelCasaDepto.Text = "N° casa / depto:"
        '
        'TextCalle
        '
        Me.TextCalle.Location = New System.Drawing.Point(111, 31)
        Me.TextCalle.Name = "TextCalle"
        Me.TextCalle.Size = New System.Drawing.Size(193, 20)
        Me.TextCalle.TabIndex = 21
        '
        'LabelCalle
        '
        Me.LabelCalle.AutoSize = True
        Me.LabelCalle.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelCalle.Location = New System.Drawing.Point(38, 35)
        Me.LabelCalle.Name = "LabelCalle"
        Me.LabelCalle.Size = New System.Drawing.Size(40, 16)
        Me.LabelCalle.TabIndex = 20
        Me.LabelCalle.Text = "Calle:"
        '
        'GroupBoxDatosPersonales
        '
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextBoxEmail2)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelEmail2)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextBoxEmail)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelEmail)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextBoxTelefono2)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelTelefono2)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextTelefono)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelTelefono)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.DateTimePickerFechaNacimiento)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelFechaNacimiento)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.ComboBoxSexo)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelSexo)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextRut)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelNombre)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelRut)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextApellidos)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.TextNombre)
        Me.GroupBoxDatosPersonales.Controls.Add(Me.LabelApellidos)
        Me.GroupBoxDatosPersonales.Location = New System.Drawing.Point(26, 16)
        Me.GroupBoxDatosPersonales.Name = "GroupBoxDatosPersonales"
        Me.GroupBoxDatosPersonales.Size = New System.Drawing.Size(654, 217)
        Me.GroupBoxDatosPersonales.TabIndex = 13
        Me.GroupBoxDatosPersonales.TabStop = False
        Me.GroupBoxDatosPersonales.Text = "Datos personales"
        '
        'TextBoxEmail2
        '
        Me.TextBoxEmail2.Location = New System.Drawing.Point(404, 179)
        Me.TextBoxEmail2.Name = "TextBoxEmail2"
        Me.TextBoxEmail2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxEmail2.TabIndex = 25
        '
        'LabelEmail2
        '
        Me.LabelEmail2.AutoSize = True
        Me.LabelEmail2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelEmail2.Location = New System.Drawing.Point(331, 183)
        Me.LabelEmail2.Name = "LabelEmail2"
        Me.LabelEmail2.Size = New System.Drawing.Size(55, 16)
        Me.LabelEmail2.TabIndex = 24
        Me.LabelEmail2.Text = "Email 2:"
        '
        'TextBoxEmail
        '
        Me.TextBoxEmail.Location = New System.Drawing.Point(111, 179)
        Me.TextBoxEmail.Name = "TextBoxEmail"
        Me.TextBoxEmail.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxEmail.TabIndex = 23
        '
        'LabelEmail
        '
        Me.LabelEmail.AutoSize = True
        Me.LabelEmail.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelEmail.Location = New System.Drawing.Point(38, 183)
        Me.LabelEmail.Name = "LabelEmail"
        Me.LabelEmail.Size = New System.Drawing.Size(44, 16)
        Me.LabelEmail.TabIndex = 22
        Me.LabelEmail.Text = "Email:"
        '
        'TextBoxTelefono2
        '
        Me.TextBoxTelefono2.Location = New System.Drawing.Point(404, 142)
        Me.TextBoxTelefono2.Name = "TextBoxTelefono2"
        Me.TextBoxTelefono2.Size = New System.Drawing.Size(193, 20)
        Me.TextBoxTelefono2.TabIndex = 21
        '
        'LabelTelefono2
        '
        Me.LabelTelefono2.AutoSize = True
        Me.LabelTelefono2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTelefono2.Location = New System.Drawing.Point(331, 146)
        Me.LabelTelefono2.Name = "LabelTelefono2"
        Me.LabelTelefono2.Size = New System.Drawing.Size(69, 16)
        Me.LabelTelefono2.TabIndex = 20
        Me.LabelTelefono2.Text = "Telefono 2:"
        '
        'TextTelefono
        '
        Me.TextTelefono.Location = New System.Drawing.Point(111, 142)
        Me.TextTelefono.Name = "TextTelefono"
        Me.TextTelefono.Size = New System.Drawing.Size(193, 20)
        Me.TextTelefono.TabIndex = 19
        '
        'LabelTelefono
        '
        Me.LabelTelefono.AutoSize = True
        Me.LabelTelefono.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTelefono.Location = New System.Drawing.Point(38, 146)
        Me.LabelTelefono.Name = "LabelTelefono"
        Me.LabelTelefono.Size = New System.Drawing.Size(58, 16)
        Me.LabelTelefono.TabIndex = 18
        Me.LabelTelefono.Text = "Telefono:"
        '
        'DateTimePickerFechaNacimiento
        '
        Me.DateTimePickerFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePickerFechaNacimiento.Location = New System.Drawing.Point(452, 104)
        Me.DateTimePickerFechaNacimiento.Name = "DateTimePickerFechaNacimiento"
        Me.DateTimePickerFechaNacimiento.Size = New System.Drawing.Size(159, 20)
        Me.DateTimePickerFechaNacimiento.TabIndex = 17
        '
        'LabelFechaNacimiento
        '
        Me.LabelFechaNacimiento.AutoSize = True
        Me.LabelFechaNacimiento.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelFechaNacimiento.Location = New System.Drawing.Point(331, 109)
        Me.LabelFechaNacimiento.Name = "LabelFechaNacimiento"
        Me.LabelFechaNacimiento.Size = New System.Drawing.Size(114, 16)
        Me.LabelFechaNacimiento.TabIndex = 16
        Me.LabelFechaNacimiento.Text = "Fecha nacimiento:"
        '
        'ComboBoxSexo
        '
        Me.ComboBoxSexo.FormattingEnabled = True
        Me.ComboBoxSexo.Items.AddRange(New Object() {"Feminino", "Masculino"})
        Me.ComboBoxSexo.Location = New System.Drawing.Point(111, 104)
        Me.ComboBoxSexo.Name = "ComboBoxSexo"
        Me.ComboBoxSexo.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxSexo.TabIndex = 15
        '
        'LabelSexo
        '
        Me.LabelSexo.AutoSize = True
        Me.LabelSexo.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSexo.Location = New System.Drawing.Point(38, 110)
        Me.LabelSexo.Name = "LabelSexo"
        Me.LabelSexo.Size = New System.Drawing.Size(41, 16)
        Me.LabelSexo.TabIndex = 13
        Me.LabelSexo.Text = "Sexo:"
        '
        'TextRut
        '
        Me.TextRut.Location = New System.Drawing.Point(111, 34)
        Me.TextRut.Name = "TextRut"
        Me.TextRut.Size = New System.Drawing.Size(100, 20)
        Me.TextRut.TabIndex = 9
        '
        'LabelNombre
        '
        Me.LabelNombre.AutoSize = True
        Me.LabelNombre.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelNombre.Location = New System.Drawing.Point(38, 74)
        Me.LabelNombre.Name = "LabelNombre"
        Me.LabelNombre.Size = New System.Drawing.Size(56, 16)
        Me.LabelNombre.TabIndex = 1
        Me.LabelNombre.Text = "Nombre:"
        '
        'LabelRut
        '
        Me.LabelRut.AutoSize = True
        Me.LabelRut.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelRut.Location = New System.Drawing.Point(38, 38)
        Me.LabelRut.Name = "LabelRut"
        Me.LabelRut.Size = New System.Drawing.Size(31, 16)
        Me.LabelRut.TabIndex = 0
        Me.LabelRut.Text = "Rut:"
        '
        'TextApellidos
        '
        Me.TextApellidos.Location = New System.Drawing.Point(416, 73)
        Me.TextApellidos.Name = "TextApellidos"
        Me.TextApellidos.Size = New System.Drawing.Size(195, 20)
        Me.TextApellidos.TabIndex = 10
        '
        'TextNombre
        '
        Me.TextNombre.Location = New System.Drawing.Point(111, 70)
        Me.TextNombre.Name = "TextNombre"
        Me.TextNombre.Size = New System.Drawing.Size(193, 20)
        Me.TextNombre.TabIndex = 10
        '
        'LabelApellidos
        '
        Me.LabelApellidos.AutoSize = True
        Me.LabelApellidos.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelApellidos.Location = New System.Drawing.Point(331, 74)
        Me.LabelApellidos.Name = "LabelApellidos"
        Me.LabelApellidos.Size = New System.Drawing.Size(64, 16)
        Me.LabelApellidos.TabIndex = 2
        Me.LabelApellidos.Text = "Apellidos:"
        '
        'ButtonCancelar
        '
        Me.ButtonCancelar.Location = New System.Drawing.Point(570, 432)
        Me.ButtonCancelar.Name = "ButtonCancelar"
        Me.ButtonCancelar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonCancelar.TabIndex = 22
        Me.ButtonCancelar.Text = "Cancelar"
        Me.ButtonCancelar.UseVisualStyleBackColor = True
        '
        'ButtonNuevo
        '
        Me.ButtonNuevo.Location = New System.Drawing.Point(109, 432)
        Me.ButtonNuevo.Name = "ButtonNuevo"
        Me.ButtonNuevo.Size = New System.Drawing.Size(75, 23)
        Me.ButtonNuevo.TabIndex = 23
        Me.ButtonNuevo.Text = "Nuevo"
        Me.ButtonNuevo.UseVisualStyleBackColor = True
        '
        'ButtonGuardar
        '
        Me.ButtonGuardar.Location = New System.Drawing.Point(253, 432)
        Me.ButtonGuardar.Name = "ButtonGuardar"
        Me.ButtonGuardar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonGuardar.TabIndex = 24
        Me.ButtonGuardar.Text = "Guardar"
        Me.ButtonGuardar.UseVisualStyleBackColor = True
        '
        'ButtonEditar
        '
        Me.ButtonEditar.Location = New System.Drawing.Point(414, 432)
        Me.ButtonEditar.Name = "ButtonEditar"
        Me.ButtonEditar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonEditar.TabIndex = 25
        Me.ButtonEditar.Text = "Editar"
        Me.ButtonEditar.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 476)
        Me.Controls.Add(Me.ButtonCancelar)
        Me.Controls.Add(Me.ButtonEditar)
        Me.Controls.Add(Me.ButtonGuardar)
        Me.Controls.Add(Me.ButtonNuevo)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.LabelTitulo)
        Me.Name = "Form1"
        Me.Text = "Registro de clientes"
        Me.TabPageRegistro.ResumeLayout(False)
        Me.TabPageRegistro.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPageDatos.ResumeLayout(False)
        Me.GroupBoxDireccion2.ResumeLayout(False)
        Me.GroupBoxDireccion2.PerformLayout()
        Me.GroupBoxDireccion.ResumeLayout(False)
        Me.GroupBoxDireccion.PerformLayout()
        Me.GroupBoxDatosPersonales.ResumeLayout(False)
        Me.GroupBoxDatosPersonales.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabelTitulo As Label
    Friend WithEvents TabPageRegistro As TabPage
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPageDatos As TabPage
    Friend WithEvents GroupBoxDatosPersonales As GroupBox
    Friend WithEvents TextTelefono As TextBox
    Friend WithEvents LabelTelefono As Label
    Friend WithEvents DateTimePickerFechaNacimiento As DateTimePicker
    Friend WithEvents LabelFechaNacimiento As Label
    Friend WithEvents ComboBoxSexo As ComboBox
    Friend WithEvents LabelSexo As Label
    Friend WithEvents TextRut As TextBox
    Friend WithEvents LabelNombre As Label
    Friend WithEvents LabelRut As Label
    Friend WithEvents TextApellidos As TextBox
    Friend WithEvents TextNombre As TextBox
    Friend WithEvents LabelApellidos As Label
    Friend WithEvents GroupBoxDireccion As GroupBox
    Friend WithEvents TextBoxTelefono2 As TextBox
    Friend WithEvents LabelTelefono2 As Label
    Friend WithEvents TextBoxEmail2 As TextBox
    Friend WithEvents LabelEmail2 As Label
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents LabelEmail As Label
    Friend WithEvents TextBoxCiudad As TextBox
    Friend WithEvents LabelCiudad As Label
    Friend WithEvents TextBoxComuna As TextBox
    Friend WithEvents LabelComuna As Label
    Friend WithEvents TextBoxCasaDepto As TextBox
    Friend WithEvents LabelCasaDepto As Label
    Friend WithEvents TextCalle As TextBox
    Friend WithEvents LabelCalle As Label
    Friend WithEvents TextBoxCodigoPostal As TextBox
    Friend WithEvents LabelCodigoPostal As Label
    Friend WithEvents TextBoxRegion As TextBox
    Friend WithEvents LabelRegion As Label
    Friend WithEvents GroupBoxDireccion2 As GroupBox
    Friend WithEvents TextBoxCodigoPostal2 As TextBox
    Friend WithEvents LabelCodigoPostal2 As Label
    Friend WithEvents TextBoxRegion2 As TextBox
    Friend WithEvents LabelRegion2 As Label
    Friend WithEvents TextBoxCiudad2 As TextBox
    Friend WithEvents LabelCiudad2 As Label
    Friend WithEvents TextBoxComuna2 As TextBox
    Friend WithEvents LabelComuna2 As Label
    Friend WithEvents TextBoxCasaDepto2 As TextBox
    Friend WithEvents LabelCasaDepto2 As Label
    Friend WithEvents TextBoxCalle2 As TextBox
    Friend WithEvents LabelCalle2 As Label
    Friend WithEvents ButtonCancelar As Button
    Friend WithEvents ButtonNuevo As Button
    Friend WithEvents ButtonGuardar As Button
    Friend WithEvents ButtonEditar As Button
    Friend WithEvents ListViewRegistro As ListView
    Friend WithEvents ColumnID As ColumnHeader
    Friend WithEvents ColumnFechaRegistro As ColumnHeader
    Friend WithEvents ColumnNombreCliente As ColumnHeader
    Friend WithEvents ColumnCiudad As ColumnHeader
    Friend WithEvents ColumnDireccion As ColumnHeader
    Friend WithEvents ColumnEmail As ColumnHeader
    Friend WithEvents ColumnTelefono As ColumnHeader
    Friend WithEvents TextBoxBuscar As TextBox
    Friend WithEvents ButtonBuscar As Button
    Friend WithEvents LabelBusqueda As Label
    Friend WithEvents LabelRegistrosEncontrados As Label
End Class
