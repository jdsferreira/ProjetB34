using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtBxEmployeeId.Text == "admin" && psswrdBx.Password == "admin" && rbtEmployee.IsChecked ==true)
            {
                Punchcard punchcard = new Punchcard();
                this.Visibility = Visibility.Hidden;
                punchcard.Show();
            }
            else if(txtBxEmployeeId.Text == "admin" && psswrdBx.Password == "admin" && rbtManager.IsChecked == true)
            {
                Validation validation = new Validation();
                this.Visibility = Visibility.Hidden;
                validation.Show();
            }

            else
            {
                MessageBox.Show("Code non valide");
                txtBxEmployeeId.Clear();
                psswrdBx.Clear();
            }

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
