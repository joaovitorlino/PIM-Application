using System.Windows;
using MeuApp.Models;
using MeuApp.Services;
using MeuApp.Views;

namespace MeuApp
{
    public partial class MainWindow : Window
    {
        private readonly AuthService _authService;

        public MainWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            ErrorTextBlock.Text = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                ErrorTextBlock.Text = "Digite o usuário.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorTextBlock.Text = "Digite a senha.";
                return;
            }

            User? loggedUser = _authService.Login(username, password);

            if (loggedUser == null)
            {
                ErrorTextBlock.Text = "Usuário ou senha inválidos.";
                return;
            }

            HomeWindow homeWindow = new HomeWindow(loggedUser);
            homeWindow.Show();

            Close();
        }
    }
}