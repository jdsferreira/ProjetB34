using System.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using TimeSheetBD.Controller;
using TimeSheetBD.Model;

namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour UcEmployeeManagement.xaml
    /// </summary>
    public partial class UcEmployeeManagement : UserControl
    {
        private EmployeeController employeeController;
        public UcEmployeeManagement()
        {
            InitializeComponent();
            employeeController = new EmployeeController();
        }
        private void handleItemSelection(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnAjouterClic(object sender, RoutedEventArgs e)
        {
            /*
             * * Réaliser des controles de validation sur la saisie de l'utilisateur
             */
            int employeeId = Int32.Parse(txtEmployeeId.Text);
            char genre = ' ';
            if (rbtFemale.IsChecked == true)
            {
                genre = 'F';
            }
            else if (rbtMale.IsChecked == true)
            {
                genre = 'M';
            }

            Employee employee = new Employee(
                employeeId, txtLastName.Text, txtFirstName.Text, txtAddress.Text,
                genre, txtLogin.Text, pbxPassword.Password, "Employee"
                );
            employeeController.createEmployee(employee);
            lsvEmployee.ItemsSource = employeeController.getEmployeeList();
            //Travailler les messages 
            MessageBox.Show("Employé créé avec succès", "Informations", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnModfiierClic(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = (Employee)lsvEmployee.SelectedItem;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Aucun employé n'a été sélectionné", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                /*
                 * Le responsable à sélectionné l'employé à modifier. On le passe en paramètre à l'interface de 
                 * mofification d'un employé (on passe aussi une référence vers l'objet employeeController associé
                 * à l'interface courante
                 */
                EmployeeModifyUI employeeModifyUI = new EmployeeModifyUI(employeeController, selectedEmployee);
                employeeModifyUI.ShowDialog();
                lsvEmployee.ItemsSource = employeeController.getEmployeeList();
            }
        }

        private void btnSupprimerClic(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = (Employee)lsvEmployee.SelectedItem;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Aucun employé n'a été sélectionné. Suppression impossible", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                /*
                 * On supprime de la BD l'employé dont le employeeId qui correpond à l'identifiant de l'employé
                 * sélectionné dans l'interface.
                 * 
                 *  On demande au responsable de confirmer l'opération avant de procéder à la suppression.
                 */
                MessageBoxResult response = MessageBox.Show("Vous êtes sûr de vouloir supprimer l'employé sélectionné?",
                    "Confirmation de l'action", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
                if (response == MessageBoxResult.Yes)
                {
                    employeeController.deleteEmployee(selectedEmployee.EmployeeId);
                    lsvEmployee.ItemsSource = employeeController.getEmployeeList();
                }
            }
        }

        private void btnFermerClic(object sender, RoutedEventArgs e)
        {
            //this.Close(); //utiliser le bouton sur la page principale ()
        }

        private void initUI(object sender, RoutedEventArgs e)
        {
            lsvEmployee.ItemsSource = employeeController.getEmployeeList();
        }
    }
}
