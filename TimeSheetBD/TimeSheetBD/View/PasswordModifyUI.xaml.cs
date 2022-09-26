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
        public PasswordModifyUI()
        {
            InitializeComponent();
        }

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {
            //insert code here, soit l'id de l'employee sur le txtIdEmployee et le rendre non editable : isEnable=False ou alors un beau label en entete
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
                clearFields();
                return;
            }

            updatePassword();
        }

        private void updatePassword()
        {
            EmployeeController fromControllers = new EmployeeController();
            List<Employee> listEmployees = fromControllers.getEmployeeList();

            Employee employee = new Employee();
            employee.EmployeeId = Int32.Parse(txtIdEmployee.Text);

            var foundEmployee = listEmployees.FirstOrDefault(emp => emp.EmployeeId == employee.EmployeeId);

            if (foundEmployee == null)
            {
                MessageBox.Show("Numéro d'employé erroné, veuillez recommencer!",
                                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            foundEmployee.Password = passBoxConfirmNewPassword.Password.ToString();
            fromControllers.updateEmployee(foundEmployee);

            MessageBox.Show("Le mot de passe a été mis à jour !",
                            "Succès ! ", MessageBoxButton.OK, MessageBoxImage.Information);

            clearFields();
        }

        private void btnInitializeClick(object sender, RoutedEventArgs e)
        {
            clearFields();
        }

        private void clearFields()
        {
            txtIdEmployee.Clear(); // to be removed
            passBoxNewPassword.Clear();
            passBoxConfirmNewPassword.Clear();
        }

    }
}
