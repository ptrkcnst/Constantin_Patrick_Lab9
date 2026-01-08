using SQLite;
using SQLiteNetExtensions.Attributes;

namespace constantin_patrick_Lab9.Models;

public class ListProduct
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [ForeignKey(typeof(ShopList))]
    public int ShopListID { get; set; }

    public int ProductID { get; set; }
}
