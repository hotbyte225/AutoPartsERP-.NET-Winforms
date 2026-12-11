using Microsoft.VisualBasic;
using System.Data;
using System.Data;
using System.Runtime;
using System.Windows.Forms;

namespace AutoPartsERP
{

    public partial class Home : Form
    {




        public Home()
        {
            InitializeComponent();
            OpenPage(new Dashboard());


        }


        private Form currentPage;
        private void OpenPage(Form page)
        {
            if (currentPage != null)
            {
                currentPage.Close();
                currentPage.Dispose();
            }

            currentPage = page;

            contentPanel.Controls.Clear();

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(page);
            page.Show();
        }





        private void menu1_SelectChanged_1(object sender, AntdUI.MenuSelectEventArgs e)
        {

            switch (e.Value.ID)
            {
                case "dashboard":
                    OpenPage(new Dashboard());
                    
                    break;

                case "products":
                    OpenPage(new Products());
                    
                    break;


            }
        }
    }
}
