


namespace RestApp.Views;

public partial class AssignWaiterPage : Window
{
    List<TableDataRecord> _selectedTables = new List<TableDataRecord>();
    public AssignWaiterPage(List<TableDataRecord> selectedTables)
    {
        InitializeComponent();
        _selectedTables = selectedTables;

        StringBuilder stringBuilder = new StringBuilder(); // The Context will be built in StringBuilder  
        foreach (var item in _selectedTables)
        {
            stringBuilder.Append(item.DBData.Rows[0]["TableNumber"].ToString()); // Rows[0] chon hamishe yedune ast. (Shomare miz)
            stringBuilder.Append(",");
        }
        stringBuilder.Remove(stringBuilder.Length - 1, 1); // Removing last Coma
        txtSelectedTables.Text = stringBuilder.ToString();
        LoadWaitersData();
    }
    void LoadWaitersData()
    {
        List<Waiter> Waiters = DBHelper.GetWaiters("select * from Waiter");  // Az database k khande shod, tazrigh mishe be ye listi.
        cmbWaiter.ItemsSource = Waiters;
        cmbWaiter.DisplayMemberPath = "Name";  // Bad k data ro dadim bhsh, gftim moghe namaiesh, esme waiter ro namaiesh bede.
        cmbWaiter.SelectedValuePath = "ID";   // vali vghti item'e select shode ro khastim, VALUsh ro bde b ma. (Unique) Baiad b joz name, ID ro ham dashte bashim. Shaiad 2 nafar, esmeshun shabihe ham bud.
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (cmbWaiter.SelectedValue == null)
        {
            MessageBox.Show("Select a waiter!");
            return;
        }

        int waiterID = int.Parse(cmbWaiter.SelectedValue.ToString());  // Yani har shakhsi ro entekhab kardi, selected valush mishe IDsh. (SelectedValue ro ID taEn kardim)
        foreach (var item in _selectedTables)
        {
            string query = $"update Tables set WaiterID={waiterID} " +
                $" where ID={item.Image.Tag}";
            DBHelper.ExecuteOnDatabase(query);
        }
        MessageBox.Show("Succeeded!");
    }
}
