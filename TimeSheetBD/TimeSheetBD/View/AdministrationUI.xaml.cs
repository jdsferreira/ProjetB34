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
    /// Interaction logic for AdministrationUI.xaml
    /// </summary>
    public partial class AdministrationUI : Window
    {
        public AdministrationUI()
        {
            InitializeComponent();
        }

        // accèes temporaire à l'interface Gestion de projet
        private void btnAccessProjectMangemnt_Click(object sender, RoutedEventArgs e)
        {
            ProjectUI projectUI = new ProjectUI();
            this.Close();
            projectUI.ShowDialog();
        }
    }
}
