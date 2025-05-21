namespace RestApp.Model;

public class Order
{
    public int ID { get; set; }
    public int OrderCode { get; set; }
    public DateTime Date { get; set; }
    public int TableID { get; set; }
    public Decimal Tip { get; set; }
    public int TableNumber { get; set; }
}
