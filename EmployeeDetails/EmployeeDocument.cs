using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeDetails
{
    internal class EmployeeDocument
    {
        public int DocumentId { get; set; }
        public int EmpId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentPath { get; set; }

        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
        private const string SelectQuery = "Select Top(1000) [DocumentId], [Employee_Documents].[EmpID],[Emp_Details].[EmpName], [DocumentName], [DocumentPath] from [Employee_Documents] left join [Emp_Details] on [Emp_Details].[EmpId]=[Employee_Documents].[EmpID]";
        private const string InsertQuery = "Insert into Employee_Documents(EmpId, DocumentName, DocumentPath) values(@EmpId, @DocumentName, @Documentpath)";
        private const string UpdateQuery = "Update Employee_Documents set EmpID=@EmpID, DocumentName=@DocumentName, DocumentPath=@DocumentPath where DocumentId=@DocumentId";
        private const string DeleteQuery = "Delete from Employee_Documents where DocumentId=@DocumentId";

        public DataTable GetDocuments() 
        {
            var dataTable = new DataTable();
            using(SqlConnection con  = new SqlConnection(myConn)) 
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con)) 
                {
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(com)) 
                    {
                        dataAdapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }
        public bool InsertDocument(EmployeeDocument employeeDocument) 
        {
            int row = 0;
            using (SqlConnection con = new SqlConnection(myConn)) 
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery,con))
                {
                    com.Parameters.AddWithValue("@EmpId",employeeDocument.EmpId);
                    com.Parameters.AddWithValue("@DocumentName",employeeDocument.DocumentName);
                    com.Parameters.AddWithValue("@DocumentPath",employeeDocument.DocumentPath);
                    try
                    {
                        row = com.ExecuteNonQuery();
                    }
                    catch (Exception e) 
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

            return(row > 0)?true : false;
        }

        public bool UpdateDocument(EmployeeDocument employeeDocument)
        {
            int row = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con)) 
                {
                    com.Parameters.AddWithValue("@DocumentId",employeeDocument.DocumentId);
                    com.Parameters.AddWithValue("@EmpId", employeeDocument.EmpId);
                    com.Parameters.AddWithValue("@DocumentName", employeeDocument.DocumentName);
                    com.Parameters.AddWithValue("@DocumentPath", employeeDocument.DocumentPath);
                    try
                    {
                        row = com.ExecuteNonQuery();
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

                return (row > 0) ? true : false;
        }

        public bool DeleteDocument(EmployeeDocument employeeDocument) 
        {
            int row = 0;
            using (SqlConnection con = new SqlConnection(myConn)) 
            {
                con.Open();
                using(SqlCommand com = new SqlCommand(DeleteQuery, con)) 
                {
                    com.Parameters.AddWithValue("@DocumentId", employeeDocument.DocumentId);

                    try
                    {
                        com.ExecuteNonQuery();
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

            return (row > 0) ? true :false;
        }


    }
}
