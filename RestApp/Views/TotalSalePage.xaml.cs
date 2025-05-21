namespace RestApp.Views;

public partial class TotalSalePage : Window
{
    public TotalSalePage()
    {
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        string str = "select [Date], Sum(SPaidAmount) as Total from [Waiter QuerySummery] Group By [Date]";
        List<TotalSaleDTO> waitersSalesData = DBHelper.GetTotalSalesPerDay(str);
        lstSales.ItemsSource = null;
        lstSales.ItemsSource = waitersSalesData;
    }
}
