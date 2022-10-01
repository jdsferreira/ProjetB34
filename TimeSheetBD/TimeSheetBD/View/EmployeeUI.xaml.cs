using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Effects;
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
        private ProjectTimeEntryController projectTimeEntryController;

        public EmployeeUI()
        {
            InitializeComponent();
            employeeController = new EmployeeController();
            projectTimeEntryController = new ProjectTimeEntryController();
        }


        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            /*
             * * Réaliser des controles de validation sur la saisie de l'utilisateur
             */
            int employeeId = Int32.Parse(txtEmployeeId.Text);
            char genre = ' ';
            if(rbtFemale.IsChecked == true)
            {
                genre = 'F';
            }
            else if(rbtMale.IsChecked == true)
            {
                genre = 'M';
            }

            Employee employee = new Employee(
                employeeId, txtLastName.Text, txtFirstName.Text, txtAddress.Text, 
                genre, txtLogin.Text, pbxPassword.Password, "Employee"
                );
            employeeController.createEmployee(employee);
            lsvEmployee.ItemsSource = employeeController.getEmployeeList();
            MessageBox.Show("Employé créé avec succès.", "Informations", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnModifyClick(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = (Employee)lsvEmployee.SelectedItem;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Vous devez sélectionner un employé dans la liste", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                /*
                 * Le responsable à sélectionné l'employé à modifier. On le passe en paramètre à l'interface de 
                 * mofification d'un employé (on passe aussi une référence vers l'objet employeeController associé
                 * à l'interface courante
                 */
                this.Effect = new BlurEffect();
                EmployeeModifyUI employeeModifyUI = new EmployeeModifyUI(employeeController, selectedEmployee);
                employeeModifyUI.ShowDialog();
                lsvEmployee.ItemsSource = employeeController.getEmployeeList();
            }
        }

        private void btnDeleteClick(object sender, RoutedEventArgs e)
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
                if(response == MessageBoxResult.Yes)
                {
                    employeeController.deleteEmployee(selectedEmployee.EmployeeId);
                    lsvEmployee.ItemsSource = employeeController.getEmployeeList();
                }
            }
        }

        private void initUI(object sender, RoutedEventArgs e)
        {
            lsvEmployee.ItemsSource = employeeController.getEmployeeList();
        }

       /**
        * Va afficher une listeview contenant les cartes de temps pour l'employé sélectionné. 
        * L'affichage se fera dans une nouvelle fenêtre.
        */
        private void btnShowClick(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = (Employee)lsvEmployee.SelectedItem;
            if(selectedEmployee == null)
            {
                MessageBox.Show("Vous devez sélectionner un employé dans la liste", "Attention",
                                 MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            this.Effect = new BlurEffect();
            TimeCardManagerUI timeCardManagerUI = new TimeCardManagerUI(selectedEmployee);
            timeCardManagerUI.ShowDialog();
        }

        private void btnProject_Click(object sender, RoutedEventArgs e)
        {
            this.Effect = new BlurEffect();
            ProjectUI projectManagement = new ProjectUI();
            projectManagement.ShowDialog();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Votre session sera fermé",
                                                      "Attention", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

            if (result == MessageBoxResult.OK)
            {
                LoginUI login = new LoginUI();
                this.Close();
                login.ShowDialog();
            }
        }

        private void btnQuit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Voulez-vous vraiment quitter?",
                                                      "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Environment.Exit(0);
            }
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            this.Effect = null;
        }
    }
}
