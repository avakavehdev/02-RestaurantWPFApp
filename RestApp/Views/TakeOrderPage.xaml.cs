

using System.Collections.ObjectModel;

namespace RestApp.Views;

public partial class TakeOrderPage : Window
{
    ObservableCollection<OrderItem> orderedItems = new();
    TableDataRecord _tableData;
    List<MenuItem_R> menuItems;
    StringBuilder report = new StringBuilder();


    public TakeOrderPage(TableDataRecord tableData)  // In order to get an order, a table should be clicked.
    {
        InitializeComponent();
        _tableData = tableData;

        menuItems = DBHelper.GetMenuItems("Select * from MenuItems");
        cmbFoods.ItemsSource = menuItems.Where(r => r.MenuItemTypeId == (int)MenuItemType.Food);
        cmbFoods.DisplayMemberPath = "Title";
        cmbFoods.SelectedValuePath = "ID";

        cmbDrinks.ItemsSource = menuItems.Where(r => r.MenuItemTypeId == (int)MenuItemType.Drink);
        cmbDrinks.DisplayMemberPath = "Title";
        cmbDrinks.SelectedValuePath = "ID";

        cmbDesserts.ItemsSource = menuItems.Where(r => r.MenuItemTypeId == (int)MenuItemType.Dessert);
        cmbDesserts.DisplayMemberPath = "Title";
        cmbDesserts.SelectedValuePath = "ID";
    }

    int FakeId = 0;
    private void btnAddToList_Click(object sender, RoutedEventArgs e)
    {
        if ((cmbFoods.Text == "" && cmbDrinks.Text == "" && cmbDesserts.Text == "") || txtNumberOfOrder.Text == "" || txtSpecialFeatures.Text == "")
        {
            MessageBox.Show("Please fill the required fields!", "", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
      
        if (string.IsNullOrEmpty(cmbFoods.Text) == false)
        {
            NewMethod((MenuItem_R)cmbFoods.SelectedItem);
        }
        if (string.IsNullOrEmpty(cmbDrinks.Text) == false)
            {
                NewMethod((MenuItem_R)cmbDrinks.SelectedItem);
            }
        if (string.IsNullOrEmpty(cmbDesserts.Text) == false)
            {
            NewMethod((MenuItem_R)cmbDesserts.SelectedItem);
            }
        cmbFoods.Text = "";
        cmbDrinks.Text = "";
        cmbDesserts.Text = "";
    }

    private void NewMethod(MenuItem_R r)
    {
        orderedItems.Add(new OrderItem
        {
            NumberOfOrder = int.Parse(txtNumberOfOrder.Text),
            SpecialFeatures = txtSpecialFeatures.Text,
            MenuItemID = r.ID,
            MenuItemTitle = r.Title,
            ID = FakeId++
        });
        lstOrderItems.ItemsSource = null;
        lstOrderItems.ItemsSource = orderedItems;
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(txtNumberOfOrder.Text, out int num) == false)
        {
            MessageBox.Show("Order Number should be a Number!", "", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (txtDate.Text == "" || orderedItems.Count < 1)
        {
            MessageBox.Show("Please fill the required fiels!", "", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Get last Order Code
        string getOrderCodeQuery = "select Max(OrderCode) as OrderCode From [Order]";
        DataTable getOrderCodeDataTable = DBHelper.ExecuteQuery(getOrderCodeQuery);
        string MaxOrderCode = getOrderCodeDataTable.Rows[0][0].ToString();
        if (MaxOrderCode == "")
        {
            MaxOrderCode = "0";
        }

        int orderCode = int.Parse(MaxOrderCode) + 1;
        report.AppendLine($"Order Code = {orderCode.ToString()}");
        string tableNumber = _tableData.DBData.Rows[0]["TableNumber"].ToString();
        report.AppendLine($"Table Number = {tableNumber} ");
        report.AppendLine("------------------------------------");
        report.AppendLine("Order Items: ");

        // Insert Order
        string orderInsertQuery = $"Insert into [Order] (OrderCode,[Date],[TableID],Tip)" +
            $" Values({(orderCode).ToString()} " +
            $", {"'" + txtDate.Text + "'"}, {_tableData.Image.Tag}, {"'0'"})";
        DBHelper.ExecuteOnDatabase(orderInsertQuery);

        //Get Inserted Order ID
        string getOrderIDQuery = "select Max(ID) From [Order]";  // => Akharin ID k sabt shode chi bude.
        DataTable getOrderIDDataTable = DBHelper.ExecuteQuery(getOrderIDQuery);
        string MaxOrderID = getOrderIDDataTable.Rows[0][0].ToString();

        // Insert Order Items 
        decimal totalPrice = 0;
        foreach (var item in orderedItems)
        {
            string insertQuery = $"Insert into OrderItem (SpecialFeatures, NumberOfOrder, MenuItemID, PaymentID, OrderID) Values({"'" + item.SpecialFeatures + "'"},{item.NumberOfOrder}" +
                $", {item.MenuItemID}, {0}, {MaxOrderID})";
            item.Price = menuItems.Where(r => r.ID == item.MenuItemID).FirstOrDefault().Price;
            decimal cPrice = item.Price * item.NumberOfOrder;
            totalPrice += cPrice;
            report.AppendLine($"Item: {item.MenuItemTitle}      Number: {item.NumberOfOrder}        Price: {(cPrice).ToString("###,###")}$");
            DBHelper.ExecuteOnDatabase(insertQuery);
        }
        report.AppendLine("------------------------------------");
        report.AppendLine($"Total Price: {totalPrice.ToString("###,###")}$");
        report.AppendLine($"Order Date: {txtDate.Text}");
        Print();
        MessageBox.Show("Successfully Inserted!", "", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    void Print()
    {
        PrintDialog printDialog = new PrintDialog();
        if ((bool)printDialog.ShowDialog().GetValueOrDefault())
        {
            FlowDocument flowDocument = new FlowDocument();
            foreach (string line in report.ToString().Split('\n'))
            {
                Paragraph myParagraph = new Paragraph();
                myParagraph.Margin = new Thickness(0);
                myParagraph.Inlines.Add(new Run(line));
                flowDocument.Blocks.Add(myParagraph);
            }
            DocumentPaginator paginator = ((IDocumentPaginatorSource)flowDocument).DocumentPaginator;
            printDialog.PrintDocument(paginator, "");
        }
    }

    private void btnList_Click(object sender, RoutedEventArgs e)
    {
        OrdersListPage ordersList = new OrdersListPage();
        ordersList.Show();
    }

    private void BtnRemoveFromList_OnClick(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Are you sure?", "Deleting Item...", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            OrderItem selected = (OrderItem)lstOrderItems.SelectedItem;
            orderedItems.Remove(selected);
            lstOrderItems.ItemsSource = null;
            lstOrderItems.ItemsSource = orderedItems;
        }
    }
}
