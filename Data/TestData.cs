using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;
using WebApplication1.modal;
namespace WebApplication1.Data
{
    public class TestData
    {
        string connectionString ="Data Source=DESKTOP-GPT1RMT;Initial Catalog=api_test;Integrated Security=True;Trust Server Certificate=True";

        public List<Test> getData()
        {
            List<Test> tests = new List<Test>();
            //create connection
            SqlConnection cnn = new SqlConnection(connectionString);
            string query = "SELECT * FROM test";
            cnn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            foreach(DataRow row in dt.Rows)
            {
                tests.Add(new Test
                {
                    Id = int.Parse(row["Id"].ToString()),
                    Name = row["Name"].ToString(),
                    phone = int.Parse(row["phone"].ToString())
                });
            }
            ;
            return tests;

        }
        public Test getById(int id)
        {
            Test test = null;

            SqlConnection cnn = new SqlConnection(connectionString);

            string query = "SELECT * FROM test WHERE Id = @Id";

            SqlCommand cmd = new SqlCommand(query, cnn);
            cmd.Parameters.AddWithValue("@Id", id);

            cnn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                test = new Test
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    phone = Convert.ToInt32(reader["phone"])
                };
            }

            cnn.Close();

            return test;
        }

        //insert
        public Test insertData(Test test)
        {
            SqlConnection cnn = new SqlConnection(connectionString);
            string query = "insert into test(name,phone)" +
                " values(@name, @phone)";
            SqlCommand cmd = new SqlCommand(query, cnn);
            cmd.Parameters.AddWithValue("@name", test.Name);
            cmd.Parameters.AddWithValue("@phone", test.phone);
            cnn.Open();
            cmd.ExecuteNonQuery();
            cnn.Close();
            return test;
        }
    }
}
