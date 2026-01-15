using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CourseInformationSystem
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void label5_MouseClick(object sender, MouseEventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void SignUp_Load(object sender, System.EventArgs e)
        {
            comboBox1.Items.Add("Student");
            comboBox1.Items.Add("Teacher");

        }

        private void SignIn_Click(object sender, System.EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) == true)
            {
                MessageBox.Show("Fullname cannot be Blank!");
            }


            else if (string.IsNullOrEmpty(textBox3.Text) == true)
            {
                MessageBox.Show("Username cannot be Blank!");
            }

            else if (string.IsNullOrEmpty(textBox4.Text) == true)
            {
                MessageBox.Show("Password cannot be Blank!");
            }

            else if (textBox4.Text != textBox5.Text)
            {
                MessageBox.Show("Password didn't match!");
            }

            else if (string.IsNullOrEmpty(textBox7.Text) == true)
            {
                MessageBox.Show("Email is requried!");
            }

            else if (string.IsNullOrEmpty(textBox6.Text) == true)
            {
                MessageBox.Show("Phone Number is requried!");
            }

            else
            {
                try
                {


                    MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306; database= semester_info ; username= root; password= ");
                    con.Open();
                    string insertQuery = "insert into register_table (`type`, `uni_id`, `fullname`, `username`, `password`, `email`, `Phone_no`) values('" + comboBox1.SelectedItem.ToString()+ "', '" + textBox1.Text + "', '" + textBox2.Text + "','" + textBox3.Text + "', '" + textBox4.Text + "', '" + textBox7.Text + "', '" + textBox6.Text + "');";
                    MySqlCommand mycom = new MySqlCommand(insertQuery, con);
                    mycom.ExecuteNonQuery();
                    MessageBox.Show("Data Saved and SignUp Complete!!");
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

            if (comboBox1.SelectedItem.ToString() == "Student")
            {
                groupBox1.Enabled = true;
            }
            else
            {
                groupBox1.Enabled = false;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Select You are Student or Teacher";
            groupBox1.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }
    }
}
