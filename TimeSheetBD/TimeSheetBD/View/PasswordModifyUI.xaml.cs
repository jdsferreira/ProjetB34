using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using TimeSheetBD.Controller;
using TimeSheetBD.Model;

namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour PasswordModifyUI.xaml
    /// </summary>
    public partial class PasswordModifyUI : Window
    {
        private Employee connectedEmployee;

        public PasswordModifyUI(Employee connectedEmployee)
        {
            this.connectedEmployee = connectedEmployee;
            InitializeComponent();
        }

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {
            txtIdEmployee.Text = connectedEmployee.EmployeeId.ToString();
        }

        private void btnModifyClick(object sender, RoutedEventArgs e)
        {
            if (txtIdEmployee.Text == "" 
                || passBoxNewPassword.Password.ToString() == "" 
                || passBoxConfirmNewPassword.Password.ToString() == "")
            {
                MessageBox.Show("Vous devez remplir tous les champs.",
                                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (passBoxNewPassword.Password.ToString() != passBoxConfirmNewPassword.Password.ToString())
            {
                MessageBox.Show("Vous devez saisir deux mots de passe identiques.",
                                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            updatePassword();
        }

        private void updatePassword()
        {
            EmployeeController fromControllers = new EmployeeController();
            List<Employee> listEmployees = fromControllers.getEmployeeList();

            //Employee employee = new Employee();
            //employee.EmployeeId = Int32.Parse(txtIdEmployee.Text);
            //var foundEmployee = listEmployees.FirstOrDefault(emp => emp.EmployeeId == employee.EmployeeId);
            
            if (connectedEmployee == null)
            {
                MessageBox.Show("Numéro d'employé erroné, veuillez recommencer!",
                                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            connectedEmployee.Password = passBoxConfirmNewPassword.Password.ToString();
            fromControllers.updateEmployee(connectedEmployee);

            MessageBox.Show("Le mot de passe a été mis à jour !",
                            "Succès !", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult response = MessageBox.Show("Voulez-vous vraiment annuler?",
                                                        "Confirmation de l'action", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
            if (response == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
    }
}
