using Microsoft.Maui.Controls;
using MyApp.Common;
using MyApp.Services;

namespace MyApp.Pages
{
    public class MyOrderPage : ContentPage
    {
        private readonly DbService _db = new();

        public MyOrderPage()
        {
            Title = "我的订单";
            var cv = new CollectionView { Margin = 10 };

            cv.ItemTemplate = new DataTemplate(() =>
            {
                var layout = new VerticalStackLayout { Padding = 12, Background = Colors.WhiteSmoke, Margin = 5 };
                var food = new Label { FontAttributes = FontAttributes.Bold };
                var name = new Label { FontSize = 13 };
                var phone = new Label { FontSize = 13 };
                var addr = new Label { FontSize = 12, TextColor = Colors.Gray };

                food.SetBinding(Label.TextProperty, "FoodName");
                name.SetBinding(Label.TextProperty, "UserName", stringFormat: "姓名：{0}");
                phone.SetBinding(Label.TextProperty, "Phone", stringFormat: "电话：{0}");
                addr.SetBinding(Label.TextProperty, "Address", stringFormat: "地址：{0}");

                layout.Children.Add(food);
                layout.Children.Add(name);
                layout.Children.Add(phone);
                layout.Children.Add(addr);
                return layout;
            });

            Content = cv;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (Global.CurrentUser == null) return;
            ((CollectionView)Content).ItemsSource = _db.GetMyOrders(Global.CurrentUser.Id);
        }
    }
}