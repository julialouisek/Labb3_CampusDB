using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Labb3_CampusDB
{
    internal static class DbManager
    {
        private static string _connectionString = @"Server = localhost;
                                                             Database = CampusDB;                     
                                                             Integrated Security = true;
                                                             Trust Server Certificate = true;";
        internal static void ExecuteQuery(string query)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var command = new SqlCommand(query, connection);

                try
                {
                    using (var reader = command.ExecuteReader())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write(reader.GetName(i) + "\t");
                        }

                        Console.WriteLine();

                        while (reader.Read())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                Console.Write($"{reader.GetValue(i)}\t");
                            }

                            Console.WriteLine();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                connection.Close();

            }
        }

        internal static void PrintStaffOverview()
        {
            string query = @"
        SELECT
            s.StaffId,
            s.FirstName,
            s.LastName,
            r.RoleName,
            d.DepartmentName,
            s.StartDate,
            DATEDIFF(YEAR, s.StartDate, GETDATE()) AS YearsWorked,
            s.MonthlySalary
        FROM Staff s
        JOIN Role r ON r.RoleId = s.RoleId
        LEFT JOIN Department d ON d.DepartmentId = s.DepartmentId
        ORDER BY d.DepartmentName, r.RoleName, s.LastName;";

            ExecuteQuery(query);
        }

        internal static void AddStaffAdo(string firstName, string lastName, string personalNumber, int roleId, int departmentId, DateTime startDate, int monthlySalary)
        {
            string query = @"
            INSERT INTO Staff (FirstName, LastName, PersonalNumber, RoleId, DepartmentId, StartDate, MonthlySalary)
            VALUES (@FirstName, @LastName, PersonalNumber, @RoleId. @DepartmentId, @StartDate, @MonthlySalary);";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);
                command.Parameters.AddWithValue("@PersonalNumber", personalNumber);
                command.Parameters.AddWithValue("@RoleId", roleId);
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                command.Parameters.AddWithValue("@StartDate", startDate.Date);
                command.Parameters.AddWithValue("@MonthlySalary", monthlySalary);

                try
                {
                    connection.Open();
                    Console.WriteLine($"Rows affected: {command.ExecuteNonQuery()}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        internal static void GetStudentInfoById(int studentId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("GetStudentInfoById", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@StudentId", studentId);

                try
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            Console.WriteLine("No student found.");
                            return;
                        }

                        Console.WriteLine($"{reader["StudentId"]} {reader["FirstName"]} {reader["LastName"]} | {reader["ClassName"]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                connection.Close();
            }
        }



        internal static void PrintSalaryPerDepartment()
        {
            ExecuteQuery(@"
        SELECT d.DepartmentName, SUM(ISNULL(s.MonthlySalary,0)) AS TotalMonthlyPayout
        FROM Staff s
        JOIN Department d ON d.DepartmentId = s.DepartmentId
        GROUP BY d.DepartmentName
        ORDER BY d.DepartmentName;");
        }

        internal static void PrintAverageSalaryPerDepartment()
        {
            ExecuteQuery(@"
        SELECT d.DepartmentName, AVG(CAST(ISNULL(s.MonthlySalary,0) AS FLOAT)) AS AverageMonthlySalary
        FROM Staff s
        JOIN Department d ON d.DepartmentId = s.DepartmentId
        GROUP BY d.DepartmentName
        ORDER BY d.DepartmentName;");
        }

        internal static void PrintGradesForStudent(int studentId)
        {
            string query = @"
        SELECT
            su.SubjectName,
            g.GradeValue,
            g.GradeDate,
            stf.FirstName + ' ' + stf.LastName AS SetBy
        FROM Grade g
        JOIN Subject su ON su.SubjectId = g.SubjectId
        JOIN Staff stf ON stf.StaffId = g.SetByStaffId
        WHERE g.StudentId = @StudentId
        ORDER BY g.GradeDate DESC;";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentId", studentId);

                try
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["SubjectName"]} | {reader["GradeValue"]} | {reader["GradeDate"]} | {reader["SetBy"]}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                connection.Close();
            }
        }

        internal static void SetGradeWithTransaction(int studentId, int subjectId, int setByStaffId, string gradeValue)
        {
            string query = @"
        INSERT INTO Grade (StudentId, SubjectId, SetByStaffId, GradeValue, GradeDate)
        VALUES (@StudentId, @SubjectId, @SetByStaffId, @GradeValue, @GradeDate);";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var transaction = connection.BeginTransaction();

                try
                {
                    var command = new SqlCommand(query, connection, transaction);
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@SubjectId", subjectId);
                    command.Parameters.AddWithValue("@SetByStaffId", setByStaffId);
                    command.Parameters.AddWithValue("@GradeValue", gradeValue);
                    command.Parameters.AddWithValue("@GradeDate", DateTime.Today);

                    command.ExecuteNonQuery();

                    transaction.Commit();
                    Console.WriteLine("Grade saved! (Transaction committed)");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("Something went wrong. (Rollback)");
                    Console.WriteLine(ex.Message);
                }

                connection.Close();
            }
        }

    }
}
