using MySql.Data.MySqlClient;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class ProductRepository
    {
        
        string _connectionString = "server=localhost;database=ProductDatabase;user=root;password=password;";

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public ProductRepository()
        {
            string _connectionString = "server=localhost;database=ProductDatabase;user=root;password=password;";
            MySqlConnection connection = new MySqlConnection(_connectionString);
            connection.ConnectionString = _connectionString; 
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products =new List<Product>();
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM products";
                MySqlCommand command = new MySqlCommand(query, connection);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString()
                        };
                        products.Add(product);
                    }
                }
            }
            return products;
        }

        public bool AddProduct(Product product)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO products (Title, Description) VALUES (@Title, @Description)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Title", product.Title);
                command.Parameters.AddWithValue("@Description", product.Description);
                command.ExecuteNonQuery();
                return true;
                
            }
        }

        public bool UpdateProduct(Product product)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "UPDATE products SET Title = @Title, Description = @Description WHERE id = @Id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@Title", product.Title);
                command.Parameters.AddWithValue("@Description", product.Description);
                command.ExecuteNonQuery();
                return true;
            }
        }


        public bool DeleteProduct(int productId)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM products WHERE id = @Id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", productId);
                command.ExecuteNonQuery();
                return true;
            }
        }
   
    
    }
}
