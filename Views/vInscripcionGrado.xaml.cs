using System.Text.RegularExpressions;

namespace bCabreraT1.Views;

public partial class vInscripcionGrado : ContentPage
{
    public vInscripcionGrado()
    {
        InitializeComponent();
    }

    private void txtIdentificacion_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;

        // Permitir solo números
        if (!string.IsNullOrEmpty(entry.Text) && !System.Text.RegularExpressions.Regex.IsMatch(entry.Text, @"^[0-9]*$"))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void txtNombres_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;

        // Solo letras (mayúsculas, minúsculas, tildes y espacios)
        if (!string.IsNullOrEmpty(entry.Text) &&
            !System.Text.RegularExpressions.Regex.IsMatch(entry.Text, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]*$"))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private async void btnEnviarInscripcion_Clicked(object sender, EventArgs e)
    {
        if (pkIdentificacion.SelectedIndex == -1)
        {
            lblError.Text = "ERROR: Debe seleccionar un tipo de identificación.";
            return;
        }

        string tipo_identificacion = pkIdentificacion.Items[pkIdentificacion.SelectedIndex].ToString();
        string identificacion = txtIdentificacion.Text;

        if (string.IsNullOrWhiteSpace(identificacion))
        {
            lblError.Text = "ERROR: Debe ingresar el numero de identificación.";
            return;
        }

        // Validacion para longitud de caracteres en base al tipo de identificacion
        switch (tipo_identificacion)
        {
            case "CÉDULA":
                if (identificacion.Length != 10)
                {
                    lblError.Text = "ERROR: La cédula debe tener 10 dígitos.";
                    return;
                }
                if (!Regex.IsMatch(identificacion, @"^\d{10}$"))
                {
                    lblError.Text = "ERROR: La cédula solo debe contener números.";
                    return;
                }
                break;

            case "PASAPORTE":
                if (identificacion.Length < 3)
                {
                    lblError.Text = "ERROR: El número de pasaporte es demasiado corto.";
                    return;
                }
                break;
        }

        string apellidoPaterno = txtAPaterno.Text;
        string apellidoMaterno = txtAMaterno.Text;
        string nombre = txtNombre.Text;

        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidoPaterno) || string.IsNullOrWhiteSpace(apellidoMaterno))
        {
            lblError.Text = "ERROR: Debe ingresar los nombres completos.";
            return;
        }

        // Validacion para aceptar solo letras en los nombres y apelidos
        Regex soloLetras = new Regex(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

        if (!soloLetras.IsMatch(apellidoPaterno))
        {
            lblError.Text = "ERROR: El apellido paterno solo debe contener letras.";
            return;
        }

        if (!soloLetras.IsMatch(apellidoMaterno))
        {
            lblError.Text = "ERROR: El apellido materno solo debe contener letras.";
            return;
        }

        if (!soloLetras.IsMatch(nombre))
        {
            lblError.Text = "ERROR: El nombre solo debe contener letras.";
            return;
        }

        // Validacion para el telefono
        int telefono;

        if (!int.TryParse(txtTelefono.Text, out telefono))
        {
            lblError.Text = "ERROR: El número de teléfono debe contener solo dígitos.";
            return;
        }

        if (txtTelefono.Text.Length != 10)
        {
            lblError.Text = "ERROR: El número de teléfono debe tener exactamente 10 dígitos.";
            return;
        }

        // Validacion para correo electronico valido
        string correo = txtCorreo.Text;

        if (string.IsNullOrWhiteSpace(correo))
        {
            lblError.Text = "ERROR: Debe ingresar el correo electrónico.";
            return;
        }
        else
        {
            // Expresión regular básica para validar emails
            string patronCorreo = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(correo, patronCorreo))
            {
                lblError.Text = "ERROR: El formato del correo electrónico no es válido.";
                return;
            }
        }

        // Validar confirmacion de correo
        string correoConfirmar = txtCorreoConfirmar.Text;

        if (string.IsNullOrWhiteSpace(correoConfirmar))
        {
            lblError.Text = "ERROR: Debe confirmar el correo electrónico.";
            return;
        }

        if (correoConfirmar != correo)
        {
            lblError.Text = "ERROR: Los correos electrónicos no coinciden.";
            return;
        }

        // VALIDACIONES CAMPOS RELACIONADOS A LA CARRERA
        if (pkCarrera.SelectedIndex == -1)
        {
            lblError.Text = "ERROR: Debe seleccionar una carrera.";
            return;
        }

        string carrera = pkCarrera.Items[pkCarrera.SelectedIndex].ToString();

        if (pkModalidad.SelectedIndex == -1)
        {
            lblError.Text = "ERROR: Debe seleccionar una modalidad.";
            return;
        }

        string modalidad = pkModalidad.Items[pkModalidad.SelectedIndex].ToString();

        if (pkCampus.SelectedIndex == -1)
        {
            lblError.Text = "ERROR: Debe seleccionar un campus.";
            return;
        }

        lblError.Text = "";

        string campus = pkCampus.Items[pkCampus.SelectedIndex].ToString();

        await ExportarInformacionAsync(tipo_identificacion, identificacion, apellidoPaterno, apellidoMaterno,
                                   nombre, telefono.ToString(), correo, carrera, modalidad, campus);
    }

    private async Task ExportarInformacionAsync(
    string tipoIdentificacion, string identificacion, string aPaterno, string aMaterno,
    string nombre, string telefono, string correo, string carrera, string modalidad, string campus)
    {
        try
        {
            string contenido =
    $@"--------------------------------------------
        FICHA DE CONTACTO DEL ESTUDIANTE
--------------------------------------------
Generado el: {DateTime.Now:dd/MM/yyyy HH:mm:ss}

Tipo de Identificación : {tipoIdentificacion}
Número de Identificación: {identificacion}
Apellido Paterno        : {aPaterno}
Apellido Materno        : {aMaterno}
Nombre(s)               : {nombre}
Teléfono                : {telefono}
Correo Electrónico      : {correo}
Carrera                 : {carrera}
Modalidad               : {modalidad}
Campus                  : {campus}
--------------------------------------------
";

            string nombreArchivo = $"Estudiante_{identificacion}_{DateTime.Now:yyyyMMddHHmmss}.txt";
            string rutaArchivo = "";

#if ANDROID
        rutaArchivo = Path.Combine(
            Android.OS.Environment.GetExternalStoragePublicDirectory(
                Android.OS.Environment.DirectoryDownloads).AbsolutePath, nombreArchivo);
#elif WINDOWS
            string carpetaDescargas = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            rutaArchivo = Path.Combine(carpetaDescargas, nombreArchivo);
#else
        rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);
#endif

            File.WriteAllText(rutaArchivo, contenido);

            await DisplayAlert("✅ Exportación exitosa",
                $"El archivo se guardó correctamente en:\n\n{rutaArchivo}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("❌ Error", $"No se pudo exportar el archivo:\n{ex.Message}", "OK");
        }
    }
}