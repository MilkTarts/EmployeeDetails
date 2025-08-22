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
    internal class EmploymentDetails
    {
        public int EmploymentId { get; set; }
        public int EmpId { get; set; }
        public DateTime HireDate { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public string EmploymentStatus { get; set; }

        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
        private const string SelectQuery = "Select Top(1000)[EmploymentId], [Emp_Details].[EmpId],[Emp_Details].[EmpName] ,[HireDate], [JobTitle], [Department], [EmploymentStatus] FROM [Employment_Details] Left Join [Emp_Details] on [Emp_Details].[EmpId]=[Employment_Details].[EmpId]";
        private const string InsertQuery = "Insert into Employment_Details (EmpId, HireDate, JobTitle, Department, EmploymentStatus) Values (@EmpId, @HireDate, @JobTitle, @Department, @EmploymentStatus)";
        private const string UpdateQuery = "Update Employment_Details set HireDate = @HireDate, JobTitle = @JobTitle, Department= @Department, EmploymentStatus = @EmploymentStatus where EmploymentId = @EmploymentId";
        private const string DeleteQuery = "Delete from Employment_Details where EmploymentId = @EmploymentId";

        public DataTable GetEmploymentDetails() {
            var datatable = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con)) {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(com)) {
                        adapter.Fill(datatable);
                    }
                
                }
            }
            return datatable;
        }
        public bool InsertJobDetail(EmploymentDetails employment) {
            int rows = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {

                    com.Parameters.AddWithValue("@EmpId", employment.EmpId);
                    com.Parameters.AddWithValue("@HireDate", employment.HireDate);
                    com.Parameters.AddWithValue("@JobTitle", employment.JobTitle);
                    com.Parameters.AddWithValue("@Department", employment.Department);
                    com.Parameters.AddWithValue("@EmploymentStatus",employment.EmploymentStatus);
                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString());
                    }

                }
            }
            return (rows > 0) ? true : false;
        }

        public bool UpdateJobDetail(EmploymentDetails employment) {
            int rows = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using(SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@EmploymentId", employment.EmploymentId);
                    com.Parameters.AddWithValue("@EmpId", employment.EmpId);
                    com.Parameters.AddWithValue("@HireDate", employment.HireDate);
                    com.Parameters.AddWithValue("@JobTitle", employment.JobTitle);
                    com.Parameters.AddWithValue("@Department", employment.Department);
                    com.Parameters.AddWithValue("@EmploymentStatus", employment.EmploymentStatus);
                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (Exception e) { 
                        MessageBox.Show(e.ToString());
                    }
                }
            }
            return (rows > 0) ? true : false;
        }

        public bool DeleteJobDetail(EmploymentDetails employment) {
            int rows = 0;
            using (SqlConnection con = new SqlConnection(myConn)) {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery,con))
                {
                    com.Parameters.AddWithValue("@EmploymentId", employment.EmploymentId);
                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
                
            }
            return (rows > 0) ? true : false;
        }
    }
}
