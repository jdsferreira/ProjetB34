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

namespace TimeSheetBD.View
{
    /// <summary>
    /// Cette page est vouée à disparaitre AdministrationUI.xaml
    /// </summary>
    public partial class AdministrationUI : Window
    {
        public AdministrationUI()
        {
            InitializeComponent();
        }

        /*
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

        private void btnConnexion(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                                      "Voulez-vous vraiment quitter cette session?",
                                      "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                LoginUI login = new LoginUI();
                login.ShowDialog();
            }
        }
        */
    }
}
