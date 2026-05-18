using SQLite;
namespace MyApp.Models
{
    public class Favorite
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }
    }
}