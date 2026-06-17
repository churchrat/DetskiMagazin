using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Controller
{
    internal class ProductsController
    {
        static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Products11a;Integrated Security=True;" +
            "Encrypt=False;Connect Timeout=30;";

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public void AddProduct(string name, string desc, decimal price, string size, int gender, int productTypeId)
        {
            SqlConnection connect = GetConnection();
            if (connect.State == ConnectionState.Closed) connect.Open();

            string sql =
                "INSERT INTO Products (Name, [Desc], Price, Size, Gender, TypeId, ProductTypes_Id) " +
                "VALUES (@name, @desc, @price, @size, @gender, @typeId, @typeId);";

            SqlCommand cmd = new SqlCommand(sql, connect);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@size", size);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@typeId", productTypeId);

            cmd.ExecuteNonQuery();
            connect.Close();
        }

        public DataTable GetAllProducts()
        {
            SqlConnection connect = GetConnection();
            if (connect.State == ConnectionState.Closed) connect.Open();
            string sql =
                "SELECT p.Id, p.Name, p.[Desc], p.Price, p.Size, " +
                "       CASE p.Gender WHEN 0 THEN N'Момче' ELSE N'Момиче' END AS Gender, " +
                "       p.ProductTypes_Id AS TypeId, " +
                "       t.TypeName " +
                "FROM   Products p " +
                "INNER JOIN ProductTypes t ON p.ProductTypes_Id = t.Id;";

            SqlCommand cmd = new SqlCommand(sql, connect);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            connect.Close();
            return table;
        }

        public void UpdateProduct(int id, string name, string desc, decimal price, string size, int gender, int productTypeId)
        {
            SqlConnection connect = GetConnection();
            if (connect.State == ConnectionState.Closed) connect.Open();

            string sql =
                "UPDATE Products " +
                "SET Name = @name, [Desc] = @desc, Price = @price, " +
                "    Size = @size, Gender = @gender, TypeId = @typeId, ProductTypes_Id = @typeId " +
                "WHERE Id = @id;";

            SqlCommand cmd = new SqlCommand(sql, connect);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@size", size);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@typeId", productTypeId);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            connect.Close();
        }

        public void DeleteProduct(int id)
        {
            SqlConnection connect = GetConnection();
            if (connect.State == ConnectionState.Closed) connect.Open();

            string sql = "DELETE FROM Products WHERE Id = @id;";

            SqlCommand cmd = new SqlCommand(sql, connect);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            connect.Close();
        }

        public DataTable GetAllTypes()
        {
            SqlConnection connect = GetConnection();
            if (connect.State == ConnectionState.Closed) connect.Open();

            string sql = "SELECT Id, TypeName FROM ProductTypes;";

            SqlCommand cmd = new SqlCommand(sql, connect);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            connect.Close();
            return table;
        }
    }
}
