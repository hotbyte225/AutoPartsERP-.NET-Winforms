using System.Runtime.InteropServices.Swift;

namespace AutoPartsERP
{
    public partial class Login : Form
    {
        static string login_username = "admin";
        static string login_password = "12345";
        
        public Login()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {

            if(username.Text == login_username && password.Text == login_password)
            {
                this.Hide();
                Main main = new Main();
                
                main.Show();
                
            }
            else
            {
                MessageBox.Show("Incorrect login or password!");
            }
        }
    }
}
