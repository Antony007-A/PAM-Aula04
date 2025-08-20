using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using appRpgEtec.Models;
using appRpgEtec.Services.Usuarios;

namespace appRpgEtec.ViewModels.Usuarios
{
    public class UsuarioViewModel : BaseViewModel
    {
        public UsuarioViewModel()
        {
            uService = new UsuarioService();
            InicializerCommands();
        }

        public void InicializerCommands()
        {
            AutenticarCommand = new Command(async ()=> await AutenticarUsuario());
        }
        private UsuarioService uService;

        public ICommand AutenticarCommand { get; set; }

        #region Metodos

        public async Task AutenticarUsuario()
        {
            try
            {
                Usuario u = new Usuario();
                u.Username = login;
                u.PasswordString = senha;

                Usuario uAutenticado = await uService.PostAutenticarUsuarioAsync(u);

                if (!string.IsNullOrEmpty(uAutenticado.Token))
                {
                    string mensagem = $"Bem-vindo(a) {uAutenticado.Username}";

                    //Guardando dados para uso futuro
                    Preferences.Set("UsuarioId", uAutenticado.Id);
                    Preferences.Set("usuarioUsername", uAutenticado.Username);
                    Preferences.Set("UsuarioPerfil", uAutenticado.Perfil);
                    Preferences.Set("UsuarioToken", uAutenticado.Token);

                    await Application.Current.MainPage
                        .DisplayAlert("informação", mensagem, "ok");

                    Application.Current.MainPage = new MainPage();
                }
                else
                {
                    await Application.Current.MainPage
                        .DisplayAlert("informação", "Dados incorretos ❎", "Ok");
                }
            }
            catch (Exception ex)
            {

                await Application.Current.MainPage
                    .DisplayAlert("informação", ex.Message + ex.InnerException, "OK");
            }
        }
        #endregion

        #region AtributosPropriedades
        private string login = string.Empty;
        private string senha = string.Empty;

        public string Login 
        {
            get => login;
            set
            {
                login = value;
                OnPropertyChanged();
            }
        }
        public string Senha 
        {
            get => senha;
            set
            {
                senha = value;
                OnPropertyChanged();
            } 
        }

        #endregion
    }
}
