namespace RestApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        string dbPath = Environment.CurrentDirectory + "\\DB\\ResturantDB.accdb";
        Settings.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + dbPath;
    }
}
