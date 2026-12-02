using Microsoft.Data.SqlClient;
using ProductStoreMVC.Models;
using System.Data;

namespace ProductStoreMVC.Data
{
    // Repository class: all SQL of the application lives in this one class.
    // The Razor Pages only call these methods and never write SQL themselves.
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        public async Task<List<Product>> GetAllAsync(string? search = null)
        {
            var products = new List<Product>();

            string sql = @"SELECT Id, Title, Brand, Description, ImagePath, Price, Quantity, Status
                           FROM dbo.products
                           WHERE (@Search IS NULL OR Title LIKE '%' + @Search + '%')
                           ORDER BY Id DESC";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);

            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(ReadProduct(reader));
            }
            return products;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            string sql = @"SELECT Id, Title, Brand, Description, ImagePath, Price, Quantity, Status
                           FROM dbo.products WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? ReadProduct(reader) : null;
        }

        public async Task AddAsync(Product product)
        {
            string sql = @"INSERT INTO dbo.products (Title, Brand, Description, ImagePath, Price, Quantity, Status)
                           VALUES (@Title, @Brand, @Description, @ImagePath, @Price, @Quantity, @Status)";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            AddParameters(command, product);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            string sql = @"UPDATE dbo.products
                           SET Title = @Title, Brand = @Brand, Description = @Description, ImagePath = @ImagePath,
                               Price = @Price, Quantity = @Quantity, Status = @Status
                           WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            AddParameters(command, product);
            command.Parameters.AddWithValue("@Id", product.Id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            string sql = "DELETE FROM dbo.products WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        private static void AddParameters(SqlCommand command, Product product)
        {
            command.Parameters.AddWithValue("@Title", product.Title);
            command.Parameters.AddWithValue("@Brand", (object?)product.Brand ?? DBNull.Value);
            command.Parameters.AddWithValue("@Description", product.Description);
            command.Parameters.AddWithValue("@ImagePath", product.ImagePath);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Status", product.Status);
        }

        private static Product ReadProduct(SqlDataReader reader)
        {
            int fOrd = reader.GetOrdinal("Brand");
            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Brand = reader.IsDBNull(fOrd) ? null : reader.GetString(fOrd),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                ImagePath = reader.GetString(reader.GetOrdinal("ImagePath")),
                Price = reader.GetInt32(reader.GetOrdinal("Price")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            };
        }
    }
}
