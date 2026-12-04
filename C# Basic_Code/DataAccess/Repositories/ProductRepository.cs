// using MySql.Data.MySqlClient;
// using DataAccess.Models;

// namespace DataAccess.Repositories
// {
//     public class ProductRepository
//     {
//         private readonly string _connectionString= "server=localhost;database=your_database;user=root;password=password;";

//         public ProductRepository(string connectionString)
//         {
//             _connectionString = connectionString;
//         }

//         public List<Product> GetAllProducts()
//         {
//             var products = new List<Product>();

//             using (var connection = new MySqlConnection(_connectionString))
//             {
//                 connection.Open();
//                 var command = new MySqlCommand("SELECT Id, Title, Description FROM Products", connection);
//                 using (var reader = command.ExecuteReader())
//                 {
//                     while (reader.Read())
//                     {
//                         var product = new Product
//                         {
//                             Id = reader.GetInt32("Id"),
//                             Title = reader.GetString("Title"),
//                             Description = reader.GetString("Description")
//                         };
//                         products.Add(product);
//                     }
//                 }
//             }

//             return products;
//         }
//     }
// }
