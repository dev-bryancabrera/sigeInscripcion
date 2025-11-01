using System.Security.Principal;

namespace bCabreraT1.Views;

public partial class vLogin : ContentPage
{
    // Credenciales de usuario predefinidas
    string[] usuarios = { "admin" };
    string[] contrasenas = { "admin" };

    public vLogin()
    {
        InitializeComponent();
    }

    private void btnLogin_Clicked(object sender, EventArgs e)
    {
        try
        {
            string user = txtUsuario.Text;
            string passwd = txtPassword.Text;

            bool usuarioValido = false;

            for (int i = 0; i < usuarios.Length; i++)
            {
                if (user == usuarios[i] && passwd == contrasenas[i])
                {
                    // Credenciales correctas
                    usuarioValido = true;
                    break;
                }
            }

            if (!usuarioValido)
            {
                DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
                return;
            }

            Navigation.PushAsync(new vInscripcionGrado());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al iniciar sesión: {ex.Message}");
        }
    }
}