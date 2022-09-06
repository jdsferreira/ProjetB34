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
using Timesheet_II.Model;

namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Login.xaml
    /// </summary>
    public partial class Login : Window
    {

        public static string currentEmployeeId = "";
        public Login()
        {
            InitializeComponent();
        }

        

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (psswrdBx.Password == "admin" && rbtEmployee.IsChecked == true)
            {
                try
                {
                    if ((int.Parse(txtBxEmployeeId.Text)) > 0)
                    {
                        Employee employee = new Employee(int.Parse(txtBxEmployeeId.Text));

                        Punchcard punchcard = new Punchcard();
                        this.Visibility = Visibility.Hidden;
                        currentEmployeeId = employee.getEmployeeId().ToString();

                        punchcard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Code non valide");
                        txtBxEmployeeId.Clear();
                        psswrdBx.Clear();
                    }

                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Code non valide");
                    txtBxEmployeeId.Clear();
                    psswrdBx.Clear();
                }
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
