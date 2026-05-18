using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using MyApp.Models;
using MyApp.Services;
using System;
using MyApp.Common;

namespace MyApp.Pages
{
    public class OrderPage : ContentPage
    {
        private readonly DbService _db = new();
        private readonly Food _food;

        // 五个城市 真实坐标 (纬度,经度)
        private (double lat, double lng) GetStoreLocation(string city)
        {
            return city switch
            {
                "西安" => (34.2644, 108.9495),
                "咸阳" => (34.3374, 108.7098),
                "渭南" => (34.5171, 109.4794),
                "安康" => (32.6807, 109.0232),
                "汉中" => (33.0693, 107.0280),
                _ => (0, 0)
            };
        }

        public OrderPage(Food food)
        {
            _food = food;
            Title = "下单";
            Padding = 20;

            var lblStore = new Label
            {
                Text = $"店铺：{_food.City}特色美食店",
                FontSize = 16,
                FontAttributes = FontAttributes.Bold
            };

            var lblFood = new Label { Text = $"商品：{_food.Name}", FontSize = 14 };
            var lblPrice = new Label { Text = $"价格：¥{_food.Price}", FontSize = 14 };

            var lblDistance = new Label
            {
                Text = "距离：点击定位获取",
                FontSize = 14,
                TextColor = Colors.DarkBlue
            };

            var entryName = new Entry { Placeholder = "请输入姓名" };
            var pickerGender = new Picker { Title = "请选择性别" };
            pickerGender.Items.Add("男");
            pickerGender.Items.Add("女");
            var entryPhone = new Entry { Placeholder = "请输入手机号", Keyboard = Keyboard.Telephone };
            var entryAddress = new Entry { Placeholder = "请输入地址" };

            var btnLocation = new Button
            {
                Text = "📍 获取当前定位",
                BackgroundColor = Colors.SteelBlue,
                TextColor = Colors.White
            };

            var btnSubmit = new Button
            {
                Text = "✅ 提交订单",
                BackgroundColor = Colors.Green,
                TextColor = Colors.White
            };

            // 定位按钮
            btnLocation.Clicked += async (s, e) =>
            {
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    var loc = await Geolocation.GetLocationAsync(request);

                    if (loc != null)
                    {
                        entryAddress.Text = $"定位：{loc.Latitude:F4},{loc.Longitude:F4}";

                        // 计算距离 + 方向
                        var (slat, slng) = GetStoreLocation(_food.City);
                        var dis = CalcDistance(loc.Latitude, loc.Longitude, slat, slng);
                        var dir = GetDirection(loc.Latitude, loc.Longitude, slat, slng);

                        lblDistance.Text = $"距【{_food.City}店】{dis:F2}公里 · {dir}";
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("错误", "定位失败：" + ex.Message, "确定");
                }
            };

            // 提交订单
            btnSubmit.Clicked += async (s, e) =>
            {
                if (Global.CurrentUser == null)
                {
                    await DisplayAlertAsync("提示", "请先登录", "确定");
                    return;
                }
                if (string.IsNullOrEmpty(entryName.Text) || pickerGender.SelectedIndex == -1 || string.IsNullOrEmpty(entryPhone.Text))
                {
                    await DisplayAlertAsync("提示", "请完善信息", "确定");
                    return;
                }

                _db.AddOrder(new Order
                {
                    UserId = Global.CurrentUser.Id,
                    FoodName = _food.Name,
                    UserName = entryName.Text,
                    Gender = pickerGender.SelectedItem.ToString(),
                    Phone = entryPhone.Text,
                    Address = entryAddress.Text,
                    CreateTime = DateTime.Now
                });

                await DisplayAlertAsync("成功", "下单成功！", "确定");
                await Navigation.PopAsync();
            };

            var layout = new VerticalStackLayout { Spacing = 12 };
            layout.Children.Add(lblStore);
            layout.Children.Add(lblFood);
            layout.Children.Add(lblPrice);
            layout.Children.Add(lblDistance);
            layout.Children.Add(entryName);
            layout.Children.Add(pickerGender);
            layout.Children.Add(entryPhone);
            layout.Children.Add(entryAddress);
            layout.Children.Add(btnLocation);
            layout.Children.Add(btnSubmit);

            Content = layout;
        }

        // 计算两点 GPS 距离（公里）
        private double CalcDistance(double lat1, double lng1, double lat2, double lng2)
        {
            var r = 6371;
            var dLat = ToRad(lat2 - lat1);
            var dLng = ToRad(lng2 - lng1);
            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return r * c;
        }

        // 计算方向
        private string GetDirection(double lat1, double lng1, double lat2, double lng2)
        {
            var dLng = ToRad(lng2 - lng1);
            var y = Math.Sin(dLng) * Math.Cos(ToRad(lat2));
            var x = Math.Cos(ToRad(lat1)) * Math.Sin(ToRad(lat2)) -
                    Math.Sin(ToRad(lat1)) * Math.Cos(ToRad(lat2)) * Math.Cos(dLng);
            var rad = Math.Atan2(y, x);
            var deg = (rad * 180 / Math.PI + 360) % 360;

            return deg switch
            {
                >= 337.5 or < 22.5 => "正北",
                >= 22.5 and < 67.5 => "东北",
                >= 67.5 and < 112.5 => "正东",
                >= 112.5 and < 157.5 => "东南",
                >= 157.5 and < 202.5 => "正南",
                >= 202.5 and < 247.5 => "西南",
                >= 247.5 and < 292.5 => "正西",
                _ => "西北"
            };
        }

        private double ToRad(double deg) => deg * Math.PI / 180;
    }
}