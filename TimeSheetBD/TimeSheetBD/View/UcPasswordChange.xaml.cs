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
using System.Windows.Navigation;
using System.Windows.Shapes;
using TimeSheetBD.Controller;
using TimeSheetBD.Model;

namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour ucEmployeeUI.xaml
    /// </summary>
    public partial class UcPasswordChange : UserControl
    {
        public UcPasswordChange()
        {
            InitializeComponent();
        }

        private void initUI(object sender, RoutedEventArgs e)
        {
            //insert code here
        }

        /*
         * Événement pour que l'utilisateur puisse modifier son mot de passe. 
         * Note 1 : Il y a une gestion des erreurs de saisie 
         * Note 2 : Présentement, il doit saisir son login (ce qui devrait être éventuellement automatiser) pour modifier le bon enregistrement
         * Note 3 : Le nouveau mot de passe ajouté au système s'ajoute à la BD, mais n'est pas transformé avec SHA1 ; à chercher comment
         */
        private void btnModifyClick(object sender, RoutedEventArgs e)
        {
            if (txtIdEmployee.Text == "" ||
               passBoxNewPassword.Password.ToString() == "" ||
               passBoxConfirmNewPassword.Password.ToString() == "")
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
                MessageBox.Show("Numéro d'employé erroné, veuillez recommencer !",
                                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            foundEmployee.Password = passBoxConfirmNewPassword.Password.ToString();
            fromControllers.updateEmployee(foundEmployee);

            MessageBox.Show("Le mot de passe est mis à jour !",
                            "Succès ! ", MessageBoxButton.OK, MessageBoxImage.Information);

            clearFields();
        }

        private void btnInitializeClick(object sender, RoutedEventArgs e)
        {
            clearFields();
        }

        private void clearFields()
        {
            txtIdEmployee.Clear();
            passBoxNewPassword.Clear();
            passBoxConfirmNewPassword.Clear();
        }

    }
}
