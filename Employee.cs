using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project
{
    internal class Employee
    {
        public static void AddEmployee()
        {
            Console.Write("Enter Employee Name: ");
            string? employeeName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(employeeName))
            {
                Console.WriteLine("Employee name cannot be empty.");
                return;
            }

            int departmentId;
            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                connection.Open();

                while (true)
                {
                    Department.DisplayDept();
                    Console.Write("Enter Department ID: ");
                    while (!int.TryParse(Console.ReadLine(), out departmentId))
                    {
                        Console.Write("Invalid input. Enter a valid Department ID: ");
                    }

                    string checkDepartmentQuery = "SELECT COUNT(*) FROM Departments WHERE DepartmentID = @DepartmentID";
                    using (SqlCommand checkCommand = new SqlCommand(checkDepartmentQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@DepartmentID", departmentId);
                        int departmentExists = (int)checkCommand.ExecuteScalar();

                        if (departmentExists > 0)
                        {
                            break; 
                        }
                        else
                        {
                            Console.WriteLine($"Department with ID {departmentId} does NOT exist. Please enter a valid Department ID.");
                        }
                    }
                }

                string insertQuery = "INSERT INTO Employees (EmployeeName, DepartmentID) VALUES (@EmployeeName, @DepartmentID)";
                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@EmployeeName", employeeName);
                    insertCommand.Parameters.AddWithValue("@DepartmentID", departmentId);

                    insertCommand.ExecuteNonQuery();
                    Console.WriteLine("Employee added successfully.");
                }
            }
        }

        public static void DeleteEmployee()
        {
            Employee.DisplayEmp();
            Console.Write("Enter Employee ID to delete: ");
            int employeeId;
            while
           (!int.TryParse(Console.ReadLine(), out employeeId))
            {
                Console.Write("Invalid input. Enter a valid Employee ID: ");
            }

            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Employees WHERE EmployeeID =@EmployeeID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeID", employeeId);
                connection.Open();
                int rowsAffected =
               command.ExecuteNonQuery();
                connection.Close();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Employee deleted successfully.");
                }
                else
                {
                    Console.WriteLine("No employee found with the specified ID.");

                }

            }
        }
            public static void EditEmployee()
            {
                Employee.DisplayEmp();
                Console.Write("Enter Employee ID to edit: ");

                int employeeId;
                while
               (!int.TryParse(Console.ReadLine(), out employeeId))
                {
                    Console.Write("Invalid input.Enter a valid Employee ID: ");
                }

                Console.Write("Enter new Employee Name: ");
                string? newEmployeeName = Console.ReadLine();
                if
               (string.IsNullOrWhiteSpace(newEmployeeName))
                {
                    Console.WriteLine("Employee name cannot be empty.");
                    return;
                }
                using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    string query = "UPDATE Employees SET EmployeeName =@EmployeeName WHERE EmployeeID = @EmployeeID";
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@EmployeeName", newEmployeeName);
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    connection.Open();
                    int rowsAffected =
                   command.ExecuteNonQuery();
                    connection.Close();
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Employee updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No employee found with the specified ID.");
                    }
                }
            }
        public static void DisplayEmp()
        {
            Console.WriteLine("Employees:");
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string Query = "SELECT * from Employees";
                SqlCommand command = new SqlCommand(Query, conn);
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows) { 
                while (reader.Read())
                {
                    Console.WriteLine("ID: " + reader.GetInt32(0).ToString());// ID int
                    Console.WriteLine("Name: " + reader.GetString(1));// Name String
                    Console.WriteLine("Department ID: " +
                   reader.GetInt32(2).ToString());// Department ID int
                        Console.WriteLine("-------------------");
                    }
                }
                else
                {
                    Console.WriteLine("No Employees to display");
                }
                reader.Close();
                conn.Close();
            }
        }
        public static void SearchByName()
        {
            
            Console.Write("Enter name to search:");
           string name= Console.ReadLine();
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string Query = "SELECT * from Employees WHERE EmployeeName = @EmployeeName";

                SqlCommand command = new SqlCommand(Query, conn);
                command.Parameters.AddWithValue("@EmployeeName", name);
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    Console.WriteLine("Employees exists:");
                    while (reader.Read())
                    {
                        Console.WriteLine("ID: " + reader.GetInt32(0).ToString());// ID int
                        Console.WriteLine("Name: " + reader.GetString(1));// Name String
                        Console.WriteLine("Department ID: " +
                       reader.GetInt32(2).ToString());// Department ID int
                        Console.WriteLine("-------------------");

                    }
                }
                else
                {
                    Console.WriteLine($"Employee with name {name} not exists");
                }
                reader.Close();
                conn.Close();
            }
        }

        }
    } 
    
