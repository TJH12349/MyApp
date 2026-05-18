using Microsoft.Maui.Controls;
using MyApp.Pages;
using System.Collections.Generic;

namespace MyApp.Common
{
    public class CityPage : ContentPage
    {
        public CityPage()
        {
            Title = "Shaanxi Food";
            Padding = 10;

            var cities = new List<string>
            {
                "Xi'an", "Xianyang", "Weinan", "Ankang", "Hanzhong"
            };

            var cv = new CollectionView
            {
                ItemsSource = cities,
                Margin = 5
            };

            cv.ItemTemplate = new DataTemplate(() =>
            {
                var frame = new Frame
                {
                    CornerRadius = 14,
                    Margin = 8,
                    Padding = 0,
                    HeightRequest = 100,
                    BackgroundColor = Colors.White,
                    HasShadow = true
                };

                var grid = new VerticalStackLayout
                {
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };

                var label = new Label
                {
                    FontSize = 20,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromHex("#2c3e50")
                };
                label.SetBinding(Label.TextProperty, ".");

                grid.Children.Add(label);
                frame.Content = grid;

                var tap = new TapGestureRecognizer();
                tap.Tapped += async (s, e) =>
                {
                    var view = s as View;
                    string city = view.BindingContext as string;
                    await Navigation.PushAsync(new FoodListPage(city));
                };
                frame.GestureRecognizers.Add(tap);

                return frame;
            });

            Content = cv;
        }
    }
}