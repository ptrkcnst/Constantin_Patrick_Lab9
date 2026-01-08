using SQLite;
using SQLiteNetExtensions.Attributes;

namespace constantin_patrick_Lab9.Models;

public class Product
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public string Description { get; set; } = string.Empty;

    [OneToMany]
    public List<ListProduct> ListProducts { get; set; } = new();
}
