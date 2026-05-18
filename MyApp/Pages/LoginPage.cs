using Microsoft.Maui.Controls;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Common
{
    public class LoginPage : ContentPage
    {
        private readonly DbService _db = new();
        private Entry _account, _pwd;

        public LoginPage()
        {
            Title = "Login";
            _account = new Entry { Placeholder = "Account" };
            _pwd = new Entry { Placeholder = "Password", IsPassword = true };

            var btnLogin = new Button { Text = "Login" };
            btnLogin.Clicked += Login;

            var btnReg = new Button { Text = "Register" };
            btnReg.Clicked += Register;

            Content = new VerticalStackLayout
            {
                Padding = 30,
                Spacing = 15,
                Children = { _account, _pwd, btnLogin, btnReg }
            };
        }

        private async void Login(object? s, EventArgs e)
        {
            var user = _db.Login(_account.Text, _pwd.Text);
            if (user == null) { await DisplayAlert("Error", "Invalid account or password", "OK"); return; }
            Global.CurrentUser = user;
            await Shell.Current.GoToAsync("//Main");
        }

        private async void Register(object? s, EventArgs e)
        {
            if (string.IsNullOrEmpty(_account.Text) || string.IsNullOrEmpty(_pwd.Text))
            { await DisplayAlert("Tip", "Input cannot be empty", "OK"); return; }

            var ok = _db.Register(new AppUser { Account = _account.Text, Password = _pwd.Text });
            await DisplayAlert(ok ? "Success" : "Fail", ok ? "Register success" : "Account already exists", "OK");
        }
    }
}