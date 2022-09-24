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
using TimeSheetBD.Controller;
using TimeSheetBD.Model;

namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour EmployeeUI.xaml
    /// </summary>
    public partial class EmployeeUI : Window
    {
        private EmployeeController employeeController;
        private Employee connectedEmployee;
        public EmployeeUI(Employee connectedEmployee)
        {
            InitializeComponent();
            employeeController = new EmployeeController();
            this.connectedEmployee = connectedEmployee;
            //Juste pour des fins de démonstartion
            txtEmployeeId.Text = connectedEmployee.EmployeeId.ToString();
        }

        private void btnQuitClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                                       "Voulez-vous vraiment quitter?",
                                       "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                //LoginUI login = new LoginUI();
                //login.ShowDialog();
            }
        }

    }
}
