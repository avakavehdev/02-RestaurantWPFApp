namespace RestApp.Model;

public class MenuItem_R
{
    public int ID { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public int MenuItemTypeId { get; set; }
}
public enum MenuItemType
{
    Food = 0,
    Drink = 1,
    Dessert = 2
}

