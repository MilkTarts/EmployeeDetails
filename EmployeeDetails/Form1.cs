using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static EmployeeDetails.formEmp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeDetails
{
    public partial class formEmp : Form
    {
        Employee employee = new Employee();
        EmploymentDetails employmentDetails = new EmploymentDetails();
        Contact_Info contact = new Contact_Info();
        Attendance attendance = new Attendance();
        EmployeeDocument document = new EmployeeDocument();
        Reports reports = new Reports();

        BindingSource employeeTableBinding = new BindingSource();
        BindingSource employmentDetailsTableBinding = new BindingSource();
        BindingSource attendanceTableBinding = new BindingSource();
        BindingSource contactsTableBinding = new BindingSource();
        BindingSource employeeDocumentsTableBinding = new BindingSource();
        public formEmp()
        {
            InitializeComponent();
            dgvEmployeeDetails.DataSource = employee.GetEmployees();
            dgvContactInfo.DataSource = contact.GetContacts();
            dgvEmploymentDetails.DataSource = employmentDetails.GetEmploymentDetails();
            dgvAttendanceDetails.DataSource = attendance.GetAttendance();
            dgvEmployeeDocs.DataSource = document.GetDocuments();

            LoadDemographicsData();
            BindEmployeeData();
            BindEmploymentData();
            BindAttendanceData();
            BindContactData();
            BindEmployeeDocumentsData();

            FillComboBoxes();
            
            //monthDob.SelectionStart = parsedDate;
            //monthDob.SelectionEnd = parsedDate;
            //monthDob.DataBindings.Add("Value", bindingSource,"EmpDob");

            //monthDob.SelectionStart
        }

        public void RefreshAllBinds() 
        {
            RefreshEmployeeBind();
            RefreshEmploymentBind();
            RefreshAttendanceBind();
            RefreshContactsBind();
            RefreshEmployeeDocsBind();
        }

        public void RefreshDataGrids()
        {
            dgvEmployeeDetails.DataSource = employee.GetEmployees();
            dgvContactInfo.DataSource = contact.GetContacts();
            dgvEmploymentDetails.DataSource = employmentDetails.GetEmploymentDetails();
            dgvAttendanceDetails.DataSource = attendance.GetAttendance();
            dgvEmployeeDocs.DataSource= document.GetDocuments();
        }

        private void FillComboBoxes()
        {
            cmbEmpDetEmpId.DataSource = employee.GetEmployees();
            cmbEmpDetEmpId.DisplayMember = "EmpName";
            cmbEmpDetEmpId.ValueMember = "EmpId";

            cmbAttEmpId.DataSource = employee.GetEmployees();
            cmbAttEmpId.DisplayMember = "EmpName";
            cmbAttEmpId.ValueMember = "EmpId";

            cmbConEmp.DataSource = employee.GetEmployees();
            cmbConEmp.DisplayMember = "EmpName";
            cmbConEmp.ValueMember = "EmpId";

            cmbDocEmpId.DataSource = employee.GetEmployees();
            cmbDocEmpId.DisplayMember = "EmpName";
            cmbDocEmpId.ValueMember = "EmpId";
        }

        private void RefreshContactsBind()
        {
            contactsTableBinding.DataSource = contact.GetContacts();
            navContactInfoBind.BindingSource = contactsTableBinding;
        }

        private void RefreshEmployeeDocsBind()
        {
            employeeDocumentsTableBinding.DataSource = document.GetDocuments();
            navEmployeeDocuments.BindingSource = employeeDocumentsTableBinding;
        }

        private void RefreshEmployeeBind()
        {
            employeeTableBinding.DataSource = employee.GetEmployees();
            navEmployeeBind.BindingSource = employeeTableBinding;
        }

        private void RefreshEmploymentBind()
        {
            employmentDetailsTableBinding.DataSource = employmentDetails.GetEmploymentDetails() ;
            navEmploymentDetailsBind.BindingSource = employmentDetailsTableBinding;
        }

        private void RefreshAttendanceBind() 
        {
            attendanceTableBinding.DataSource = attendance.GetAttendance();
            navAttendanceBind.BindingSource = attendanceTableBinding;
        }

        private void BindEmployeeDocumentsData() 
        {
            employeeDocumentsTableBinding.DataSource = document.GetDocuments();
            navEmployeeDocuments.BindingSource = employeeDocumentsTableBinding;

            lblDocId.DataBindings.Add("text", employeeDocumentsTableBinding, "DocumentId");
            cmbDocEmpId.DataBindings.Add("text", employeeDocumentsTableBinding, "EmpId");
            txtDocName.DataBindings.Add("text", employeeDocumentsTableBinding, "DocumentName");
            txtDocPath.DataBindings.Add("text", employeeDocumentsTableBinding, "DocumentPath");


        }

        private void BindContactData() 
        {
            contactsTableBinding.DataSource = contact.GetContacts();
            navContactInfoBind.BindingSource = contactsTableBinding;

            lblContId.DataBindings.Add("text", contactsTableBinding, "ContactId");
            cmbConEmp.DataBindings.Add("text", contactsTableBinding, "ContactId");
            //txtConId.DataBindings.Add("text", contactsTableBinding, "ContactId");
            txtConName.DataBindings.Add("text", contactsTableBinding, "ContactName");
            txtConNumber.DataBindings.Add("text", contactsTableBinding, "ContactNumber");
            txtConEmail.DataBindings.Add("text", contactsTableBinding, "ContactEmail");
        }

        private void BindAttendanceData()
        {
            attendanceTableBinding.DataSource = attendance.GetAttendance();
            navAttendanceBind.BindingSource = attendanceTableBinding;

            lblAttendanceId.DataBindings.Add("text", attendanceTableBinding, "AttendanceId");
            cmbAttEmpId.DataBindings.Add("text", attendanceTableBinding, "EmpId");
            txtClockIn.DataBindings.Add("text", attendanceTableBinding, "ClockinTime");
            txtClockOut.DataBindings.Add("text", attendanceTableBinding, "ClockOutTime");
            txtShiftDate.DataBindings.Add("text", attendanceTableBinding, "ShiftDate");
        }
        

        private void BindEmploymentData() {
            employmentDetailsTableBinding.DataSource = employmentDetails.GetEmploymentDetails();
            navEmploymentDetailsBind.BindingSource = employmentDetailsTableBinding;

            lblEmpEmploymentId.DataBindings.Add("text", employmentDetailsTableBinding, "EmploymentId");
            cmbEmpDetEmpId.DataBindings.Add("text", employmentDetailsTableBinding, "EmpId");
            txtJobTitle.DataBindings.Add("Text", employmentDetailsTableBinding, "JobTitle");
            cmbDepartment.DataBindings.Add("Text", employmentDetailsTableBinding, "Department");
            cmbEmpDetEmpStatus.DataBindings.Add("Text", employmentDetailsTableBinding, "EmploymentStatus");
            txtHireData.DataBindings.Add("Text", employmentDetailsTableBinding, "HireDate");
        }

        private void BindEmployeeData()
        {
            employeeTableBinding.DataSource = employee.GetEmployees();
            navEmployeeBind.BindingSource = employeeTableBinding;

            txtEmpID.DataBindings.Add("Text", employeeTableBinding, "EmpId");
            txtEmpName.DataBindings.Add("Text", employeeTableBinding, "EmpName");
            txtAge.DataBindings.Add("Text", employeeTableBinding, "EmpAge");
            txtContact.DataBindings.Add("Text", employeeTableBinding, "EmpContact");
            txtEmail.DataBindings.Add("Text", employeeTableBinding, "EmpEmail");
            cmbGender.DataBindings.Add("Text", employeeTableBinding, "EmpGender");
            txtAddress.DataBindings.Add("Text", employeeTableBinding, "EmpAddress");
            cmbNationality.DataBindings.Add("Text", employeeTableBinding, "EmpNationality");
            txtDob.DataBindings.Add("Text", employeeTableBinding, "EmpDob");
        }

        private void ClearControls()
        {
            txtEmpID.Text = "";
            txtEmpName.Text = "";
            txtAge.Text = "";
            txtContact.Text = "";
            cmbGender.Text = "";
            txtAddress.Text = "";
            cmbNationality.Text = "";
            txtEmail.Text = "";
            txtDob.Text = "";


        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            // Regular expression for validating an email address
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearControls();
            btnSave.Visible = true;
            btnCancel.Visible = true;
            txtEmpID.Visible = false;
            txtAge.Visible = false;
            txtEmpName.Enabled = true;
            txtContact.Enabled = true;
            cmbGender.Enabled = true;
            txtAddress.Enabled = true;
            cmbNationality.Enabled = true;
            txtEmail.Enabled = true;
            monthDob.Visible = true;
            txtDob.Visible = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtEmpInfoAddAge.Visible = true;
            txtEmpInfoAddId.Visible = true;


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            btnApply.Visible = true;
            btnCancel.Visible = true;
            txtAge.Enabled = true;
            txtEmpName.Enabled= true;
            txtContact.Enabled = true;
            cmbGender.Enabled = true;
            txtAddress.Enabled = true;
            cmbNationality.Enabled = true;
            txtEmail.Enabled = true;
            txtDob.Visible= false;
            monthDob.Visible = true;
            btnAdd.Enabled = false;
            btnDelete.Enabled= false;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            employee.empID = txtEmpID.Text;
            employee.DeleteEmployeeAndRelatedRecords(employee.empID);
            RefreshDataGrids();
            RefreshAllBinds();
            FillComboBoxes();
            // Call DeleteEmployee method to delete the selected employee from database
            /*var success = employee.DeleteEmployee(employee);
            
            

            if (success)
            {
                // Refresh the grid to show the updated employee details
                dgvEmployeeDetails.DataSource = employee.GetEmployees();
                RefreshEmployeeBind();
                RefreshEmploymentBind();
                RefreshAttendanceBind();
                RefreshContactsBind();
                FillComboBoxes();
                // Clear controls once the employee is deleted successfully
                ClearControls();
                MessageBox.Show("Employee has been deleted successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");*/
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
          

        }

        /*private void dgvEmployeeDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var index = e.RowIndex;
            if (index >= 0)
            {
                txtEmpID.Text = dgvEmployeeDetails.Rows[index].Cells[0].Value.ToString();
                txtEmpName.Text = dgvEmployeeDetails.Rows[index].Cells[1].Value.ToString();
                txtAge.Text = dgvEmployeeDetails.Rows[index].Cells[2].Value.ToString();
                txtContact.Text = dgvEmployeeDetails.Rows[index].Cells[3].Value.ToString();
                cmbGender.Text = dgvEmployeeDetails.Rows[index].Cells[4].Value.ToString();
                cmbGender.SelectedValue = dgvEmployeeDetails.Rows[index].Cells[4].Value.ToString();
                //cmbNationality.Text = dgvEmployeeDetails.Rows[index].Cells[6].Value.ToString();
                txtAddress.Text = dgvEmployeeDetails.Rows[index].Cells[5].Value.ToString();
            }
        }*/
        
        private void dgvEmployeeDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployeeDetails.CurrentRow != null)
            {
                // Update BindingSource to the selected row
                employeeTableBinding.Position = dgvEmployeeDetails.CurrentRow.Index;
            }
        }

        private void dgvEmployeeDocs_SelectionChanged(object sender, EventArgs e) 
        {
            if (dgvEmployeeDocs.CurrentRow != null) 
            {
                employeeDocumentsTableBinding.Position = dgvEmployeeDocs.CurrentRow.Index;
            }
        }

        private void dgvEmploymentDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmploymentDetails.CurrentRow != null)
            {
                // Update BindingSource to the selected row
                employmentDetailsTableBinding.Position = dgvEmploymentDetails.CurrentRow.Index;
            }
        }

        private void dgvAttendaceDetails_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvAttendanceDetails.CurrentRow != null)
            {
                attendanceTableBinding.Position = dgvAttendanceDetails.CurrentRow.Index;
            }
        }

        private void dgvContactInfo_SelectionChanged(object sender, EventArgs e) 
        {
            if(dgvContactInfo.CurrentRow != null) 
            {
                contactsTableBinding.Position = dgvContactInfo.CurrentRow.Index;
            }
        }

        private void formEmp_Load(object sender, EventArgs e)
        {
            dgvEmployeeDetails.SelectionChanged += dgvEmployeeDetails_SelectionChanged;
            dgvEmploymentDetails.SelectionChanged += dgvEmploymentDetails_SelectionChanged;
            dgvAttendanceDetails.SelectionChanged += dgvAttendaceDetails_SelectionChanged;
            dgvContactInfo.SelectionChanged += dgvContactInfo_SelectionChanged;
            dgvEmployeeDocs.SelectionChanged += dgvEmployeeDocs_SelectionChanged;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool testPassed = true;
            bool success = false;

            if (int.TryParse(txtEmpInfoAddId.Text, out _))
            {
                employee.empID = txtEmpInfoAddId.Text;
            }
            else
            {
                MessageBox.Show("Invalid Id");
                testPassed = false;
            }
            
            employee.empName = txtEmpName.Text;
            if (int.TryParse(txtEmpInfoAddAge.Text,out _))
            {
                employee.Age = txtEmpInfoAddAge.Text;
            }
            else 
            {
                MessageBox.Show("Invalid Age");
                testPassed = false;
            }

            if (int.TryParse(txtContact.Text, out _))
            {
                employee.contactNo = txtContact.Text;

            }
            else
            {
                MessageBox.Show("Invalid Number");
                testPassed = false;
            }
            
            employee.gender = cmbGender.SelectedItem.ToString();
            employee.address = txtAddress.Text;
            employee.nationality = cmbNationality.SelectedItem.ToString();
            if (IsValidEmail(txtEmail.Text))
            {
                employee.email = txtEmail.Text;
            }
            else
            {
                MessageBox.Show("Invalid Mail");
                testPassed = false;
            }
            DateTime selectedDate = monthDob.SelectionStart;
            employee.dob = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day);

            // Call Insert Employee method to insert the employee details to database
           if (testPassed) 
            {
               success = employee.InsertEmployee(employee);
            }
            


            if (success)
            {
                // Refresh the grid to show the updated employee details
                RefreshDataGrids();
            
                FillComboBoxes();
                // Clear controls once the employee is inserted successfully
                ClearControls();
                btnCancel.PerformClick();

                MessageBox.Show("Employee has been added successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            employee.empID = txtEmpID.Text;
            employee.empName = txtEmpName.Text;
            employee.Age = txtAge.Text;
            employee.contactNo = txtContact.Text;
            employee.gender = cmbGender.Text.ToString();
            employee.address = txtAddress.Text;
            DateTime selectedDate = monthDob.SelectionStart;
            DateTime test = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day);
            string formattedDate = test.ToString("dd/MM/yyyy");
            employee.dob = DateTime.Parse(formattedDate);
            employee.email= txtEmail.Text;
            employee.nationality= cmbNationality.Text.ToString();
            // Call Update Employee method to update the selected employee details to database
            var success = employee.UpdateEmployee(employee);
            


            if (success)
            {
                // Clear controls once the employee is updated successfully
                // Refresh the grid to show the updated employee details
                RefreshDataGrids();
                
                FillComboBoxes();
                ClearControls();
                btnCancel.PerformClick();
                MessageBox.Show("Employee has been updated successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            

            btnSave.Visible = false;
            btnApply.Visible = false;
            btnCancel.Visible = false;
            txtEmpID.Enabled = false;
            txtAge.Enabled = false;
            txtEmpName.Enabled = false;
            txtContact.Enabled = false;
            cmbGender.Enabled = false;
            txtAddress.Enabled = false;
            cmbNationality.Enabled = false;
            txtEmail.Enabled = false;
            monthDob.Visible = false;
            txtDob.Visible = true;
            btnDelete.Enabled = true;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = true;
            txtEmpInfoAddId.Visible = false;
            txtEmpInfoAddAge.Visible = false;
            txtEmpID.Visible = true;
            txtAge.Visible = true;
            ClearControls();
            RefreshEmployeeBind();
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach(DataColumn dataColumn in employee.GetEmployees().Columns)
            {
                Console.Write("{0,-11}",dataColumn.ColumnName);
            }
            Console.WriteLine();
            foreach (DataRow dataRow in employee.GetEmployees().Rows)
            {
            
                foreach (var item in dataRow.ItemArray)
                {
                   
                    Console.Write("{0,-11}",item);
                }
                Console.WriteLine();
            }

            StreamWriter write = new StreamWriter("C:\\Users\\ALW17R3\\Documents\\C# projects\\EmployeeDetails\\test.txt");
            foreach (DataColumn dataColumn in employee.GetEmployees().Columns)
            {
                write.Write("{0,-11}", dataColumn.ColumnName);
            }
            write.Write("\n");
            foreach (DataRow dataRow in employee.GetEmployees().Rows)
            {

                foreach (var item in dataRow.ItemArray)
                {

                    write.Write("{0,-11}", item);
                }
                write.Write("\n");
            }


        }

        private void btnEmpDetAdd_Click(object sender, EventArgs e)
        {
            btnEmpDetClear.PerformClick();
            btnEmpDetAdd.Visible = false;
            btnEmpDetUpdate.Enabled = false;
            cmbEmpDetEmpId.Enabled = true;
            cmbEmpDetEmpStatus.Enabled = true;
            cmbDepartment.Enabled = true;
            monthHireDate.Visible = true;
            txtJobTitle.Enabled = true;
            txtHireData.Visible = false;
            btnEmpDetSave.Visible = true;
            btnEmpDetCancel.Visible = true;
            btnEmpDetDelete.Enabled = false;

        }

        private void btnEmpDetUpdate_Click(object sender, EventArgs e)
        {
            btnEmpDetApply.Visible = true;
            btnEmpDetUpdate.Visible = false;
            btnEmpDetAdd.Enabled = false;
            cmbEmpDetEmpStatus.Enabled = true;
            cmbDepartment.Enabled = true;
            monthHireDate.Visible = true;
            txtJobTitle.Enabled = true;
            txtHireData.Visible = false;
            btnEmpDetCancel.Visible=true;
            btnEmpDetDelete.Enabled = false;

        }

        private void btnEmpDetDelete_Click(object sender, EventArgs e)
        {
            employmentDetails.EmploymentId = int.Parse(lblEmpEmploymentId.Text);
            

            var success = employmentDetails.DeleteJobDetail(employmentDetails);

            if (success)
            {
                
                dgvEmploymentDetails.DataSource = employmentDetails.GetEmploymentDetails();
                RefreshEmploymentBind();

                MessageBox.Show("Employee has been updated successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnAttenAdd_Click(object sender, EventArgs e)
        {
            cmbAttEmpId.Enabled = true;
            txtClockIn.Visible = false;
            txtClockOut.Visible = false;
            txtShiftDate.Visible = false;
            dtpClockIn.Visible = true;
            dtpClockOut.Visible = true;
            monthShiftDate.Visible = true;
            btnAttenSave.Visible = true;
            btnAttenDelete.Enabled = false;
            btnAttenUpdate.Enabled = false;
            btnAttenAdd.Visible = false;
            btnAttenCancel.Visible = true;
            


        }

        private void btnConAdd_Click(object sender, EventArgs e)
        {
            cmbConEmp.Enabled = true;
            txtConName.Enabled = true;
            txtConNumber.Enabled = true;
            txtConEmail.Enabled = true;
            btnConAdd.Visible = false;
            btnConSave.Visible = true;
            btnConDelete.Enabled = false;
            btnConUpdate.Enabled = false;
            btnConCancel.Visible = true;
            btnConClear.PerformClick();
        }


        private void btnAttenDelete_Click(object sender, EventArgs e)
        {
            attendance.AttendanceId = int.Parse(lblAttendanceId.Text);

            var success = attendance.DeleteAttendance(attendance);

            if (success)
            {
                dgvAttendanceDetails.DataSource = attendance.GetAttendance();
                RefreshAttendanceBind();
                MessageBox.Show("Attendance recorcd successfully deleted");
            }
            else 
            {
                MessageBox.Show("Error");
            }
        }

        private void btnAttenUpdate_Click(object sender, EventArgs e)
        {
            cmbAttEmpId.Enabled = true;
            txtClockIn.Visible = false;
            txtClockOut.Visible = false;
            txtShiftDate.Visible = false;
            dtpClockIn.Visible = true;
            dtpClockOut.Visible = true;
            monthShiftDate.Visible = true;
            btnAttenUpdate.Visible = false;
            btnAttenApply.Visible = true;
            btnAttenDelete.Enabled = false;
            btnUpdate.Visible = false;
            btnAttenAdd.Enabled = false;
            btnAttenCancel.Visible = true;
        }

        private void btnConDelete_Click(object sender, EventArgs e)
        {
            contact.ContactId = int.Parse(lblContId.Text);

            var success = contact.DeleteContact(contact);

            if (success)
            {
                dgvAttendanceDetails.DataSource = contact.GetContacts();
                RefreshContactsBind();
                MessageBox.Show("Contact delted successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void btnConUpdate_Click(object sender, EventArgs e)
        {
            cmbConEmp.Enabled = true;
            txtConName.Enabled = true;
            txtConNumber.Enabled = true;
            txtConEmail.Enabled = true;
            btnConUpdate.Visible = false;
            btnConApply.Visible = true;
            btnConDelete.Enabled = false;
            btnConAdd.Enabled = false;
            btnConCancel.Visible = true;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Create an instance of the OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Set the filter to allow only specific file types
            openFileDialog.Filter = "Document Files (*.pdf;*.doc;*.docx;*.xml;*.txt)|*.pdf;*.doc;*.docx;*.xml;*.txt";
            openFileDialog.FilterIndex = 1;

            // Show the dialog and check if the user selected a file
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Display the file path in the TextBox
                string fullPath = openFileDialog.FileName;

                string fileName = Path.GetFileName(fullPath);
                string directoryPath = Path.GetDirectoryName(fullPath);

                txtDocName.Text = fileName;
                txtDocPath.Text = directoryPath;
            }
        }

        private void btnEmpDocAdd_Click(object sender, EventArgs e)
        {
            document.EmpId = int.Parse(cmbDocEmpId.SelectedValue.ToString());
            document.DocumentName = txtDocName.Text;
            document.DocumentPath = txtDocPath.Text;

            var success = document.InsertDocument(document);
            if (success) 
            {
                MessageBox.Show("Successfully uploaded document");
                dgvEmployeeDocs.DataSource = document.GetDocuments();
                RefreshEmployeeDocsBind();
            }
        }

        private void btnEmpDocUpdate_Click(object sender, EventArgs e)
        {
            document.DocumentId = int.Parse(lblDocId.Text); 
            document.EmpId = int.Parse(cmbDocEmpId.SelectedValue.ToString());
            document.DocumentName = txtDocName.Text;
            document.DocumentPath = txtDocPath.Text;

            var success = document.UpdateDocument(document);
            if (success)
            {
                MessageBox.Show("Successfully uploaded document");
                dgvEmployeeDocs.DataSource = document.GetDocuments();
                RefreshEmployeeDocsBind();
            }
        }

        private void btnEmpDocDelete_Click(object sender, EventArgs e)
        {
            document.DocumentId = int.Parse(lblDocId.Text);

            var success = document.DeleteDocument(document);
          
                MessageBox.Show("Deleted document");
                dgvEmployeeDocs.DataSource = document.GetDocuments();
                RefreshEmployeeDocsBind();
            
        }

        private void LoadDemographicsData()
        {
            DataTable genderTable = reports.GetData("SELECT EmpGender AS Gender, COUNT(*) AS Count FROM Emp_Details GROUP BY EmpGender");
            DataTable nationalityTable = reports.GetData("SELECT EmpNationality AS Nationality, COUNT(*) AS Count FROM Emp_Details GROUP BY EmpNationality");

            dgvGender.DataSource = genderTable;
            dgvNationalities.DataSource = nationalityTable;

            chartGender.Series.Clear();
            var genderSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Gender Distribution",
                Color = System.Drawing.Color.Blue,
                IsValueShownAsLabel = true,
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar
            };

            foreach (DataRow row in genderTable.Rows)
            {
                genderSeries.Points.AddXY(row["Gender"], row["Count"]);
            }

            chartGender.Series.Add(genderSeries);

           
            chartNationalities.Series.Clear();
            var nationalitySeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Nationality Distribution",
                Color = System.Drawing.Color.Green,
                IsValueShownAsLabel = true,
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pyramid
            };

            foreach (DataRow row in nationalityTable.Rows)
            {
                nationalitySeries.Points.AddXY(row["Nationality"], row["Count"]);
            }

            chartNationalities.Series.Add(nationalitySeries);
        }

        private void btnEmpDocOpenFile_Click(object sender, EventArgs e)
        {
           
            // Extract the file name and directory path
            string fileName = txtDocName.Text;
            string directoryPath = txtDocPath.Text;

            string fullPath = Path.Combine(directoryPath, fileName);
            // Display the file path, file name, and directory path
            

            // Open the selected file with the default application
            try
            {
                Process.Start(fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open file. Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmpDetSave_Click(object sender, EventArgs e)
        {
            employmentDetails.EmpId = int.Parse(cmbEmpDetEmpId.SelectedValue.ToString());
            employmentDetails.JobTitle = txtJobTitle.Text;
            employmentDetails.Department = cmbDepartment.Text.ToString();
            employmentDetails.EmploymentStatus = cmbEmpDetEmpStatus.Text.ToString();
            employmentDetails.HireDate = monthHireDate.SelectionStart;

            var success = employmentDetails.InsertJobDetail(employmentDetails);

            if (success)
            {

                dgvEmploymentDetails.DataSource = employmentDetails.GetEmploymentDetails();
                RefreshEmploymentBind();

                MessageBox.Show("Employee has been updated successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");

            btnEmpDetCancel.PerformClick();
        }

        private void btnEmpDetApply_Click(object sender, EventArgs e)
        {
            employmentDetails.EmploymentId = int.Parse(lblEmpEmploymentId.Text);
            employmentDetails.EmpId = int.Parse(cmbEmpDetEmpId.SelectedValue.ToString());
            employmentDetails.JobTitle = txtJobTitle.Text;
            employmentDetails.Department = cmbDepartment.Text.ToString();
            employmentDetails.EmploymentStatus = cmbEmpDetEmpStatus.Text.ToString();
            employmentDetails.HireDate = monthHireDate.SelectionStart;

            var success = employmentDetails.UpdateJobDetail(employmentDetails);

            if (success)
            {

                dgvEmploymentDetails.DataSource = employmentDetails.GetEmploymentDetails();
                RefreshEmploymentBind();

                MessageBox.Show("Employee has been updated successfully");
            }
            else
                MessageBox.Show("Error occured. Please try again...");

            btnEmpDetCancel.PerformClick ();
        }

        private void btnEmpDetClear_Click(object sender, EventArgs e)
        {
            cmbEmpDetEmpId.Text = "";
            cmbEmpDetEmpStatus.Text = "";
            cmbDepartment.Text = "";
            txtJobTitle.Text = "";
            txtHireData.Text = "";
        }

        private void btnEmpDetCancel_Click(object sender, EventArgs e)
        {
            btnEmpDetAdd.Visible = true;
            btnEmpDetAdd.Enabled = true;
            btnEmpDetUpdate.Enabled = true;
            btnEmpDetUpdate.Visible = true;
            cmbEmpDetEmpId.Enabled = false;
            cmbEmpDetEmpStatus.Enabled = false;
            cmbDepartment.Enabled = false;
            monthHireDate.Visible = false;
            txtJobTitle.Enabled = false;
            txtHireData.Visible = true;
            btnEmpDetSave.Visible = false;
            btnEmpDetApply.Visible = false;
            btnEmpDetCancel.Visible = false;
            btnEmpDetDelete.Enabled = true;
            RefreshEmploymentBind() ;

        }

        private void btnAttenSave_Click(object sender, EventArgs e)
        {
            attendance.EmpId = int.Parse(cmbAttEmpId.SelectedValue.ToString());
            attendance.ClockInTime = DateTime.Parse(dtpClockIn.Value.ToString("HH:mm"));
            attendance.ClockOutTime = DateTime.Parse(dtpClockOut.Value.ToString("HH:mm"));



            attendance.ShiftDate = monthShiftDate.SelectionStart;

            var success = attendance.InsertAttendance(attendance);

            if (success)
            {
                dgvAttendanceDetails.DataSource = attendance.GetAttendance();
                RefreshAttendanceBind();
                MessageBox.Show("Shift added successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }

            btnAttenCancel.PerformClick();
        }

        private void btnAttenApply_Click(object sender, EventArgs e)
        {
            attendance.AttendanceId = int.Parse(lblAttendanceId.Text);
            attendance.EmpId = int.Parse(cmbAttEmpId.SelectedValue.ToString());
            attendance.ClockInTime = DateTime.Parse(dtpClockIn.Value.ToString("HH:mm"));
            attendance.ClockOutTime = DateTime.Parse(dtpClockOut.Value.ToString("HH:mm"));



            attendance.ShiftDate = monthShiftDate.SelectionStart;

            var success = attendance.UpdateAttendance(attendance);

            if (success)
            {
                dgvAttendanceDetails.DataSource = attendance.GetAttendance();
                RefreshAttendanceBind();
                MessageBox.Show("Shift updated successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }

            btnAttenCancel.PerformClick();
        }

        private void btnAttenCancel_Click(object sender, EventArgs e)
        {
            cmbAttEmpId.Enabled = false;
            txtClockIn.Visible = true;
            txtClockOut.Visible = true;
            txtShiftDate.Visible = true;
            dtpClockIn.Visible = false;
            dtpClockOut.Visible = false;
            monthShiftDate.Visible = false;
            btnAttenSave.Visible = false;
            btnAttenDelete.Enabled = true;
            btnAttenUpdate.Enabled = true;
            btnAttenUpdate.Visible = true;
            btnAttenAdd.Visible = true;
            btnAttenAdd.Enabled = true;
            btnAttenApply.Visible = false;
            btnAttenSave.Visible = false;
            btnAttenCancel.Visible = false;
            RefreshAttendanceBind() ;  
        }

        private void btnConSave_Click(object sender, EventArgs e)
        {
            contact.EmpId = int.Parse(cmbConEmp.SelectedValue.ToString());
            contact.ContactName = txtConName.Text;
            contact.ContactNumber = int.Parse(txtConNumber.Text);
            contact.ContactEmail = txtConEmail.Text;

            var success = contact.InsertContact(contact);

            if (success)
            {
                dgvContactInfo.DataSource = contact.GetContacts();
                RefreshContactsBind();
                MessageBox.Show("Contact added successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }

        }

        private void btnConApply_Click(object sender, EventArgs e)
        {
            contact.ContactId = int.Parse(lblContId.Text);
            contact.EmpId = int.Parse(cmbConEmp.SelectedValue.ToString());
            contact.ContactName = txtConName.Text;
            contact.ContactNumber = int.Parse(txtConNumber.Text);
            contact.ContactEmail = txtConEmail.Text;

            var success = contact.UpdateContact(contact);

            if (success)
            {
                dgvContactInfo.DataSource = contact.GetContacts();
                RefreshContactsBind();
                MessageBox.Show("Contact updated successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void btnConCancel_Click(object sender, EventArgs e)
        {
            cmbConEmp.Enabled = false;
            txtConName.Enabled = false;
            txtConNumber.Enabled = false;
            txtConEmail.Enabled = false;
            btnConAdd.Visible = true;
            btnConSave.Visible = false;
            btnConDelete.Enabled = true;
            btnConUpdate.Enabled = true;
            btnConApply.Visible = false;
            btnConCancel.Visible = false;
            btnConUpdate.Visible = true;

            RefreshContactsBind();
        }

        private void btnConClear_Click(object sender, EventArgs e)
        {
            cmbConEmp.Text = "";
            txtConName.Text = "";
            txtConNumber.Text = "";
            txtConEmail.Text = "";
        }
    }
    
    
}
