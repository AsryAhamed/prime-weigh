using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Database Helper class for managing SQLite database operations
    /// Handles all CRUD operations for the weighing system
    /// </summary>
    public class DatabaseHelper
    {
        private string connectionString;
        private string dbPath;

        public DatabaseHelper()
        {
            // Set database path in application directory
            dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrimeWeighData.db");
            connectionString = $"Data Source={dbPath};Version=3;";
            
            // Initialize database if it doesn't exist
            InitializeDatabase();
        }

        /// <summary>
        /// Creates database and tables if they don't exist
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                // Create database file if it doesn't exist
                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                }

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // Create WeighingEntries table
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS WeighingEntries (
                            EntryID INTEGER PRIMARY KEY AUTOINCREMENT,
                            EntryDate TEXT NOT NULL,
                            EntryNo TEXT NOT NULL,
                            VehicleNo TEXT NOT NULL,
                            Item TEXT NOT NULL,
                            Customer TEXT NOT NULL,
                            InTime TEXT NOT NULL,
                            InDate TEXT NOT NULL,
                            FirstWeight REAL NOT NULL,
                            SecondWeight REAL,
                            NetWeight REAL,
                            Remarks TEXT,
                            OperationType TEXT NOT NULL,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Create Items master table
                    string createItemsTable = @"
                        CREATE TABLE IF NOT EXISTS Items (
                            ItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                            ItemName TEXT UNIQUE NOT NULL
                        )";

                    using (SQLiteCommand cmd = new SQLiteCommand(createItemsTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Create Customers master table
                    string createCustomersTable = @"
                        CREATE TABLE IF NOT EXISTS Customers (
                            CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
                            CustomerName TEXT UNIQUE NOT NULL
                        )";

                    using (SQLiteCommand cmd = new SQLiteCommand(createCustomersTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Insert default items if table is empty
                    InsertDefaultData(conn);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing database: {ex.Message}");
            }
        }

        /// <summary>
        /// Insert default master data for items and customers
        /// </summary>
        private void InsertDefaultData(SQLiteConnection conn)
        {
            // Check if Items table is empty
            string checkItemsQuery = "SELECT COUNT(*) FROM Items";
            using (SQLiteCommand cmd = new SQLiteCommand(checkItemsQuery, conn))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    // Insert default items
                    string[] defaultItems = { "Rice", "Wheat", "Sugar", "Cement", "Sand", "Gravel", "Coal", "Iron Ore" };
                    foreach (string item in defaultItems)
                    {
                        string insertQuery = "INSERT INTO Items (ItemName) VALUES (@ItemName)";
                        using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@ItemName", item);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            // Check if Customers table is empty
            string checkCustomersQuery = "SELECT COUNT(*) FROM Customers";
            using (SQLiteCommand cmd = new SQLiteCommand(checkCustomersQuery, conn))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    // Insert default customers
                    string[] defaultCustomers = { "ABC Industries", "XYZ Corporation", "Global Traders", "Prime Suppliers", "Metro Logistics" };
                    foreach (string customer in defaultCustomers)
                    {
                        string insertQuery = "INSERT INTO Customers (CustomerName) VALUES (@CustomerName)";
                        using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@CustomerName", customer);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Save a new weighing entry to the database
        /// </summary>
        public bool SaveWeighingEntry(WeighingEntry entry)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO WeighingEntries 
                        (EntryDate, EntryNo, VehicleNo, Item, Customer, InTime, InDate, 
                         FirstWeight, SecondWeight, NetWeight, Remarks, OperationType)
                        VALUES 
                        (@EntryDate, @EntryNo, @VehicleNo, @Item, @Customer, @InTime, @InDate,
                         @FirstWeight, @SecondWeight, @NetWeight, @Remarks, @OperationType)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntryDate", entry.EntryDate);
                        cmd.Parameters.AddWithValue("@EntryNo", entry.EntryNo);
                        cmd.Parameters.AddWithValue("@VehicleNo", entry.VehicleNo);
                        cmd.Parameters.AddWithValue("@Item", entry.Item);
                        cmd.Parameters.AddWithValue("@Customer", entry.Customer);
                        cmd.Parameters.AddWithValue("@InTime", entry.InTime);
                        cmd.Parameters.AddWithValue("@InDate", entry.InDate);
                        cmd.Parameters.AddWithValue("@FirstWeight", entry.FirstWeight);
                        cmd.Parameters.AddWithValue("@SecondWeight", entry.SecondWeight ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@NetWeight", entry.NetWeight ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Remarks", entry.Remarks ?? "");
                        cmd.Parameters.AddWithValue("@OperationType", entry.OperationType);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving entry: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing weighing entry
        /// </summary>
        public bool UpdateWeighingEntry(WeighingEntry entry)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE WeighingEntries 
                        SET EntryDate = @EntryDate, EntryNo = @EntryNo, VehicleNo = @VehicleNo,
                            Item = @Item, Customer = @Customer, InTime = @InTime, InDate = @InDate,
                            FirstWeight = @FirstWeight, SecondWeight = @SecondWeight, 
                            NetWeight = @NetWeight, Remarks = @Remarks, OperationType = @OperationType
                        WHERE EntryID = @EntryID";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntryID", entry.EntryID);
                        cmd.Parameters.AddWithValue("@EntryDate", entry.EntryDate);
                        cmd.Parameters.AddWithValue("@EntryNo", entry.EntryNo);
                        cmd.Parameters.AddWithValue("@VehicleNo", entry.VehicleNo);
                        cmd.Parameters.AddWithValue("@Item", entry.Item);
                        cmd.Parameters.AddWithValue("@Customer", entry.Customer);
                        cmd.Parameters.AddWithValue("@InTime", entry.InTime);
                        cmd.Parameters.AddWithValue("@InDate", entry.InDate);
                        cmd.Parameters.AddWithValue("@FirstWeight", entry.FirstWeight);
                        cmd.Parameters.AddWithValue("@SecondWeight", entry.SecondWeight ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@NetWeight", entry.NetWeight ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Remarks", entry.Remarks ?? "");
                        cmd.Parameters.AddWithValue("@OperationType", entry.OperationType);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating entry: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a weighing entry by ID
        /// </summary>
        public bool DeleteWeighingEntry(int entryID)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM WeighingEntries WHERE EntryID = @EntryID";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntryID", entryID);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting entry: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all weighing entries
        /// </summary>
        public DataTable GetAllWeighingEntries()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM WeighingEntries ORDER BY EntryID DESC";
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving entries: {ex.Message}");
            }
        }

        /// <summary>
        /// Get weighing entry by Entry Number
        /// </summary>
        public WeighingEntry GetWeighingEntryByNo(string entryNo)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM WeighingEntries WHERE EntryNo = @EntryNo";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntryNo", entryNo);
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new WeighingEntry
                                {
                                    EntryID = Convert.ToInt32(reader["EntryID"]),
                                    EntryDate = reader["EntryDate"].ToString(),
                                    EntryNo = reader["EntryNo"].ToString(),
                                    VehicleNo = reader["VehicleNo"].ToString(),
                                    Item = reader["Item"].ToString(),
                                    Customer = reader["Customer"].ToString(),
                                    InTime = reader["InTime"].ToString(),
                                    InDate = reader["InDate"].ToString(),
                                    FirstWeight = Convert.ToDouble(reader["FirstWeight"]),
                                    SecondWeight = reader["SecondWeight"] != DBNull.Value ? Convert.ToDouble(reader["SecondWeight"]) : (double?)null,
                                    NetWeight = reader["NetWeight"] != DBNull.Value ? Convert.ToDouble(reader["NetWeight"]) : (double?)null,
                                    Remarks = reader["Remarks"].ToString(),
                                    OperationType = reader["OperationType"].ToString()
                                };
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving entry: {ex.Message}");
            }
        }

        /// <summary>
        /// Get next entry number
        /// </summary>
        public string GetNextEntryNo()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT MAX(CAST(EntryNo AS INTEGER)) FROM WeighingEntries";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            int nextNo = Convert.ToInt32(result) + 1;
                            return nextNo.ToString();
                        }
                        else
                        {
                            return "1001"; // Starting entry number
                        }
                    }
                }
            }
            catch
            {
                return "1001";
            }
        }

        /// <summary>
        /// Get all items from master
        /// </summary>
        public List<string> GetAllItems()
        {
            List<string> items = new List<string>();
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT ItemName FROM Items ORDER BY ItemName";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(reader["ItemName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving items: {ex.Message}");
            }
            return items;
        }

        /// <summary>
        /// Get all customers from master
        /// </summary>
        public List<string> GetAllCustomers()
        {
            List<string> customers = new List<string>();
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT CustomerName FROM Customers ORDER BY CustomerName";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(reader["CustomerName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving customers: {ex.Message}");
            }
            return customers;
        }

        /// <summary>
        /// Add new item to master
        /// </summary>
        public bool AddItem(string itemName)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO Items (ItemName) VALUES (@ItemName)";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemName", itemName);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false; // Item already exists or error
            }
        }

        /// <summary>
        /// Add new customer to master
        /// </summary>
        public bool AddCustomer(string customerName)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO Customers (CustomerName) VALUES (@CustomerName)";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerName", customerName);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false; // Customer already exists or error
            }
        }
    }

    /// <summary>
    /// WeighingEntry model class
    /// </summary>
    public class WeighingEntry
    {
        public int EntryID { get; set; }
        public string EntryDate { get; set; }
        public string EntryNo { get; set; }
        public string VehicleNo { get; set; }
        public string Item { get; set; }
        public string Customer { get; set; }
        public string InTime { get; set; }
        public string InDate { get; set; }
        public double FirstWeight { get; set; }
        public double? SecondWeight { get; set; }
        public double? NetWeight { get; set; }
        public string Remarks { get; set; }
        public string OperationType { get; set; }
    }
}
