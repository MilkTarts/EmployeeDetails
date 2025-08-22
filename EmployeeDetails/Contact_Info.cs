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
    internal class Contact_Info
    {
        public int ContactId { get; set; }
        public int EmpId { get; set; }
        public string ContactName { get; set; }
        public int ContactNumber { get; set; }
        public string ContactEmail { get; set; }

        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
        private const string SelectQuery = "SELECT TOP (1000) [ContactId], [Contact_Details].[EmpId], [Emp_Details].[EmpName], [ContactName], [ContactNumber], [ContactEmail] FROM [Contact_Details] Left Join [Emp_Details] on [Emp_Details].[EmpId] = [Contact_Details].[EmpId]";
        private const string InsertQuery = "Insert into Contact_Details (EmpId, ContactName, ContactNumber, ContactEmail) Values (@EmpId, @ContactName, @ContactNumber, @ContactEmail)";
        private const string UpdateQuery = "Update Contact_Details set EmpId=@EmpId, ContactName=@ContactName, ContactNumber=@ContactNumber, ContactEmail=@ContactEmail where ContactId=@ContactId";
        private const string DeleteQuery = "Delete From Contact_Details where ContactId=@ContactId";
        public DataTable GetContacts()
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

        public bool InsertContact(Contact_Info contact) 
        {
            int rows = 0;

            using (SqlConnection con = new SqlConnection(myConn)) 
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@EmpId", contact.EmpId);
                    com.Parameters.AddWithValue("@ContactName", contact.ContactName);
                    com.Parameters.AddWithValue("@ContactNumber", contact.ContactNumber);
                    com.Parameters.AddWithValue("@ContactEmail", contact.ContactEmail);

                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (SqlException e) 
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

            return (rows>0)? true: false;
        }

        public bool UpdateContact(Contact_Info contact) 
        {
            int rows = 0;
            using (SqlConnection con = new SqlConnection(myConn)) 
            {
                con.Open();
                using(SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@ContactId", contact.ContactId);
                    com.Parameters.AddWithValue("@EmpId", contact.EmpId);
                    com.Parameters.AddWithValue("@ContactName", contact.ContactName);
                    com.Parameters.AddWithValue("@ContactNumber", contact.ContactNumber);
                    com.Parameters.AddWithValue("@ContactEmail", contact.ContactEmail);

                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (SqlException e) 
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

                return (rows > 0) ? true : false;
        }

        public bool DeleteContact(Contact_Info contact) 
        {
            int rows = 0;

            using (SqlConnection con = new SqlConnection()) 
            {
                con.Open();
                using( SqlCommand com = new SqlCommand(DeleteQuery, con)) 
                {
                    com.Parameters.AddWithValue("@ContactId",contact.ContactId);

                    try
                    {
                        rows = com.ExecuteNonQuery();
                    }
                    catch (SqlException e) 
                    {
                        MessageBox.Show(e.ToString());
                    }
                }
            }

                return (rows > 0) ? true : (false);
        }
    }
}
