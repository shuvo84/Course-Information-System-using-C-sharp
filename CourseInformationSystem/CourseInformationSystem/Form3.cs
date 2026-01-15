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
    public partial class Home : Form
    {
        
        public Home()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void SignIn_Click(object sender, EventArgs e)
        {
           if(comboBox1.SelectedItem.ToString() == "1st Semester")
           {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
           }

           else if (comboBox1.SelectedItem.ToString() == "2nd Semester")
           {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

           }

           else if (comboBox1.SelectedItem.ToString() == "3rd Semester")
           {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "4th Semester")
            {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "5th Semester")
            {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "6th Semester")
            {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "7th Semester")
            {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            else if (comboBox1.SelectedItem.ToString() == "8th Semester")
            {
                CourseList cl = new CourseList();
                cl.Show();
                cl.label3.Text = comboBox1.SelectedItem.ToString();
                this.Hide();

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
                    cl.dataGridView1.DataSource = dTable;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }

        }

        private void Home_Load(object sender, EventArgs e)
        {
            label1.Text = global.username;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }
    }
}
