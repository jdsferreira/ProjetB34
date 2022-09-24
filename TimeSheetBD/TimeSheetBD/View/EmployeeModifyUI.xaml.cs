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
    /// Logique d'interaction pour EmployeeModifyUI.xaml
    /// </summary>
    public partial class EmployeeModifyUI : Window
    {
        EmployeeController employeeController;
        Employee employee;
        public EmployeeModifyUI(EmployeeController employeeController, Employee employeeToModify)
        {
            InitializeComponent();
            this.employeeController = employeeController;
            this.employee = employeeToModify;
        }

        private void btnModifyClick(object sender, RoutedEventArgs e)
        {
            if (validateData())
            {
                Employee modifiedEmployee = new Employee()
                {
                    EmployeeId = employee.EmployeeId,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Address = txtAddress.Text,
                    Gender = employee.Gender,
                    Login = employee.Login,
                    Password = employee.Password,
                    Role = employee.Role
                };
                employeeController.updateEmployee(modifiedEmployee);
                //Travailler les messages 
                MessageBox.Show("Employé modifié avec succès", "Informations", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Vous devez renseigner tous les champs", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void btnCancelClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult response = MessageBox.Show("Vous êtes sûr de vouloir annuler?",
                                        "Confirmation de l'action", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
            if (response == MessageBoxResult.Yes)
            {
                this.Close();

            }
        }

        private void initUI(object sender, RoutedEventArgs e)
        {
            txtEmployeeId.Text = employee.EmployeeId.ToString();
            txtEmployeeId.IsEnabled = false;
            txtLastName.Text = employee.LastName;
            txtFirstName.Text = employee.FirstName;
            txtAddress.Text = employee.Address;
            if (employee.Gender == 'M')
            {
                rbtMale.IsChecked = true;
                rbtFemale.IsChecked = false;
            }
            else
            {
                rbtMale.IsChecked = false;
                rbtFemale.IsChecked = true;
            }
        }

        private bool validateData()
        {
            /*
             * Cette méthode s'assure que le responsable a renseigné tous les champs modifiables.
             * Elle évite donc de mettre à jour l'employé sélectionné avec des informations vide 
             * pour le prénom, le nom, l'adresse et le genre.
             */
            bool updateValide = (
                   !string.IsNullOrEmpty(txtLastName.Text) && !string.IsNullOrEmpty(txtFirstName.Text) &&
                   !string.IsNullOrEmpty(txtLastName.Text) && (rbtFemale.IsChecked == true || rbtMale.IsChecked == true)

                );
            if (updateValide)
            {
                return true;
            }
            return false;
        }
    }
}
