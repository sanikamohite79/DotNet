
using MySql.Data.MySqlClient;

public class Program
{
    static void Main(string[] args)
    {
        MySqlConnection connection = new MySqlConnection(connectionString: "server=localhost;database=ProductDatabase;user=root;password=password;");

        try
        {
            connection.Open();
            Console.WriteLine("Database connection successful.");
        

        string createTableSql = "CREATE TABLE IF NOT EXISTS products (" + "id INT AUTO_INCREMENT PRIMARY KEY," +"Title VARCHAR(255) NOT NULL," +"Description VARCHAR(255) NOT NULL)";

        string insertDataSql = "INSERT INTO products (Title, Description) VALUES (@Title, @Description)";
        MySqlCommand insertCommand = new MySqlCommand(insertDataSql, connection);
        insertCommand.Parameters.AddWithValue("@Title", "Desk");
        insertCommand.Parameters.AddWithValue("@Description", "This is a sample product description.");
        insertCommand.ExecuteNonQuery();

        string selectDataSql = "SELECT * FROM products";
        MySqlCommand selectCommand = new MySqlCommand(selectDataSql, connection);
            using (MySqlDataReader reader = selectCommand.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"Id: {reader["id"]}, Title: {reader["Title"]}, Description: {reader["Description"]}");
                }
            }
        insertCommand.ExecuteNonQuery();    


        string UpdateDataSql = "UPDATE products SET Title = @Title, Description = @Description WHERE id = @Id";
        MySqlCommand updateCommand = new MySqlCommand(UpdateDataSql, connection);   
        updateCommand.Parameters.AddWithValue("@Id", 1);
        updateCommand.Parameters.AddWithValue("@Title", "Updated Desk");    
        updateCommand.Parameters.AddWithValue("@Description", "This is an updated product description.");
        updateCommand.ExecuteNonQuery();

        string deleteDataSql = "DELETE FROM products WHERE id = @Id";
        MySqlCommand deleteCommand = new MySqlCommand(deleteDataSql, connection);   
        deleteCommand.Parameters.AddWithValue("@Id", 1);
        deleteCommand.ExecuteNonQuery();

        }

        catch (Exception ex)
        {
            Console.WriteLine($"Database connection failed: {ex.Message}");
            return;
        }

        finally
        {
            connection.Close();
            Console.WriteLine("Database connection closed.");
        }
    
    }
               
}