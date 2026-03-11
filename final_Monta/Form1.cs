using System.Data.Common;

namespace final_Monta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();

            if (Username == "" || Password == "") ;
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }
           DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = " SELECT COUNT (*) FROM studentlist WHERE Username=@username AND password=@password";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@username", Username);
                cmd.Parameters.AddWithValue("@password", Password);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose();

                if (count == 0)
                {
                    MessageBox.Show("login Successful!");
                }
                else
                {
                    MessageBox.Show("Invalid username or passwoerd");
                }
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }    
}
