
using System.Data.SqlClient;

namespace PracticesSql
{
    public class BookServices
    {
        private const string ConnectionString = "Server= WIN-DE390B02ENI\\SQLEXPRESS;Database=PB104;Trusted_Connection=True;TrustServerCertificate=True";
        public SqlConnection CreateConnection()
        {
            SqlConnection connection =new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
        public void AddBook(string name, int pagecount)
        {
            using SqlConnection connection = CreateConnection();
            string query = "INSERT INTO Book Values(@name,@pagecount)";
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@pagecount", pagecount);
            int rowsAffect = command.ExecuteNonQuery();
            if (rowsAffect > 0)
                Console.WriteLine("Book added succesfully:");
            else
                Console.WriteLine("Failed to add book");
        }

    }
}
