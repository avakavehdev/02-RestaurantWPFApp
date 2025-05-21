namespace RestApp.Model;

public class OrderItem  // Data Transfer Object (DTO)
{
    public int ID { get; set; }
    public string SpecialFeatures { get; set; }
    public int PaymentID { get; set; }
    public int NumberOfOrder { get; set; }
    public int MenuItemID { get; set; }

    public string MenuItemTitle { get; set; }
    public decimal Price { get; set; }
    public bool IsSelected { get; set; }
}
