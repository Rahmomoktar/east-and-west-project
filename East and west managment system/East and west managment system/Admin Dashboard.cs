using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace East_and_west_managment_system
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dt = DateTime.Now;
            label1Time.Text = dt.ToString("HH:MM:ss");
        }

        private void btncompany_Click(object sender, EventArgs e)
        {
            Company company = new Company();
            company.ShowDialog();
        }

        private void btncustomer_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Company comp = new Company();
            comp.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.ShowDialog();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
           
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Employees_Form employees_Form = new Employees_Form();
            employees_Form.Show();
        }

        private void btnemployee_Click(object sender, EventArgs e)
        {
            Employees_Form employees = new Employees_Form();
            employees.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Salary_Form salary_Form = new Salary_Form();
            salary_Form.ShowDialog();
        }

        private void btnsalary_Click(object sender, EventArgs e)
        {
           Salary_Form salary_form = new Salary_Form();
            salary_form.ShowDialog();
        }

        private void guna2CirclePictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void guna2CirclePictureBox2_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2CirclePictureBox4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void guna2CirclePictureBox6_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            login_Form.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            login_Form.ShowDialog();
        }

        private void guna2CirclePictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Vehicles vehicles = new Vehicles();
            vehicles.ShowDialog();
        }

        private void btnvehicles_Click(object sender, EventArgs e)
        {
            Vehicles v = new Vehicles();    
            v.ShowDialog();
        }

        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnopen_Click(object sender, EventArgs e)
        {
            Company company = new Company();    
            company.ShowDialog();
        }

    }
}
