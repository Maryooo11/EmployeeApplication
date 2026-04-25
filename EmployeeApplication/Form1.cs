using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeApplicatio;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        private object employees;

        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEmployees.ColumnCount = 4;
            dgvEmployees.Columns[0].Name = "Employee ID";
            dgvEmployees.Columns[1].Name = "First Name";
            dgvEmployees.Columns[2].Name = "Last Name";
            dgvEmployees.Columns[3].Name = "Position";

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
                txtID.Text,
                txtFirstName.Text,
                txtLastName.Text,
                txtPosition.Text
                );
           
            

            dgvEmployees.Rows.Add(
                emp.EmployeeID,
                emp.FirstName,
                emp.LastName,
                emp.Position
                );
            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();




        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
