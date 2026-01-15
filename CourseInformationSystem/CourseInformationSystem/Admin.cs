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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            label1.Text = global.username;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Select Semester";
           
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string one = "UPDATE `first_info` SET `Subject_name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teacher`='" + textBox4.Text + "' WHERE `Subject_code`='" + textBox2.Text + "'";

                string two = "UPDATE `second_info` SET `Subject_name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teacher`='" + textBox4.Text + "' WHERE `Subject_code`='" + textBox2.Text + "'";

                string three = "UPDATE `third_info` SET `Subject_name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teacher`='" + textBox4.Text + "' WHERE `Subject_code`='" + textBox2.Text + "'";

                string four = "UPDATE `fourth_details` SET `Subject Name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teachers Name`='" + textBox4.Text + "'WHERE `Subject Code`='" + textBox2.Text + "'";

                string five = "UPDATE `s_info` SET `Subject_name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teacher`='" + textBox4.Text + "' WHERE `Subject_code`='" + textBox2.Text + "'";

                string six = "UPDATE `sixth_details` SET `Subject Name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teachers Name`='" + textBox4.Text + "' WHERE `Subject Code`='" + textBox2.Text + "'";

                string seven = "UPDATE `seventh_details` SET `Subject Name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teachers Name`='" + textBox4.Text + "' WHERE `Subject Code`='" + textBox2.Text + "'";

                string eight = "UPDATE `eight_details` SET `Subject Name`='" + textBox1.Text + "',`Credit`='" + textBox3.Text + "',`Teachers Name`='" + textBox4.Text + "' WHERE `Subject Code`='" + textBox2.Text + "'";

                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();

                if (comboBox1.SelectedItem.ToString() == "1st Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(one, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.first_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "2nd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(two, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.second_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "3rd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(three, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.third_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "4th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(four, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.fourth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "5th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(five, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.s_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "6th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(six, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.sixth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "7th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(seven, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.seventh_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "8th Semester")
                {

                    MySqlCommand mycom = new MySqlCommand(eight, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Updated");

                    string displayQuery = "select * from semester_info.eight_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;

                }
                con.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "1st Semester")
            {

                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.first_info;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "2nd Semester")
            {

                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.second_info;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }

            else if (comboBox1.SelectedItem.ToString() == "3rd Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.third_info;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "4th Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.fourth_details;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "5th Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.s_info;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "6th Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.sixth_details;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "7th Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.seventh_details;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "8th Semester")
            {


                try
                {
                    string connection = "datasource=localhost;port=3306;username=root;password=";
                    string Query = "select * from semester_info.eight_details;";
                    MySqlConnection MyConn2 = new MySqlConnection(connection);
                    MySqlCommand MyCommand2 = new MySqlCommand(Query, MyConn2);
                    MySqlDataAdapter MyAdapter = new MySqlDataAdapter();
                    MyAdapter.SelectCommand = MyCommand2;
                    DataTable dTable = new DataTable();
                    MyAdapter.Fill(dTable);
                    dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            DataGridViewRow selectedRow = dataGridView1.Rows[index];
            textBox1.Text = selectedRow.Cells[0].Value.ToString();
            textBox2.Text = selectedRow.Cells[1].Value.ToString();
            textBox3.Text = selectedRow.Cells[2].Value.ToString();
            textBox4.Text = selectedRow.Cells[3].Value.ToString();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string one = "DELETE FROM `first_info` WHERE `Subject_code`='" + textBox2.Text + "'";

                string two = "DELETE FROM `second_info` WHERE `Subject_code`='" + textBox2.Text + "'";

                string three = "DELETE FROM `third_info` WHERE `Subject_code`='" + textBox2.Text + "'";

                string four = "DELETE FROM `fourth_details` WHERE `Subject Code`='" + textBox2.Text + "'";

                string five = "DELETE FROM `s_info`  WHERE `Subject_code`='" + textBox2.Text + "'";

                string six = "DELETE FROM `sixth_details` WHERE `Subject Code`='" + textBox2.Text + "'";

                string seven = "DELETE FROM `seventh_details` WHERE `Subject Code`='" + textBox2.Text + "'";

                string eight = "DELETE FROM `eight_details`  WHERE `Subject Code`='" + textBox2.Text + "'";

                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();

                if (comboBox1.SelectedItem.ToString() == "1st Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(one, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.first_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "2nd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(two, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.second_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "3rd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(three, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.third_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "4th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(four, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.fourth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "5th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(five, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.s_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "6th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(six, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.sixth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "7th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(seven, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.seventh_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "8th Semester")
                {

                    MySqlCommand mycom = new MySqlCommand(eight, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Deleted");

                    string displayQuery = "select * from semester_info.eight_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string one = "INSERT INTO `first_info`(`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string two = "INSERT INTO `second_info`(`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string three = "INSERT INTO `third_info`(`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string four = "INSERT INTO `fourth_details`(`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string five = "INSERT INTO `s_info`(`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string six = "INSERT INTO `sixth_details`(`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string seven = "INSERT INTO `seventh_details`(`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                string eight = "INSERT INTO `eight_details`(`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";

                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306;database = semester_info; username= root; password= ");
                con.Open();

                if (comboBox1.SelectedItem.ToString() == "1st Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(one, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.first_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "2nd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(two, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.second_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "3rd Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(three, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.third_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "4th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(four, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.fourth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "5th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(five, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.s_info";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "6th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(six, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.sixth_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "7th Semester")
                {
                    MySqlCommand mycom = new MySqlCommand(seven, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.seventh_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else if (comboBox1.SelectedItem.ToString() == "8th Semester")
                {

                    MySqlCommand mycom = new MySqlCommand(eight, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved");

                    string displayQuery = "select * from semester_info.eight_details";
                    MySqlCommand mycm = new MySqlCommand(displayQuery, con);
                    MySqlDataAdapter mda = new MySqlDataAdapter();
                    mda.SelectCommand = mycm;
                    DataTable dt = new DataTable();
                    mda.Fill(dt);
                    dataGridView1.DataSource = dt;

                }
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminUserPanel aup = new AdminUserPanel();
            this.Hide();
            aup.Show();
        }
    }
}
