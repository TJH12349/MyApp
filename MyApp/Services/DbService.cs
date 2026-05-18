using SQLite;
using MyApp.Models;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace MyApp.Services
{
    public class DbService
    {
        private readonly SQLiteConnection _db;

        public DbService()
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "myapp.db3");
            _db = new SQLiteConnection(path);

            _db.CreateTable<AppUser>();
            _db.CreateTable<Food>();
            _db.CreateTable<Order>();
            _db.CreateTable<Favorite>();

            InitData();
        }

        private void InitData()
        {
            _db.DropTable<Food>();
            _db.CreateTable<Food>();

            // Xi'an 6
            _db.Insert(new Food { City = "Xi'an", Name = "Kudaomian", Desc = "Classic wide noodles", Price = 12, Image = "kudaomian.jpg" });
            _db.Insert(new Food { City = "Xi'an", Name = "Lamb Paomo", Desc = "Famous traditional food", Price = 25, Image = "yangroupaomo.jpg" });
            _db.Insert(new Food { City = "Xi'an", Name = "Beef Ball Soup", Desc = "Spicy warm breakfast", Price = 8, Image = "hulatang.jpg" });
            _db.Insert(new Food { City = "Xi'an", Name = "Qinzhen Liangpi", Desc = "Cold & spicy noodles", Price = 7, Image = "qinzhenliangpi.jpg" });
            _db.Insert(new Food { City = "Xi'an", Name = "Zenggao", Desc = "Sweet sticky rice cake", Price = 6, Image = "zenggao.jpg" });
            _db.Insert(new Food { City = "Xi'an", Name = "Qiaomian Hele", Desc = "Healthy buckwheat noodles", Price = 10, Image = "qiaomianhele.jpg" });

            // Xianyang 6
            _db.Insert(new Food { City = "Xianyang", Name = "Sanyuan Oil Cake", Desc = "Crispy sweet cake", Price = 5, Image = "yougao.jpg" });
            _db.Insert(new Food { City = "Xianyang", Name = "Qianzhou Guokui", Desc = "Traditional dry bread", Price = 6, Image = "guokui.jpg" });
            _db.Insert(new Food { City = "Xianyang", Name = "Puji Roasted Chicken", Desc = "Braised tasty chicken", Price = 28, Image = "shaoji.jpg" });
            _db.Insert(new Food { City = "Xianyang", Name = "Spicy Lamb Blood", Desc = "Local spicy snack", Price = 15, Image = "yangxue.jpg" });
            _db.Insert(new Food { City = "Xianyang", Name = "Huitong Noodles", Desc = "Popular local noodles", Price = 10, Image = "huitongmian.jpg" });
            _db.Insert(new Food { City = "Xianyang", Name = "Xianyang Rice Noodles", Desc = "Smooth cold noodles", Price = 7, Image = "xianyangmianpi.jpg" });

            // Weinan 6
            _db.Insert(new Food { City = "Weinan", Name = "Tongguan Roujiamo", Desc = "Crispy meat burger", Price = 9, Image = "tongguanroujiamo.jpg" });
            _db.Insert(new Food { City = "Weinan", Name = "Lamb Soup", Desc = "Fresh & warm soup", Price = 22, Image = "shuishanyangrou.jpg" });
            _db.Insert(new Food { City = "Weinan", Name = "Shichen Bun", Desc = "Traditional breakfast", Price = 4, Image = "shichenbaozi.jpg" });
            _db.Insert(new Food { City = "Weinan", Name = "Xuemian", Desc = "Ancient Chinese noodles", Price = 11, Image = "xuemian.jpg" });
            _db.Insert(new Food { City = "Weinan", Name = "Fuping Persimmon Cake", Desc = "Sweet local snack", Price = 15, Image = "shiping.jpg" });
            _db.Insert(new Food { City = "Weinan", Name = "Qiongguo Candy", Desc = "Crispy traditional sweet", Price = 8, Image = "qionguotang.jpg" });

            // Ankang 6
            _db.Insert(new Food { City = "Ankang", Name = "Ankang Steamed Noodles", Desc = "Famous southern snack", Price = 7, Image = "zhengmian.jpg" });
            _db.Insert(new Food { City = "Ankang", Name = "Kangkang Mo", Desc = "Crispy baked bread", Price = 5, Image = "kangkangmo.jpg" });
            _db.Insert(new Food { City = "Ankang", Name = "Hanyin Crispy Cake", Desc = "Flaky crispy pastry", Price = 6, Image = "subing.jpg" });
            _db.Insert(new Food { City = "Ankang", Name = "Baihe Meat Cake", Desc = "Local steamed food", Price = 20, Image = "rougao.jpg" });
            _db.Insert(new Food { City = "Ankang", Name = "Steamed Pork", Desc = "Braised tasty pork", Price = 26, Image = "zhengrou.jpg" });
            _db.Insert(new Food { City = "Ankang", Name = "Ziyang Steamed Pot", Desc = "Traditional big dish", Price = 38, Image = "zhengpenzi.jpg" });

            // Hanzhong 6
            _db.Insert(new Food { City = "Hanzhong", Name = "Hanzhong Rice Noodles", Desc = "Classic local noodles", Price = 6, Image = "repipi.jpg" });
            _db.Insert(new Food { City = "Hanzhong", Name = "Vegetable Tofu", Desc = "Healthy tofu food", Price = 4, Image = "caidoufu.jpg" });
            _db.Insert(new Food { City = "Hanzhong", Name = "Jiangshui Noodles", Desc = "Sour tasty noodles", Price = 9, Image = "jiangshuimian.jpg" });
            _db.Insert(new Food { City = "Hanzhong", Name = "Spicy Chicken", Desc = "Spicy local chicken", Price = 25, Image = "malaji.jpg" });
            _db.Insert(new Food { City = "Hanzhong", Name = "Zaogao Mo", Desc = "Sweet date bread", Price = 7, Image = "zaogaomo.jpg" });
            _db.Insert(new Food { City = "Hanzhong", Name = "Baohe Fish", Desc = "Fresh river fish", Price = 32, Image = "baoheyu.jpg" });
        }

        #region User
        public AppUser? Login(string account, string pwd)
            => _db.Table<AppUser>().FirstOrDefault(x => x.Account == account && x.Password == pwd);

        public bool Register(AppUser user)
        {
            if (_db.Table<AppUser>().Any(x => x.Account == user.Account)) return false;
            _db.Insert(user);
            return true;
        }

        public List<AppUser> GetAllUsers()
            => _db.Table<AppUser>().ToList();
        #endregion

        #region Food
        public List<Food> GetFoodsByCity(string city)
            => _db.Table<Food>().Where(x => x.City == city).ToList();
        #endregion

        #region Order
        public void AddOrder(Order order) => _db.Insert(order);
        public List<Order> GetMyOrders(int uid)
            => _db.Table<Order>().Where(x => x.UserId == uid).OrderByDescending(x => x.CreateTime).ToList();
        #endregion

        #region Favorite
        public void AddFavorite(int uid, int fid)
        {
            if (!IsFavorite(uid, fid))
                _db.Insert(new Favorite { UserId = uid, FoodId = fid });
        }

        public bool IsFavorite(int uid, int fid)
            => _db.Table<Favorite>().Any(x => x.UserId == uid && x.FoodId == fid);

        public List<Food> GetMyFavorites(int uid)
        {
            var query = from f in _db.Table<Favorite>()
                        join food in _db.Table<Food>() on f.FoodId equals food.Id
                        where f.UserId == uid
                        select food;
            return query.ToList();
        }
        #endregion
    }
}