using Microsoft.Maui.Controls;
using MyApp.Models;
using MyApp.Services;
using MyApp.Common;

namespace MyApp.Pages
{
    public class FoodListPage : ContentPage
    {
        private readonly DbService _db = new();
        private readonly string _city;

        public FoodListPage(string city)
        {
            _city = city;
            Title = $"{city} Food";
            Padding = 8;

            var cv = new CollectionView
            {
                ItemsSource = _db.GetFoodsByCity(city),
                Margin = 0
            };

            cv.ItemTemplate = new DataTemplate(() =>
            {
                // 整个卡片圆角背景
                var card = new Frame
                {
                    CornerRadius = 12,
                    Padding = 10,
                    Margin = 6,
                    BackgroundColor = Colors.White,
                    HasShadow = true
                };

                // 横向布局：左图 右文字
                var row = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(80) },
                        new ColumnDefinition { Width = GridLength.Star }
                    }
                };

                // 美食图片（外面套一层Frame做圆角）
                var imgFrame = new Frame
                {
                    CornerRadius = 8,
                    Padding = 0,
                    WidthRequest = 70,
                    HeightRequest = 70,
                    IsClippedToBounds = true
                };

                var img = new Image
                {
                    Aspect = Aspect.AspectFill
                };
                img.SetBinding(Image.SourceProperty, "Image");
                imgFrame.Content = img;

                Grid.SetColumn(imgFrame, 0);

                // 右侧信息布局
                var infoLayout = new VerticalStackLayout
                {
                    Spacing = 4,
                    Margin = new Thickness(10, 0, 0, 0)
                };
                Grid.SetColumn(infoLayout, 1);

                var lblName = new Label
                {
                    FontSize = 16,
                    FontAttributes = FontAttributes.Bold
                };
                lblName.SetBinding(Label.TextProperty, "Name");

                var lblDesc = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Gray
                };
                lblDesc.SetBinding(Label.TextProperty, "Desc");

                var lblPrice = new Label
                {
                    FontSize = 14,
                    TextColor = Colors.Green,
                    FontAttributes = FontAttributes.Bold
                };
                lblPrice.SetBinding(Label.TextProperty, "Price", stringFormat: "¥{0}");

                // 按钮行
                var btnRow = new HorizontalStackLayout
                {
                    Spacing = 8,
                    Margin = new Thickness(0, 6, 0, 0)
                };

                var btnCollect = new Button
                {
                    Text = "Favorite",
                    BackgroundColor = Colors.Orange,
                    TextColor = Colors.White,
                    FontSize = 12,
                    Padding = 2
                };

                var btnOrder = new Button
                {
                    Text = "Order Now",
                    BackgroundColor = Colors.Green,
                    TextColor = Colors.White,
                    FontSize = 12
                };

                btnCollect.Clicked += Collect;
                btnOrder.Clicked += GoOrder;

                btnRow.Children.Add(btnCollect);
                btnRow.Children.Add(btnOrder);

                infoLayout.Children.Add(lblName);
                infoLayout.Children.Add(lblDesc);
                infoLayout.Children.Add(lblPrice);
                infoLayout.Children.Add(btnRow);

                row.Children.Add(imgFrame);
                row.Children.Add(infoLayout);

                card.Content = row;
                return card;
            });

            Content = cv;
        }

        private async void Collect(object? s, EventArgs e)
        {
            if (Global.CurrentUser == null)
            {
                await DisplayAlertAsync("Tip", "Please login first", "OK");
                return;
            }
            if (s is Button btn && btn.BindingContext is Food food)
            {
                _db.AddFavorite(Global.CurrentUser.Id, food.Id);
                await DisplayAlertAsync("Success", "Favorite added", "OK");
            }
        }

        private async void GoOrder(object? s, EventArgs e)
        {
            if (s is Button btn && btn.BindingContext is Food food)
            {
                await Navigation.PushAsync(new OrderPage(food));
            }
        }
    }
}