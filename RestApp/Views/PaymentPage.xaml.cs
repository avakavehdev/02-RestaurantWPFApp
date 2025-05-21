namespace RestApp.Views;

public partial class PaymentPage : Window
{
    public PaymentPage()
    {
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        string str = "select o.*,t.TableNumber from [Order] as o inner join Tables as t " +
           "on o.TableID = t.ID";
        List<Order> orders = DBHelper.GetOrders(str);
        lstOrders.ItemsSource = null;
        lstOrders.ItemsSource = orders;
    }

    private void btnItems_Click(object sender, RoutedEventArgs e)
    {
        Order selectedOrder = lstOrders.SelectedItem as Order;
        if (selectedOrder != null)
        {
            PaymentDetailsPage listPage = new PaymentDetailsPage(selectedOrder.ID);
            listPage.ShowDialog();
        }
    }
}
