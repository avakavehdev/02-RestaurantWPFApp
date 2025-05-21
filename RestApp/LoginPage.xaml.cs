namespace RestApp;

public partial class LoginPage : Window
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, RoutedEventArgs e)
    {
        string query = $"select * from [User] where UserName='{txtUserName.Text}' and Password = '{txtPassword.Password}'";
        DataTable dt = DBHelper.ExecuteQuery(query);

        if (dt.Rows.Count > 0)  // When this user is availabe, go to the main page
        {
            TablePage tablePage = new TablePage();
            tablePage.Show();
            this.Hide();  // Now LoginPage should be hidden.
        }
        else
        {
            Errormessage.Text = "Username or Password is incorrect!";
        }
    }
}
