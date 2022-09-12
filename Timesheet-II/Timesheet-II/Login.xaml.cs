using System;
using System.Text.RegularExpressions;
using System.Windows;
using Timesheet_II.model;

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
            if (rbtEmployee.IsChecked == true)
            {
                if (validateEmployeeID(txtBxEmployeeId.Text) && psswrdBx.Password.Equals("admin"))
                {
                    int employeeID = Int32.Parse(txtBxEmployeeId.Text);
                    TimeCardUI timeCardUI = new TimeCardUI(employeeID);
                    Close();
                    timeCardUI.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Identifiant de l'employé ou mot de passe invalide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (rbtManager.IsChecked == true)
            {
                if (txtBxEmployeeId.Text.Equals("admin") && psswrdBx.Password.Equals("admin"))
                {
                    ValidationUI validation = new ValidationUI();
                    Close();
                    validation.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Identifiant ou mot de passe invalide", "Erreur : connexion impossible",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool validateEmployeeID(string employeeID)
        {
            String motif = "^[0-9]+$";
            Regex er = new Regex(motif);
            return er.IsMatch(employeeID) && Int32.Parse(txtBxEmployeeId.Text) > 0;
        }

        private void handleRadioButtonCheck(object sender, RoutedEventArgs e)
        {
            if (rbtEmployee.IsChecked == true)
            {
                lblEmployeeId.Content = "Employé ID";
                txtBxEmployeeId.Text = "";
                txtBxEmployeeId.ToolTip = "Entrez votre numéro d'employé";
            }
            else if (rbtManager.IsChecked == true)
            {
                lblEmployeeId.Content = "Utilisateur";
                txtBxEmployeeId.Text = "admin";
                txtBxEmployeeId.ToolTip = "Réservé à l'utilisateur admin";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
