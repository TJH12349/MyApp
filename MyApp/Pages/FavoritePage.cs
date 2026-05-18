using Microsoft.Maui.Controls;
using MyApp.Common;
using MyApp.Services;

namespace MyApp.Pages
{
    public class FavoritePage : ContentPage
    {
        private readonly DbService _db = new();

        public FavoritePage()
        {
            Title = "我的收藏";
            var cv = new CollectionView { Margin = 10 };

            cv.ItemTemplate = new DataTemplate(() =>
            {
                var layout = new VerticalStackLayout { Padding = 12, Background = Colors.WhiteSmoke, Margin = 5 };
                var name = new Label { FontAttributes = FontAttributes.Bold };
                name.SetBinding(Label.TextProperty, "Name");
                layout.Children.Add(name);
                return layout;
            });

            Content = cv;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (Global.CurrentUser == null) return;
            ((CollectionView)Content).ItemsSource = _db.GetMyFavorites(Global.CurrentUser.Id);
        }
    }
}