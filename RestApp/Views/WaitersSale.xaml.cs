namespace RestApp.Views;

public partial class WaitersSale : Window
{
    public WaitersSale()
    {
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        string str = "select * from [Waiter QuerySummery]";
        List<WaiterSalesDTO> waitersSalesData = DBHelper.GetWaitersSalesPerDay(str);
        lstSales.ItemsSource = null;
        lstSales.ItemsSource = waitersSalesData;
    }
}
