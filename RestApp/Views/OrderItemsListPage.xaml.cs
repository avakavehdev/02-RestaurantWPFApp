namespace RestApp.Views;

public partial class OrderItemsListPage : Window
{
    int _orderID;
    List<OrderItem> orders; // Ta hamejaye code bhsh dastresi dashte bashim
    public OrderItemsListPage(int orderID)  // Baraye un Orderi k select kardim
    {
        _orderID = orderID;
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        // Join baraye ine k mikhaim bedunim har OrderItem che MenuItemE bude. => fght ye Onvane'e
        string str = $"select o.*, m.Title, m.Price from [OrderItem] as o inner join MenuItems as m " +
           $"on o.MenuItemID = m.ID where o.OrderID={_orderID}";
        orders = DBHelper.GetOrderItems(str);
        lstOrderItems.ItemsSource = null;
        lstOrderItems.ItemsSource = orders;
    }


    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        OrderItem selectedOrderItem = lstOrderItems.SelectedItem as OrderItem;
        if (selectedOrderItem != null)
        {
            DBHelper.ExecuteOnDatabase($"delete from [OrderItem] where ID={selectedOrderItem.ID}");
            LoadData();
            MessageBox.Show("Deleted Successfully!");
        }
    }
}
