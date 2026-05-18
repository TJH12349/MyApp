using MyApp.Common;
using MyApp.Models;
using MyApp.Services;

namespace MyApp;

public partial class AppShell : Shell
{
    private readonly DbService _db = new();

    public AppShell()
    {
        InitializeComponent();
    }

    // 每次打开侧边栏时自动刷新用户列表
    protected override void OnAppearing()
    {
        base.OnAppearing();
        cvUsers.ItemsSource = _db.GetAllUsers();
    }

    private void UserClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is AppUser user)
        {
            Global.CurrentUser = user;
            DisplayAlert("切换成功", $"已切换账号：{user.Account}", "确定");
        }
    }
}