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
    internal class Attendance
    {
        public int AttendanceId { get; set; }
        public int EmpId {  get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime ClockOutTime { get; set; }
        public DateTime ShiftDate {  get; set; }

        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
        private const string SelectQuery = "Select top(1000) [AttendanceId], [Attendance].[EmpId],[Emp_Details].[EmpName], [Attendance].[ClockInTime], [Attendance].[ClockOutTime],[Attendance].[ShiftDate] from Attendance left Join [Emp_Details] on [Emp_Details].[EmpId]=[Attendance].[EmpId]";
        /*private const string SelectQuery = "Select top(1000) [AttendanceId], [Attendance].[EmpId],[Emp_Details].[EmpName], [Employment_Details].JobTitle, [Employment_Details].Department, [Employment_Details].EmploymentStatus, [Attendance].[ClockInTime], [Attendance].[ClockOutTime],[Attendance].[ShiftDate]"
        + "from Attendance"
        +"left Join[Emp_details]"
        +"on[Attendance].[EmpId] = [Emp_details].[EmpId]"
        +"join[Employment_details]"
        +"on[Attendance].[empId] = [Employment_Details].[EmployeeId]";*/
        private const string InsertQuery = "Insert into Attendance(EmpId, ClockInTime, ClockOutTime, ShiftDate) Values(@EmpId, @ClockInTime, @ClockOutTime, @ShiftDate)";
        private const string UpdateQuery = "Update Attendance set EmpId=@EmpId, ClockInTime=@ClockInTime, ClockOutTime=@ClockOutTime, ShiftDate=@ShiftDate where [Attendance].[AttendanceId] = @AttendanceId";
        private const string DeleteQuery = "Delete from Attendance where AttendanceId=@AttendanceId";

        public DataTable GetAttendance()
        {
            var dataTable = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con))
                {
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(com))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                }

                return dataTable;
            }
        }

        public bool InsertAttendance(Attendance attendance)
        {
            int row = 0;

            using (SqlConnection con = new SqlConnection(myConn)) 
            {
                con.Open();
                using(SqlCommand com = new SqlCommand(InsertQuery, con)) 
                {
                    com.Parameters.AddWithValue("@EmpId",attendance.EmpId);
                    com.Parameters.AddWithValue("@ClockInTime", attendance.ClockInTime);
                    com.Parameters.AddWithValue("@ClockOutTime", attendance.ClockOutTime);
                    com.Parameters.AddWithValue("ShiftDAte", attendance.ShiftDate);

                    try
                    {
                        row = com.ExecuteNonQuery();
                    }
                    catch(Exception e) 
                    {
                        MessageBox.Show(e.ToString());
                    }

                }
            }

            return(row > 0)? true : false;
        }

        public bool UpdateAttendance(Attendance attendance) 
        {
            int row = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using( SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@AttendanceId", attendance.AttendanceId);
                    com.Parameters.AddWithValue("@EmpId", attendance.EmpId);
                    com.Parameters.AddWithValue("@ClockInTime", attendance.ClockInTime);
                    com.Parameters.AddWithValue("@ClockOutTime", attendance.ClockOutTime);
                    com.Parameters.AddWithValue("ShiftDAte", attendance.ShiftDate);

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

            return(row > 0)? true: false;
        }

        public bool DeleteAttendance(Attendance attendance) 
        {
            int row = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using(SqlCommand com = new SqlCommand(DeleteQuery, con)) 
                {
                    com.Parameters.AddWithValue("@AttendanceId",attendance.AttendanceId);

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

    }
}
