using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace East_and_west_managment_system
{
    public partial class Company : Form
    {
        public Company()
        {
            InitializeComponent();
            DisplayData_Company();
            ClearData();
        }

        SqlConnection con = new SqlConnection("Data Source=AMA-MOKTARAHMA;Initial Catalog=BariyoGalbeed;Integrated Security=True;");

        private void DisplayData_Company()
        {
            con.Open();
            string Query = "Select * From Company";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommand da = new SqlCommand();
            var ds = new DataSet();
            sda.Fill(ds);
            DGVcompany.DataSource = ds.Tables[0];
            con.Close();
        }

        private void ClearData()
        {
            txtcom_id.Clear();
            txtcom_name.Clear();
            txtemp_id.Clear();
            txtemp_name.Clear();
            txtcus_id.Clear();
            txtcus_name.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dt = DateTime.Now;
            label1Time.Text = dt.ToString("HH:MM:ss");
        }

        private void guna2CirclePictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void guna2CirclePictureBox6_Click(object sender, EventArgs e)
        {
            Admin_Dashboard admin = new Admin_Dashboard();
            admin.Show();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            
        }
    }
}
