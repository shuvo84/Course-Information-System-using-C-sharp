using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CourseInformationSystem
{
    public partial class AdminUserPanel : Form
    {
        public AdminUserPanel()
        {
            InitializeComponent();
            gridView();
        }

        public void gridView()
        {
            try
            {
                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();
                string displayQuery = "select * from register_table";
                MySqlCommand mycom = new MySqlCommand(displayQuery, con);
                MySqlDataAdapter mda = new MySqlDataAdapter();
                mda.SelectCommand = mycom;
                DataTable dt = new DataTable();
                mda.Fill(dt);
                dataGridView1.DataSource = dt;

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            this.Hide();
        }

        private void AdminUserPanel_Load(object sender, EventArgs e)
        {
            label1.Text = global.username;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306; database = semester_info;  username= root; password= ");
                con.Open();
                string insertQuery = "INSERT INTO `register_table`(`type`, `uni_id`, `fullname`, `username`, `password`, `email`, `Phone_no`, `UserType`) VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "');";
                MySqlCommand mycom = new MySqlCommand(insertQuery, con);
                mycom.ExecuteNonQuery();
                MessageBox.Show("Data Saved");
                gridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();

                string deleteQuery = "DELETE FROM `register_table` WHERE `username`='" + textBox4.Text + "'";
                if (MessageBox.Show("Sure?", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    MySqlCommand mycom = new MySqlCommand(deleteQuery, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");
                    gridView();

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                    textBox8.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();

                string updateQuery = "UPDATE `register_table` SET `type`='" + textBox1.Text + "',`uni_id`='" + textBox2.Text + "',`fullname`='" + textBox3.Text + "',`password`='" + textBox5.Text + "',`email`='" + textBox6.Text + "',`Phone_no`='" + textBox7.Text + "',`UserType`='" + textBox8.Text + "' WHERE `username`='" + textBox4.Text + "'";
                MySqlCommand mycom = new MySqlCommand(updateQuery, con);
                mycom.ExecuteNonQuery();
                MessageBox.Show("Data Updated");
                gridView();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            DataGridViewRow selectedRow = dataGridView1.Rows[index];
            textBox1.Text = selectedRow.Cells[0].Value.ToString();
            textBox2.Text = selectedRow.Cells[1].Value.ToString();
            textBox3.Text = selectedRow.Cells[2].Value.ToString();
            textBox4.Text = selectedRow.Cells[3].Value.ToString();
            textBox5.Text = selectedRow.Cells[4].Value.ToString();
            textBox6.Text = selectedRow.Cells[5].Value.ToString();
            textBox7.Text = selectedRow.Cells[6].Value.ToString();
            textBox8.Text = selectedRow.Cells[7].Value.ToString();
        }
    }
}
