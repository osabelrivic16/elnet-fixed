using System;
using System.Data;
using MySql.Data.MySqlClient;

public class SQLConnect : IDisposable
{
    private string connectionString;
    private MySqlConnection conn;

    public SQLConnect()
    {
        try
        {
            string server = "127.0.0.1";
            string port = "3306";
            string db = "gymdb";
            string user = "root";
            string pass = "root";

            connectionString = $"server={server};port={port};database={db};uid={user};pwd={pass};";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Error loading environment variables: {ex.Message}");
        }
    }

    public MySqlConnection connectSql()
    {
        try{
            conn = new MySqlConnection(connectionString);
            conn.Open();

            //Check if connection to database is succesful
            Console.WriteLine(conn.State == ConnectionState.Open ? "✅ Database Connection successful" : "❌ Database connection failed!");
            return conn;

        } catch (Exception ex) {
            Console.WriteLine("Error connecting to database: " + ex.Message);
            return null;
        }
    }

    //Ensures proper cleanup of the database connection.
    public void Dispose()
    {
        if (conn != null)
        {
            conn.Close();
            conn.Dispose();
            Console.WriteLine("🔌 Database connection closed.");
        }
    }

}