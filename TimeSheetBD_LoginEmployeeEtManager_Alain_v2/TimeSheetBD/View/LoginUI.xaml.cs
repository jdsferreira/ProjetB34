using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Logique d'interaction pour LoginUI.xaml
    /// </summary>
    public partial class LoginUI : Window
    {
        public LoginUI()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            Employee employee = new Employee();

            //LoginUIController selectedLoginUI = new LoginUIController();

            if (rbtEmployee.IsChecked == true)
            {
               
                    if ((employee.Login == txtBxLogin.Text) && (employee.Password == psswrdBx.Password))
                    {
                        MessageBox.Show("Login valide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                        // pour validation
                    }
                    else
                    {
                        MessageBox.Show("Mot de pass  invalide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }


            }
            else if (rbtManager.IsChecked == true)
            {

                    if ((employee.Login == txtBxLogin.Text) && (employee.Password == psswrdBx.Password))
                    {
                        MessageBox.Show("Login valide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                        //
                    }
                    else
                    {
                        MessageBox.Show("Mot de pass  invalide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }

             
        }

       
        private void handleRadioButtonCheck(object sender, RoutedEventArgs e)
        {
            if (rbtEmployee.IsChecked == true)
            {
                lblLogin.Content = "Login";
                txtBxLogin.Text = "";
                txtBxLogin.ToolTip = "Entrez votre numéro d'employé";
            }
            else if (rbtManager.IsChecked == true)
            {
                lblLogin.Content = "Utilisateur";
                txtBxLogin.Text = "admin";
                txtBxLogin.ToolTip = "Réservé à l'utilisateur admin";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
