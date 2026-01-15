using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CourseInformationSystem
{
    public partial class Login : Form
    {
        public string utype;
        public Login()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_MouseClick(object sender, MouseEventArgs e)
        {
            SignUp frm2 = new SignUp();
            frm2.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            

        }

        private void SignIn_Click(object sender, EventArgs e)
        {
            int i = 0;
            try
            {
                MySqlConnection con = new MySqlConnection("datasource= localhost; port = 3306; database= semester_info ; username= root; password= ");
                con.Open();
                MySqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from register_table where username='" + textBox1.Text + "' and password = '" + textBox2.Text + "'";

                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
                i = Convert.ToInt32(dt.Rows.Count.ToString());

                if (i == 0)
                {
                    MessageBox.Show("Invalid username or password");
                }
                else
                {
                    utype = dt.Rows[0][7].ToString();
                    if(utype == "A")
                    {
                        global.username = dt.Rows[0]["username"].ToString();
                        this.Hide();
                        Admin a = new Admin();
                        a.Show();
                       
                    }
                    else
                    {
                        global.username = dt.Rows[0]["username"].ToString();
                        this.Hide();
                        Home frm2 = new Home();
                        frm2.Show();
                    }
                    
                    
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
 
        }


        private void label2_Click(object sender, EventArgs e)
        {
            Forget_Password frm2 = new Forget_Password();
            frm2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Forget_Username frm2 = new Forget_Username();
            frm2.Show();
            this.Hide();
        }
    }
}
