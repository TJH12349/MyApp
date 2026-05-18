using SQLite;
namespace MyApp.Models
{
    public class AppUser
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Account { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}