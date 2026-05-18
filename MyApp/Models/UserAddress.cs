using SQLite;
namespace MyApp.Models
{
    public class UserAddress
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Address { get; set; }
    }
}