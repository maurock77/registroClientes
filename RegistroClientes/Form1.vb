Public Class Form1

    ' lista de clientes en memoria
    Private Clientes As New List(Of Cliente)
    Private contadorID As Integer = 1
    Private clienteEnEdicion As Cliente = Nothing

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'configuración columnas del listView
        ConfigurarListaView()
    End Sub

    Private Sub ConfigurarListaView()
        ListViewRegistro.View = View.Details
        ListViewRegistro.FullRowSelect = True
        ListViewRegistro.Columns.Clear()
        ListViewRegistro.Columns.Add("ID", 50)
        ListViewRegistro.Columns.Add("Fecha", 100)
        ListViewRegistro.Columns.Add("Nombre", 150)
        ListViewRegistro.Columns.Add("Ciudad", 100)
        ListViewRegistro.Columns.Add("Dirección", 150)
        ListViewRegistro.Columns.Add("Email", 150)
        ListViewRegistro.Columns.Add("Teléfono", 100)
    End Sub



    Private Sub ListViewRegistro_DoubleClick(sender As Object, e As EventArgs) Handles ListViewRegistro.DoubleClick
        If ListViewRegistro.SelectedItems.Count > 0 Then
            Dim idSel As Integer = CInt(ListViewRegistro.SelectedItems(0).Text)
            clienteEnEdicion = Clientes.FirstOrDefault(Function(c) c.ID = idSel)

            If clienteEnEdicion IsNot Nothing Then
                ' Cargar datos en los controles
                TextRut.Text = clienteEnEdicion.Rut
                TextNombre.Text = clienteEnEdicion.Nombre
                TextApellidos.Text = clienteEnEdicion.Apellido
                ComboBoxSexo.SelectedItem = clienteEnEdicion.Sexo
                DateTimePickerFechaNacimiento.Value = clienteEnEdicion.FechaNacimiento
                TextBoxEmail.Text = clienteEnEdicion.Email
                TextBoxEmail2.Text = clienteEnEdicion.Email2
                TextTelefono.Text = clienteEnEdicion.Telefono
                TextBoxTelefono2.Text = clienteEnEdicion.Telefono2
                textCalle.Text = clienteEnEdicion.Calle
                TextBoxCasaDepto.Text = clienteEnEdicion.Numero
                TextBoxComuna.Text = clienteEnEdicion.Comuna
                TextBoxCiudad.Text = clienteEnEdicion.Ciudad
                TextBoxRegion.Text = clienteEnEdicion.Region
                TextBoxCodigoPostal.Text = clienteEnEdicion.CodigoPostal
                TextBoxCalle2.Text = clienteEnEdicion.Calle2
                TextBoxCasaDepto2.Text = clienteEnEdicion.Numero2
                TextBoxComuna2.Text = clienteEnEdicion.Comuna2
                TextBoxCiudad2.Text = clienteEnEdicion.Ciudad2
                TextBoxRegion2.Text = clienteEnEdicion.Region2
                TextBoxCodigoPostal2.Text = clienteEnEdicion.CodigoPostal2
            End If

        End If

    End Sub

    ' botón guardar
    Private Sub ButtonGuardar_Click(sender As Object, e As EventArgs) Handles ButtonGuardar.Click
        If clienteEnEdicion Is Nothing Then
            ' --- Crear nuevo cliente ---
            Dim nuevoCliente As New Cliente With {
            .ID = contadorID,
            .FechaRegistro = Date.Now,
            .Rut = TextRut.Text,
            .Nombre = TextNombre.Text,
            .Apellido = TextApellidos.Text,
            .Sexo = ComboBoxSexo.SelectedItem?.ToString(),
            .FechaNacimiento = DateTimePickerFechaNacimiento.Value,
            .Email = TextBoxEmail.Text,
            .Email2 = TextBoxEmail2.Text,
            .Telefono = TextTelefono.Text,
            .Telefono2 = TextBoxTelefono2.Text,
            .Calle = TextCalle.Text,
            .Numero = TextBoxCasaDepto.Text,
            .Comuna = TextBoxComuna.Text,
            .Ciudad = TextBoxCiudad.Text,
            .Region = TextBoxRegion.Text,
            .CodigoPostal = TextBoxCodigoPostal.Text,
            .Calle2 = TextBoxCalle2.Text,
            .Numero2 = TextBoxCasaDepto2.Text,
            .Comuna2 = TextBoxComuna2.Text,
            .Ciudad2 = TextBoxCiudad2.Text,
            .Region2 = TextBoxRegion2.Text,
            .CodigoPostal2 = TextBoxCodigoPostal2.Text
        }

            Clientes.Add(nuevoCliente)
            contadorID += 1
        Else
            ' --- Editar cliente existente ---
            clienteEnEdicion.Rut = TextRut.Text
            clienteEnEdicion.Nombre = TextNombre.Text
            clienteEnEdicion.Apellido = TextApellidos.Text
            clienteEnEdicion.Sexo = ComboBoxSexo.SelectedItem?.ToString()
            clienteEnEdicion.FechaNacimiento = DateTimePickerFechaNacimiento.Value
            clienteEnEdicion.Email = TextBoxEmail.Text
            clienteEnEdicion.Email2 = TextBoxEmail2.Text
            clienteEnEdicion.Telefono = TextTelefono.Text
            clienteEnEdicion.Telefono2 = TextBoxTelefono2.Text
            clienteEnEdicion.Calle = TextCalle.Text
            clienteEnEdicion.Numero = TextBoxCasaDepto.Text
            clienteEnEdicion.Comuna = TextBoxComuna.Text
            clienteEnEdicion.Ciudad = TextBoxCiudad.Text
            clienteEnEdicion.Region = TextBoxRegion.Text
            clienteEnEdicion.CodigoPostal = TextBoxCodigoPostal.Text
            clienteEnEdicion.Calle2 = TextBoxCalle2.Text
            clienteEnEdicion.Numero2 = TextBoxCasaDepto2.Text
            clienteEnEdicion.Comuna2 = TextBoxComuna2.Text
            clienteEnEdicion.Ciudad2 = TextBoxCiudad2.Text
            clienteEnEdicion.Region2 = TextBoxRegion2.Text
            clienteEnEdicion.CodigoPostal2 = TextBoxCodigoPostal2.Text

            clienteEnEdicion = Nothing ' salir del modo edición
        End If

        MessageBox.Show("Los datos del cliente han sido guardados correctamente.",
                        "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
        RefrescarListView()
        LimpiarFormulario()

    End Sub

    Private Sub ButtonCancelar_Click(sender As Object, e As EventArgs) Handles ButtonCancelar.Click
        clienteEnEdicion = Nothing
        LimpiarFormulario()
    End Sub

    Private Sub ButtonEditar_Click(sender As Object, e As EventArgs) Handles ButtonEditar.Click
        If ListViewRegistro.SelectedItems.Count > 0 Then
            Dim idSel As Integer = CInt(ListViewRegistro.SelectedItems(0).Text)
            clienteEnEdicion = Clientes.FirstOrDefault(Function(c) c.ID = idSel)

            If clienteEnEdicion IsNot Nothing Then
                ' Cargar datos en los controles del área Datos
                TextRut.Text = clienteEnEdicion.Rut
                TextNombre.Text = clienteEnEdicion.Nombre
                TextApellidos.Text = clienteEnEdicion.Apellido
                ComboBoxSexo.SelectedItem = clienteEnEdicion.Sexo
                DateTimePickerFechaNacimiento.Value = clienteEnEdicion.FechaNacimiento
                TextBoxEmail.Text = clienteEnEdicion.Email
                TextBoxEmail2.Text = clienteEnEdicion.Email2
                TextTelefono.Text = clienteEnEdicion.Telefono
                TextBoxTelefono2.Text = clienteEnEdicion.Telefono2
                TextCalle.Text = clienteEnEdicion.Calle
                TextBoxCasaDepto.Text = clienteEnEdicion.Numero
                TextBoxComuna.Text = clienteEnEdicion.Comuna
                TextBoxCiudad.Text = clienteEnEdicion.Ciudad
                TextBoxRegion.Text = clienteEnEdicion.Region
                TextBoxCodigoPostal.Text = clienteEnEdicion.CodigoPostal
                TextBoxCalle2.Text = clienteEnEdicion.Calle2
                TextBoxCasaDepto2.Text = clienteEnEdicion.Numero2
                TextBoxComuna2.Text = clienteEnEdicion.Comuna2
                TextBoxCiudad2.Text = clienteEnEdicion.Ciudad2
                TextBoxRegion2.Text = clienteEnEdicion.Region2
                TextBoxCodigoPostal2.Text = clienteEnEdicion.CodigoPostal2

                ' Cambiar a la pestaña Datos automáticamente
                TabControl1.SelectedTab = TabPageDatos
            End If
        Else
            MessageBox.Show("Seleccione un cliente de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub ButtonNuevo_Click(sender As Object, e As EventArgs) Handles ButtonNuevo.Click
        ' Salir del modo edición si estaba activado
        clienteEnEdicion = Nothing

        ' Limpiar campos
        LimpiarFormulario()

        ' Valores por defecto (ajusta según tu preferencia)
        DateTimePickerFechaNacimiento.Value = Date.Today
        ComboBoxSexo.SelectedIndex = -1  ' o 0 si quieres "Femenino" como valor inicial

        ' Enfocar primer campo
        TextRut.Focus()

        ' Cambiar a la pestaña Datos (si quieres que el usuario ingrese ahí)
        TabControl1.SelectedTab = TabPageDatos

        ' Opcional: estado de botones
        ConfigurarEstadoBotones(modoEdicion:=False)

    End Sub

    Private Sub LimpiarFormulario()
        TextRut.Clear()
        TextNombre.Clear()
        TextApellidos.Clear()
        ComboBoxSexo.SelectedIndex = -1
        DateTimePickerFechaNacimiento.Value = Date.Today
        TextBoxEmail.Clear()
        TextBoxEmail2.Clear()
        TextTelefono.Clear()
        TextBoxTelefono2.Clear()

        TextCalle.Clear()
        TextBoxCasaDepto.Clear()
        TextBoxComuna.Clear()
        TextBoxCiudad.Clear()
        TextBoxRegion.Clear()
        TextBoxCodigoPostal.Clear()

        TextBoxCalle2.Clear()
        TextBoxCasaDepto.Clear()
        TextBoxComuna2.Clear()
        TextBoxCiudad2.Clear()
        TextBoxRegion2.Clear()
        TextBoxCodigoPostal2.Clear()
    End Sub

    Private Sub ConfigurarEstadoBotones(modoEdicion As Boolean)
        ' En edición, Editar queda deshabilitado y Cancelar habilitado
        ButtonEditar.Enabled = Not modoEdicion
        ButtonCancelar.Enabled = True
        ButtonGuardar.Enabled = True
        ButtonNuevo.Enabled = True
    End Sub

    Private Sub RefrescarListView(Optional filtro As String = "")
        ' Limpia la vista
        ListViewRegistro.Items.Clear()

        ' Determina la lista a mostrar (con o sin filtro)
        Dim listaMostrar As List(Of Cliente)
        If String.IsNullOrWhiteSpace(filtro) Then
            listaMostrar = Clientes
        Else
            filtro = filtro.Trim().ToLower()
            listaMostrar = Clientes.Where(Function(c) _
            (If(c.Nombre, "").ToLower().Contains(filtro)) Or
            (If(c.Apellido, "").ToLower().Contains(filtro)) Or
            (If(c.Rut, "").ToLower().Contains(filtro))).ToList()
        End If

        ' Pobla el ListView
        For Each cli As Cliente In listaMostrar
            Dim nombreCompleto As String = $"{cli.Nombre} {cli.Apellido}".Trim()
            Dim ciudad As String = If(cli.Ciudad, "")
            Dim direccion As String = $"{If(cli.Calle, "")} {If(cli.Numero, "")}".Trim()
            Dim emailPrincipal As String = If(cli.Email, "")
            Dim telefonoPrincipal As String = If(cli.Telefono, "")

            Dim item As New ListViewItem(cli.ID.ToString())
            item.SubItems.Add(cli.FechaRegistro.ToShortDateString())
            item.SubItems.Add(nombreCompleto)
            item.SubItems.Add(ciudad)
            item.SubItems.Add(direccion)
            item.SubItems.Add(emailPrincipal)
            item.SubItems.Add(telefonoPrincipal)

            ' Guarda referencia al objeto para usos futuros (opcional)
            item.Tag = cli

            ListViewRegistro.Items.Add(item)
        Next

        ' Actualiza el total
        ListViewRegistro.Text = "N° de registros encontrados: " & listaMostrar.Count
    End Sub

    Private Sub ButtonBuscar_Click(sender As Object, e As EventArgs) Handles ButtonBuscar.Click
        RefrescarListView(TextBoxBuscar.Text)
    End Sub
End Class
