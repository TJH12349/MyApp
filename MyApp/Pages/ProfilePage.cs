using Microsoft.Maui.Controls;
using MyApp.Common;

namespace MyApp.Pages
{
    public class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            Title = "个人中心";

            var btnOrder = new Button { Text = "我的订单", Margin = 10 };
            var btnFav = new Button { Text = "我的收藏", Margin = 10 };
            var btnLogout = new Button { Text = "退出登录", BackgroundColor = Colors.Red };

            btnOrder.Clicked += async (s, e) => await Navigation.PushAsync(new MyOrderPage());
            btnFav.Clicked += async (s, e) => await Navigation.PushAsync(new FavoritePage());
            btnLogout.Clicked += Logout;

            Content = new VerticalStackLayout { Padding = 20, Children = { btnOrder, btnFav, btnLogout } };
        }

        private async void Logout(object? s, EventArgs e)
        {
            var ok = await DisplayAlert("提示", "确定退出？", "确定", "取消");
            if (!ok) return;
            Global.CurrentUser = null;
            await Shell.Current.GoToAsync("//Login");
        }
    }
}