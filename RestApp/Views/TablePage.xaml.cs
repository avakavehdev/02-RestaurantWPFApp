


namespace RestApp;

public partial class TablePage : Window
{
    private string selectedTableID;
    List<TableDataRecord> tables = new List<TableDataRecord>();
    List<TableDataRecord> selectedTables = new List<TableDataRecord>();

    public TablePage()
    {
        InitializeComponent();
        OnStart();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            Refresh();
        }
    }
    private void Refresh()
    {
        Destroy();
        OnStart();
    }


    void Destroy()
    {
        ClearSelectedTables();  // In order to delete selectedList of tables (selectedTables)
        MainGrid.Children.RemoveRange(0, MainGrid.Children.Count);
        tables.Clear();
    }

    void OnStart()
    {
        List<int> tableIDs = ReadTablesCount();
        float tablesCount = tableIDs.Count;
        float tablesInEachRow = 6;
        float rowsCount = MathF.Round((tablesCount / tablesInEachRow), 0, MidpointRounding.ToPositiveInfinity);

        if (MainGrid.RowDefinitions.Count == 0)
        {
            for (int i = 0; i < rowsCount; i++)
            {
                MainGrid.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
            }
        }
        if (MainGrid.ColumnDefinitions.Count == 0)
        {
            for (int i = 0; i < tablesInEachRow; i++)
            {
                MainGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
            }
        }

        // CreatedTables
        int t = 0;
        for (int row = 0; row < rowsCount; row++)
        {
            for (int col = 0; col < tablesInEachRow; col++)
            {
                if (t < tablesCount)
                {
                    CreateImageControl(row, col, tableIDs[t]);
                }
                t++; // Each time that we have created a table, table count has been increased. 
            }
        }
    }

    void CreateImageControl(int row, int col, int tableID)
    {
        // Adding main image
        Image image = new Image();
        image.Cursor = Cursors.Hand;
        image.Tag = tableID;
        image.ToolTip = tableID;
        string imageURL = Environment.CurrentDirectory + "\\Images\\Table.png";
        image.Source = new BitmapImage(new Uri(imageURL));
        image.MouseDown += Image_MouseDown;  // Implement this Method, if this event has been happend.

        // Adding the image to a grid with generated details (Eveything that is written on the table pictures)
        Grid dGrid = CreateTableDetailsUI(image, tableID);


        // Setting Grid row and column in MainGrid
        MainGrid.Children.Add(dGrid);
        Grid.SetRow(dGrid, row);   // Each Table pic is located in a Grid, which has 8 rows.
        Grid.SetColumn(dGrid, col);
    }

    Grid CreateTableDetailsUI(Image tableImage, int tableID)
    {
        Grid detailGrid = new Grid();

        // Rows
        for (int i = 0; i < 8; i++)
        {
            detailGrid.RowDefinitions.Add(new RowDefinition()
            { Height = new GridLength(1, GridUnitType.Star) });
        }

        // Adding Main Image
        detailGrid.Children.Add(tableImage);
        Grid.SetRow(tableImage, 0);
        Grid.SetRowSpan(tableImage, 8);

        DataTable infoFormDB = GetTableInfo(tableID);
        TableDataRecord tableData_ = new TableDataRecord
        {
            Image = tableImage,
            DBData = infoFormDB,
        };
        tables.Add(tableData_);

        // Adding Header Label
        Label headerLabel = new Label
        {
            FontSize = 25,
            FontFamily = new FontFamily("Times New Roman"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Content = $"Table #{infoFormDB.Rows[0]["TableNumber"].ToString()}  Capacity={infoFormDB.Rows[0]["Capacity"].ToString()}",
            Tag = tableID,
            Cursor = Cursors.Hand
        };
        headerLabel.MouseDown += Label_MouseDown;
        detailGrid.Children.Add(headerLabel);
        Grid.SetRow(headerLabel, 2);

        // Adding Waiter Label
        Label waiterLabel = new Label
        {
            FontSize = 22,
            FontFamily = new FontFamily("Times New Roman"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Content = infoFormDB.Rows[0]["Name"].ToString(),
            Tag = tableID,
            Cursor = Cursors.Hand
        };
        waiterLabel.MouseDown += Label_MouseDown;
        detailGrid.Children.Add(waiterLabel);
        Grid.SetRow(waiterLabel, 4);

        return detailGrid;
    }

    private void Label_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            Label lbl = (Label)sender;
            selectedTableID = lbl.Tag.ToString();

            foreach (var item in tables)
            {
                if (item.Image.Tag.ToString() == lbl.Tag.ToString())
                {
                    item.Image.Opacity = 0.7;
                    selectedTables.Add(item);
                }
            }
        }
        else if (e.RightButton == MouseButtonState.Pressed)
        {
            ClearSelectedTables();
        }
    }

    private void Image_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            Image img = (Image)sender;
            selectedTableID = img.Tag.ToString();  // If u click on a table, u will have the Tag of that table
            img.Opacity = 0.7;
            var clickedTable = tables.Where(r => r.Image.Tag.ToString() == img.Tag.ToString()).FirstOrDefault();
            selectedTables.Add(clickedTable);
        }
        else if (e.RightButton == MouseButtonState.Pressed)
        {
            ClearSelectedTables();
        }
    }
    void ClearSelectedTables()
    {
        foreach (var item in tables)
        {
            item.Image.Opacity = 1;
        }
        selectedTables.Clear();
    }

    /// <summary>
    /// get table Info
    /// </summary>
    /// <param name="tableID"></param>
    /// <returns> TableNumber, Capacity, WaiterName</returns>
    DataTable GetTableInfo(int tableID)
    {
        string query = $"SELECT t.TableNumber, t.Capacity, w.Name FROM Tables as t " +
            $" INNER JOIN Waiter as w" +
            $" ON t.WaiterID=w.ID" +
            $" WHERE t.ID={tableID}";
        DataTable result = DBHelper.ExecuteQuery(query);
        return result;
    }

    List<int> ReadTablesCount()
    {
        string query = "SELECT * FROM Tables";
        DataTable dataTable = DBHelper.ExecuteQuery(query);
        List<int> tableIDs = new List<int>();
        foreach (DataRow row in dataTable.Rows)  // DataRow comes from a library
        {
            string id = row[0].ToString();
            tableIDs.Add(int.Parse(id));
        }
        return tableIDs;
    }

    private void btnAssignToWaiter_Click(object sender, RoutedEventArgs e)
    {
        if (selectedTables.Count == 0)
        {
            MessageBox.Show("No Table is selected", "Warninmg", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;  // Return is for the Methode => Get out of the Method
        }
        AssignWaiterPage wPage = new AssignWaiterPage(selectedTables);
        wPage.ShowDialog();
        Refresh();
    }

    private void btnOrder_Click(object sender, RoutedEventArgs e)
    {
        if (selectedTables.Count == 0)
        {
            MessageBox.Show("No Table is selected", "Warninmg", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (selectedTables.Count > 1)
        {
            MessageBox.Show("You can take an order just for one table", "Warninmg", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        TakeOrderPage tPage = new TakeOrderPage(selectedTables.First());  // In order to take an order, just one Table should be clicked. 
        tPage.ShowDialog();
    }

    private void btnPayment_Click(object sender, RoutedEventArgs e)
    {
        PaymentPage paymentPage = new PaymentPage();
        paymentPage.ShowDialog();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void btnWaiterReport_Click(object sender, RoutedEventArgs e)
    {
        WaitersSale waitersSale = new WaitersSale();
        waitersSale.Show();
    }

    private void btnTotalSaleReport_Click(object sender, RoutedEventArgs e)
    {
        TotalSalePage ts = new TotalSalePage();
        ts.Show();
    }

    private void TablePage_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        ClearSelectedTables();
    }

    private void UIElement_OnMouseDown_(object sender, MouseButtonEventArgs e)
    {
        ClearSelectedTables();
    }
}

public record TableDataRecord // Record: It will be used in order to keep data
{
    public Image Image { get; set; }
    public DataTable DBData { get; set; }
}
