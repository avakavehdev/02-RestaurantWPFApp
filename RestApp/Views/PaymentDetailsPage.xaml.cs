

namespace RestApp.Views;

// Dar DB baraye OrderItem va Payment ertebat nasaz. Chon injuri ehtemalan nazare Payment ro sefr bezarim.
public partial class PaymentDetailsPage : Window
{
    int _orderID;
    List<OrderItem> orders;
    decimal totalPrice = 0;
    decimal tip = 0;
    decimal discount = 0;

    public PaymentDetailsPage(int orderID)
    {
        _orderID = orderID;
        InitializeComponent();
        LoadData();
    }

    public void LoadData()
    {
        string str = $"select oi.*, mi.Title, mi.Price from [OrderItem] as oi inner join MenuItems as mi " +
           $"on oi.MenuItemID = mi.ID where oi.OrderID={_orderID} and PaymentID=0";
        orders = DBHelper.GetOrderItems(str);
        lstOrderItems.ItemsSource = null;
        lstOrderItems.ItemsSource = orders;
    }

    private void btnSavePayment_Click(object sender, RoutedEventArgs e)
    {
        if (decimal.TryParse(txtTip.Text, out decimal c) == false)
            c = 0;
        if (decimal.TryParse(txtDiscount.Text, out decimal cx) == false)
            cx = 0;

        string insertQuery = $"Insert into Payment (PaidAmount, [Date], Discount, Tip) Values({totalPrice},{"'" + DateTime.Now + "'"}" +
         $", {cx}, {c})";
        DBHelper.ExecuteOnDatabase(insertQuery);

        string getPaymentIDQuery = "select Max(ID) From [Payment]";  // => Last ID that has been saved.
        DataTable getPaymentIDDataTable = DBHelper.ExecuteQuery(getPaymentIDQuery);
        string LastPaymentID = getPaymentIDDataTable.Rows[0][0].ToString();

        foreach (var item in orders.Where(r => r.IsSelected == true))
        {
            string updateQuery = $"Update OrderItem set PaymentID = {LastPaymentID} where" +
                $" ID = {item.ID}";
            DBHelper.ExecuteOnDatabase(updateQuery);
        }
        MessageBox.Show("Paying has done!");
        LoadData();
    }

    private void btnCalculatePrice_Click(object sender, RoutedEventArgs e)
    {
        decimal sum = 0;
        foreach (var item in orders.Where(r => r.IsSelected == true))
        {
            decimal currentPrice = item.Price * item.NumberOfOrder;
            sum += currentPrice;
        }
        sum = sum - discount + tip;
        totalPrice = sum;
        txtTotalPrice.Text = sum.ToString() + "$";
    }

    private void txtDiscount_TextChanged(object sender, TextChangedEventArgs e)  //When discount changes, method "btnCalculatePrice_Click" should be implemendet again.
    {
        if (decimal.TryParse(txtDiscount.Text, out decimal s) == false) return;  //agar tush adad nabud, return kon k inja error nade.(Sai kon tabdik kni b decimal. age natunesti, return kn)
        discount = s;
        btnCalculatePrice_Click(this, null);
    }

    private void txtTip_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (decimal.TryParse(txtTip.Text, out decimal s) == false) return;
        tip = s;
        btnCalculatePrice_Click(this, null);
    }
}
