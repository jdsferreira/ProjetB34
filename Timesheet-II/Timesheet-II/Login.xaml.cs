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
        public Login()
        {
            InitializeComponent();
        }

        public static Employee employee = new Employee();
        public static Employee[] ListOfEmployees = new Employee[1];

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtBxEmployeeId.Text == "345" && psswrdBx.Password == "admin" && rbtEmployee.IsChecked ==true)
            {                                               
                int employeeId= Int32.Parse(txtBxEmployeeId.Text);
                Employee employee = new Employee(employeeId);
                ListOfEmployees[0] = employee;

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
