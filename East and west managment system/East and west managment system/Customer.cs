using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace East_and_west_managment_system
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source=AMA-MOKTARAHMA;Initial Catalog=BariyoGalbeed;Integrated Security=True;");

        private void DisplayData_Company()
        {
            con.Open();
            string Query = "Select * From Customer";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommand da = new SqlCommand();
            var ds = new DataSet();
            sda.Fill(ds);
            DGVcustomer.DataSource = ds.Tables[0];
            con.Close();
        }

        private void ClearData()
        {
            txtcus_id.Clear();
            txtcus_name.Clear();
            txtcus_address.Clear();
            txtcus_phone.Clear();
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

        private void Customer_Load(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

        }

        private void DGVcustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {

        }

        private void btnreport_Click(object sender, EventArgs e)
        {

        }

        private void txtsearching_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {

            if (txtcus_id.Text == "" || txtcus_name.Text == "" || txtcus_address.Text == "" || cmbcus_gender.Text == "" || txtcus_phone.Text =="")
            {
                MessageBox.Show("Please Enter Missing Information", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Insert Into Customer values(@cus_id,@cus_name,@cus_address,@cus_gender,@cus_phone,@date)", con);

                    cmd.Parameters.AddWithValue("@cus_id", txtcus_id.Text);
                    cmd.Parameters.AddWithValue("@cus_name", txtcus_name.Text);
                    cmd.Parameters.AddWithValue("@cus_address", txtcus_address.Text);
                    cmd.Parameters.AddWithValue("@cus_gender", cmbcus_gender.Text);
                    cmd.Parameters.AddWithValue("@cus_phone", txtcus_phone.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Added Seccssesfuly.");
                    con.Close();
                    DisplayData_Company();
                    ClearData();


                }
                catch (Exception ex)
                {


                    MessageBox.Show(ex.Message);
                }

                finally { con.Close(); }
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
