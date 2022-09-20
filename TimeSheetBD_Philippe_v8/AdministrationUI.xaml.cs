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
using TimeSheetBD.Models;
using TimeSheetBD.Controllers;

namespace TimeSheetBD
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /*
         * Événement pour que l'utilisateur puisse modifier son mot de passe. 
         * Note 1 : Il y a une gestion des erreurs de saisie 
         * Note 2 : Présentement, il doit saisir son login (ce qui devrait être éventuellement automatiser) pour modifier le bon enregistrement
         * Note 3 : Le nouveau mot de passe ajouté au système s'ajoute à la BD, mais n'est pas transformé avec SHA1 ; à chercher comment
         */
        private void btnModfiierClic(object sender, RoutedEventArgs e)
        {

            if (txtLogin.Text == "" || passBoxNouveauMP.Password.ToString() == "" || passBoxConfirmationNouveauMP.Password.ToString() == "" || passBoxAncienMP.Password.ToString() == "")
            {
                MessageBox.Show("Il faut tout remplir les champs, veuillez recommencer !",
                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                if (passBoxNouveauMP.Password.ToString() != passBoxConfirmationNouveauMP.Password.ToString())
                {
                    MessageBox.Show("Les deux mots de passe ne sont pas identique, veuillez recommencer !",
                    "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
                    nettoyerChamps();
                }
                else
                {
                    mettreAJourMotDePasse();                    
                }
            }
        }

        private void mettreAJourMotDePasse()
        {
            Employee employee = new Employee();

            employee.Login = txtLogin.Text;
            employee.Password = passBoxAncienMP.Password.ToString();

            EmployeeController selectedEmployee = new EmployeeController();

            if (selectedEmployee.showAnEmployee(employee) != null)
            {
                employee.Password = passBoxConfirmationNouveauMP.Password.ToString();
                EmployeeController modifiedEmployee = new EmployeeController();
                modifiedEmployee.updatePassword(employee);
            }
            else
            {
                MessageBox.Show("Le login ou ancien mot de passe saisi n'existe pas ou est erroné, veuillez recommencer !",
                "Erreur : Mise à jour du mot de passe impossible", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            nettoyerChamps();         
        }


        private void btnEffacerClic(object sender, RoutedEventArgs e)
        {
            nettoyerChamps();
        }

        private void nettoyerChamps()
        {
            txtLogin.Clear();
            passBoxAncienMP.Clear();
            passBoxNouveauMP.Clear();
            passBoxConfirmationNouveauMP.Clear();
        }

        private void btnQuitterClic(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
