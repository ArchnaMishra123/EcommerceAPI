using System.Data.SqlClient;
using EcommerceAPI.Model;

namespace EcommerceAPI.Services
{
    public class DBHelper
    {
        private readonly string _connectionString;

        public DBHelper(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public List<Product> GetProducts()
        {
            var list = new List<Product>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = dr["Name"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Quantity = Convert.ToInt32(dr["Quantity"]),
                        Description = dr["Description"].ToString(),
                        ImageUrl = dr["ImageUrl"].ToString()
                    });
                }
            }

            return list;
        }

        public Product GetProductById(int id)
        {
            Product product = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    product = new Product
                    {
                        Id = (int)dr["Id"],
                        Name = dr["Name"].ToString(),
                        Price = (decimal)dr["Price"],
                        Quantity = (int)dr["Quantity"],
                        Description = dr["Description"].ToString(),
                        ImageUrl = dr["ImageUrl"].ToString()
                    };
                }
            }

            return product;
        }

        public void AddProduct(Product p)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                //cmd.Parameters.AddWithValue("@Description", p.Description);
                //cmd.Parameters.AddWithValue("@ImageUrl", p.ImageUrl);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(Product p)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Products SET Name=@Name, Price=@Price, Quantity=@Quantity WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                //cmd.Parameters.AddWithValue("@Description", p.Description);
                //cmd.Parameters.AddWithValue("@ImageUrl", p.ImageUrl);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public string ValidateUser(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT Role FROM Users WHERE Username=@u AND Password=@p", con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                con.Open();

                var role = cmd.ExecuteScalar();

                return role?.ToString();  // 🔥 returns "Admin" or "User"
            }
        }
    }
    }

