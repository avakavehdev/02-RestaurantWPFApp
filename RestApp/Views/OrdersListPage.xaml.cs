namespace RestApp.Views;

public partial class OrdersListPage : Window
{
    public OrdersListPage()
    {
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        string str = "select o.*,t.TableNumber from [Order] as o inner join Tables as t " +
           "on o.TableID = t.ID";  // Chon TableID ro mikhaim, majbur shodim Join knim.
        List<Order> orders = DBHelper.GetOrders(str);
        lstOrders.ItemsSource = null;
        lstOrders.ItemsSource = orders;
    }


    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        Order selectedOrder = lstOrders.SelectedItem as Order;
        if (selectedOrder != null)
        {
            DBHelper.ExecuteOnDatabase($"delete from [Order] where ID={selectedOrder.ID}");
            LoadData();
            MessageBox.Show("Deleted Successfully!");
        }
    }

    private void btnItems_Click(object sender, RoutedEventArgs e)
    {
        Order selectedOrder = lstOrders.SelectedItem as Order;
        if (selectedOrder != null)
        {
            OrderItemsListPage listPage = new OrderItemsListPage(selectedOrder.ID);
            listPage.ShowDialog();
        }
    }
}
