using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Department
    {
        public static void AddDepartment()
        {
            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                connection.Open();

                while (true)
                {
                    Console.Write("Enter Department Name: ");
                    string? departmentName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(departmentName))
                    {
                        Console.WriteLine("Department name cannot be empty.");
                        continue;
                    }

                    
                    string checkQuery = "SELECT COUNT(*) FROM Departments WHERE DepartmentName = @DepartmentName";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@DepartmentName", departmentName);
                        int exists = (int)checkCommand.ExecuteScalar();

                        if (exists > 0)
                        {
                            Console.WriteLine("This department already exists. Please enter a different name.");
                            continue; 
                        }
                    }

                    
                    string insertQuery = "INSERT INTO Departments (DepartmentName) VALUES (@DepartmentName)";
                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@DepartmentName", departmentName);
                        insertCommand.ExecuteNonQuery();
                        Console.WriteLine("Department added successfully.");
                    }

                    break; 
                }

                connection.Close();
            }
        }

        public static void EditDepartment()
        {
            Department.DisplayDept();
            Console.Write("Enter Department ID to edit: ");

            int departmentId;
            while
           (!int.TryParse(Console.ReadLine(), out departmentId))
            {
                Console.Write("Invalid input.Enter a valid Department ID: ");
            }

            Console.Write("Enter new department Name: ");
            string? newDeptName = Console.ReadLine();
            if
           (string.IsNullOrWhiteSpace(newDeptName))
            {
                Console.WriteLine("Department name cannot be empty.");
                return;
            }
            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "UPDATE Departments SET DepartmentName =@DepartmentName WHERE DepartmentID = @departmentId";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DepartmentName", newDeptName);
                command.Parameters.AddWithValue("@DepartmentID", departmentId);
                connection.Open();
                int rowsAffected =
               command.ExecuteNonQuery();
                connection.Close();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Department updated successfully.");
                }
                else
                {
                    Console.WriteLine("No depaartment found with the specified ID.");
                }
            }
        }
        public static void DisplayDept()
        {
            Console.WriteLine("Departments:");
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string Query = "SELECT * from Departments";
                SqlCommand command = new SqlCommand(Query, conn);
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows) {
                while (reader.Read())
                {
                    Console.WriteLine("ID: " + reader.GetInt32(0).ToString());// ID int
                    Console.WriteLine("Name: " + reader.GetString(1));// Name String
                        Console.WriteLine("-------------------");

                    } }
                else {
                    Console.WriteLine("No departments to display");
                }
                reader.Close();
                conn.Close();
            }
        }
        public static void DeleteDepartment()
        {
            Department.DisplayDept();
            Console.Write("Enter Department ID to delete: ");
            int DepartmentId;
            while
           (!int.TryParse(Console.ReadLine(), out DepartmentId))
            {
                Console.Write("Invalid input. Enter a valid Department ID: ");
            }

            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Departments WHERE DepartmentID=@DepartmentId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DepartmentId", DepartmentId);
                connection.Open();
                int rowsAffected =
               command.ExecuteNonQuery();
                connection.Close();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Department deleted successfully.");
                }
                else
                {
                    Console.WriteLine("No department found with the specified ID.");

                }

            }
        }
        public static void searchbyname()
        {
            Console.Write("Enter department name to search:");
            string name =Console.ReadLine();
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string Query = "SELECT * from Departments WHERE DepartmentName=@departmentname";
                SqlCommand command = new SqlCommand(Query, conn);
                command.Parameters.AddWithValue("@departmentName",name);
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("Department exists:");
                        Console.WriteLine("ID: " + reader.GetInt32(0).ToString());// ID int
                        Console.WriteLine("Name: " + reader.GetString(1));// Name String

                    }
                }
                else
                {
                    Console.WriteLine($"Deoartment with name {name} not exists");
                }
                reader.Close();
                conn.Close();
            }
        }
    }
}
