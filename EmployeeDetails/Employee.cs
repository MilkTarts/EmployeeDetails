using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public class Employee
    {
        public string empID { get; set; }
        public string empName { get; set; }
        public string Age { get; set; }
        public string contactNo { get; set; }
        public string gender { get; set; }
        public string address { get; set; }
        public string nationality { get; set; }

        public string email { get; set; }
        public DateTime dob { get; set; }

        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
        private const string SelectQuery = "exec [dbo].[SP_View_Employees]"/*"SELECT TOP(1000) [EmpId],[EmpName],[EmpAge],[EmpContact],[EmpGender],[EmpAddress],[EmpNationality],[EmpDob],[EmpEmail]FROM [Emp_details]"*/;
        private const string InsertQuery = "Insert Into Emp_details(EmpId, EmpName, EmpAge, EmpContact, EmpGender, EmpEmail, EmpAddress,EmpNationality,EmpDob) Values (@EmpId, @EmpName, @EmpAge, @EmpContact, @EmpGender,@EmpEmail, @EmpAddress, @EmpNationality, @EmpDob)";
        private const string UpdateQuery = "Update Emp_details set EmpName=@EmpName, EmpAge=@EmpAge, EmpContact=@EmpContact, EmpGender=@EmpGender, EmpEmail=@EmpEmail, EmpAddress=@EmpAddress, EmpNationality=@EmpNationality, EmpDob=@EmpDob where EmpId=@EmpId";
        private const string DeleteQuery = "Delete from Emp_details where EmpId = @EmpId";

        public DataTable GetEmployees()
        {
            var datatable = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                    {
                        adapter.Fill(datatable);
                    }
                }
            }
            return datatable;
        }

        public bool InsertEmployee(Employee employee)
        {
            int rows = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@EmpId", employee.empID);
                    com.Parameters.AddWithValue("@EmpName", employee.empName);
                    com.Parameters.AddWithValue("@EmpAge", employee.Age);
                    com.Parameters.AddWithValue("@EmpContact", employee.contactNo);
                    com.Parameters.AddWithValue("@EmpGender", employee.gender);
                    com.Parameters.AddWithValue("@EmpEmail", employee.email);
                    com.Parameters.AddWithValue("@EmpAddress", employee.address);
                    com.Parameters.AddWithValue("@EmpNationality", employee.nationality);
                    com.Parameters.AddWithValue("@EmpDob",employee.dob);
                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch(Exception e) {
                        MessageBox.Show(e.ToString());
                    }
              
                }
            }
            return (rows > 0) ? true : false;

            /* try {
                 SqlConnection con = new SqlConnection(myConn);
                 con.Open();
                 SqlCommand com = new SqlCommand(InsertQuery, con);
                 com.Parameters.AddWithValue("@EmpId", employee.empID);
                 com.Parameters.AddWithValue("@EmpName", employee.empName);
                 com.Parameters.AddWithValue("@EmpAge", employee.Age);
                 com.Parameters.AddWithValue("@EmpContact", employee.contactNo);
                 com.Parameters.AddWithValue("@EmpGender", employee.gender);
                 rows = com.ExecuteNonQuery();


             }
             catch (Exception e)
             {
                 MessageBox.Show(e.ToString());
             }
             return (rows > 0) ? true : false;*/
        }

        public bool UpdateEmployee(Employee employee)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@EmpName", employee.empName);
                    com.Parameters.AddWithValue("@EmpAge", employee.Age);
                    com.Parameters.AddWithValue("@EmpContact", employee.contactNo);
                    com.Parameters.AddWithValue("@EmpGender", employee.gender);
                    com.Parameters.AddWithValue("@EmpEmail", employee.email);
                    com.Parameters.AddWithValue("@EmpId", employee.empID);
                    com.Parameters.AddWithValue("@EmpAddress", employee.address);
                    com.Parameters.AddWithValue("@EmpNationality", employee.nationality);
                    com.Parameters.AddWithValue("@EmpDob", employee.dob);
                    rows = com.ExecuteNonQuery();
                }
            }
            return (rows > 0) ? true : false;
        }

        public void DeleteEmployeeAndRelatedRecords(string empID)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Delete from Attendance
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Attendance WHERE EmpID = @EmpID", con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EmpID", empID);
                            cmd.ExecuteNonQuery();
                        }

                        // Delete from EmploymentDetails
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Employment_Details WHERE EmpID = @EmpID", con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EmpID", empID);
                            cmd.ExecuteNonQuery();
                        }

                        // Delete from Contact_Details
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Contact_Details WHERE EmpID = @EmpID", con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EmpID", empID);
                            cmd.ExecuteNonQuery();
                        }

                        // Finally, delete from EmpDetails
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Emp_Details WHERE EmpID = @EmpID", con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EmpID", empID);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit the transaction
                        transaction.Commit();
                        MessageBox.Show("Employee and related records deleted successfully.");
                    }
                    catch (Exception ex)
                    {
                        // Rollback the transaction if something goes wrong
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

            public bool DeleteEmployee(Employee employee)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@EmpId", employee.empID);
                    rows = com.ExecuteNonQuery();
                }
            }
            return (rows > 0) ? true : false;
        }
    }
}
