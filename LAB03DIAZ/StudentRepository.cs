using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace LAB03DIAZ
{
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    public class StudentRepository
    {
        private string connectionString = "Data Source=LAB1502-019\\SQLEXPRESS;Initial Catalog=Tecsup2025DB;Integrated Security=True;TrustServerCertificate=true";

        public DataTable GetStudentsConnected()
        {
            string query = "SELECT ProductId, Name, Price FROM dbo.Students";
            DataTable dataTable = new DataTable();

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    dataTable.Load(reader);
                }
            }
            return dataTable;
        }

        public List<Student> GetStudentsDisconnected()
        {
            string query = "SELECT ProductId, Name, Price FROM dbo.Students";
            List<Student> students = new List<Student>();

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    SqlDataReader reader = sqlCommand.ExecuteReader();

                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            ProductId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        });
                    }
                }
            }
            return students;
        }
    }
}