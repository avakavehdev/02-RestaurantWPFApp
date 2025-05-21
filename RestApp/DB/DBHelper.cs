using System.Data.OleDb;

namespace RestApp.DB;

public static class DBHelper
{
    public static DataTable ExecuteQuery(string query)  // (1) Reading data from database (with dataTable)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, ole);
        DataTable dataTable = new DataTable();
        dataAdapter.Fill(dataTable);
        ole.Close();
        return dataTable;
    }

    public static void ExecuteOnDatabase(string query) // (2) For insert, update & delete (Just query will be changed)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        command.ExecuteNonQuery();  // NonQuery means that the Query doesn't return anything at the end (like Update, Insert & Delete)
        ole.Close();
    }

    public static List<Waiter> GetWaiters(string query)  // (3) Reading data from database (List) 
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<Waiter> dbWaiters = new List<Waiter>();
        while (dr.Read()) // As long as "dr" is being read 
        {
            // Goftim dune dune bekhun va harkodum ro k khundi, tazrigh kon b ye waiter
            Waiter w = new Waiter()  // Narenji'ha esmeshun tu database'e (YejuraE darim data'ha ro b shekle C#'E darmiarim, mikonimesh ye list)
            {
                ID = dr.GetInt32("ID"),
                Name = dr.GetString("Name"),
            };
            dbWaiters.Add(w);
        }
        ole.Close();
        return dbWaiters;
    }

    public static List<OrderItem> GetOrderItems(string query)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new(connectionString);
        ole.Open();
        OleDbCommand command = new(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<OrderItem> dbOrders = new();
        while (dr.Read())
        {
            OrderItem w = new OrderItem()
            {
                ID = dr.GetInt32("ID"),
                MenuItemTitle = dr.GetString("Title"),
                NumberOfOrder = dr.GetInt32("NumberOfOrder"),
                SpecialFeatures = dr.GetString("SpecialFeatures"),
                Price = dr.GetDecimal("Price")
            };
            dbOrders.Add(w);
        }
        ole.Close();
        return dbOrders;
    }

    public static List<Order> GetOrders(string query)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<Order> dbOrders = new List<Order>();
        while (dr.Read())
        {
            Order w = new Order()
            {
                ID = dr.GetInt32("ID"),
                Date = dr.GetDateTime("Date"),
                OrderCode = dr.GetInt16("OrderCode"),
                TableID = dr.GetInt32("TableID"),
                TableNumber = dr.GetInt32("TableNumber"),
                Tip = dr.GetDecimal("Tip")
            };
            dbOrders.Add(w);
        }
        ole.Close();
        return dbOrders;
    }
    public static List<WaiterSalesDTO> GetWaitersSalesPerDay(string query)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<WaiterSalesDTO> listWaitersSales = new List<WaiterSalesDTO>();
        while (dr.Read())
        {
            WaiterSalesDTO w = new WaiterSalesDTO()
            {
                Date = dr.GetDateTime("Date"),
                Name = dr.GetString("Name"),
                SPaidAmount = dr.GetDecimal("SPaidAmount"),
            };
            listWaitersSales.Add(w);
        }
        ole.Close();
        return listWaitersSales;
    }

    public static List<TotalSaleDTO> GetTotalSalesPerDay(string query)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<TotalSaleDTO> listTotalSale = new List<TotalSaleDTO>();
        while (dr.Read())
        {
            TotalSaleDTO w = new TotalSaleDTO()
            {
                Date = dr.GetDateTime("Date"),
                SPaidAmount = dr.GetDecimal("Total"),
            };
            listTotalSale.Add(w);
        }
        ole.Close();
        return listTotalSale;
    }

    public static List<MenuItem_R> GetMenuItems(string query)
    {
        string connectionString = Settings.ConnectionString;
        OleDbConnection ole = new OleDbConnection(connectionString);
        ole.Open();
        OleDbCommand command = new OleDbCommand(query, ole);
        OleDbDataReader dr = command.ExecuteReader();
        List<MenuItem_R> dbMenuItems = new List<MenuItem_R>();
        while (dr.Read())
        {
            MenuItem_R w = new()
            {
                ID = dr.GetInt32("ID"),
                Title = dr.GetString("Title"),
                Price = dr.GetDecimal("Price"),
                MenuItemTypeId = dr.GetInt32("TypeId")
            };
            dbMenuItems.Add(w);
        }
        ole.Close();
        return dbMenuItems;
    }
}
