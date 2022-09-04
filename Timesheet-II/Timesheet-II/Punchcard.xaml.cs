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
using Timesheet_II.Model;


namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Punchcard.xaml
    /// </summary>

    
    public partial class Punchcard : Window
    {
        const int NB_DAYS_WEEK = 7;
       
        static List<Project> day1 = new List<Project>();
        static List<Project> day2 = new List<Project>();
        static List<Project> day3 = new List<Project>();
        static List<Project> day4 = new List<Project>();
        static List<Project> day5 = new List<Project>();
        static List<Project> weekend1 = new List<Project>();
        static List<Project> weekend2 = new List<Project>();
        public Punchcard()
        {
            InitializeComponent();
        }

        private void btnQuit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.ShowDialog();
        }

        private void selectMondayDate(object sender, SelectionChangedEventArgs e)
        {
            List<DateTime> daysOfWeek = new List<DateTime>();
            
       
            if (txtDay1Date.SelectedDate.Value.Date.DayOfWeek.ToString() == "Monday")
            {
                daysOfWeek.Add(txtDay1Date.SelectedDate.Value.Date);
                for (int i = 0; i < NB_DAYS_WEEK - 1; i++)
                {
                    DateTime day = new DateTime();
                    day = daysOfWeek[i].AddDays(1);
                    daysOfWeek.Add(day);
                }
                txtDay1Date.Text = daysOfWeek[0].ToString("dd/MM/yyyy");
                txtDay2Date.Text = daysOfWeek[1].ToString("dd/MM/yyyy");
                txtDay3Date.Text = daysOfWeek[2].ToString("dd/MM/yyyy");
                txtDay4Date.Text = daysOfWeek[3].ToString("dd/MM/yyyy");
                txtDay5Date.Text = daysOfWeek[4].ToString("dd/MM/yyyy");
                txtWeekend1Date.Text = daysOfWeek[5].ToString("dd/MM/yyyy");
                txtWeekend2Date.Text = daysOfWeek[6].ToString("dd/MM/yyyy");

            }
            else
            {
                MessageBox.Show("La date choisie doit être un lundi");
            }
            // Liste des jours fériés
            System.DateTime currentTime = new System.DateTime();
            List<DateTime> holidays = new List<DateTime>();
            holidays.Add(new DateTime(currentTime.Year, 1, 1));
            holidays.Add(new DateTime(currentTime.Year, 4, 15));
            holidays.Add(new DateTime(currentTime.Year, 5, 23));
            holidays.Add(new DateTime(currentTime.Year, 6, 24));
            holidays.Add(new DateTime(currentTime.Year, 7, 1));
            holidays.Add(new DateTime(currentTime.Year, 8, 1));
            holidays.Add(new DateTime(currentTime.Year, 9, 5));
            holidays.Add(new DateTime(currentTime.Year, 9, 30));
            holidays.Add(new DateTime(currentTime.Year, 10, 10));
            holidays.Add(new DateTime(currentTime.Year, 11, 11));
            holidays.Add(new DateTime(currentTime.Year, 12, 25));
            holidays.Add(new DateTime(currentTime.Year, 12, 26));
        }

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {

            int employeeNumber = Login.ListOfEmployees[0].getEmployeeId();
            txtId.Text = employeeNumber.ToString();

            List<string> weekDays = new List<string> {"Lundi",
                                                      "Mardi",
                                                      "Mercredi",
                                                      "Jeudi",
                                                      "Vendredi",
                                                      "Samedi",
                                                      "Dimanche"};

            cbxWeekDays.ItemsSource = weekDays;
            

        }

        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            Project project = new Project
            {
                ProjectId = int.Parse(txtProject.Text),
                Duration = int.Parse(txtDuration.Text)
            };
            if(cbxWeekDays.Text == "Lundi")
            {
                day1.Add(project);
            }
            else if (cbxWeekDays.Text == "Mardi")
            {
                day2.Add(project);
            }
            else if (cbxWeekDays.Text == "Mercredi")
            {
                day3.Add(project);
            }
            else if (cbxWeekDays.Text == "Jeudi")
            {
                day4.Add(project);
            }
            else if (cbxWeekDays.Text == "Vendredi")
            {
                day5.Add(project);
            }
            else if (cbxWeekDays.Text == "Samedi")
            {
                weekend1.Add(project);
            }
            else if (cbxWeekDays.Text == "Dimanche")
            {
                weekend2.Add(project);
            }

        }

        private void btnModify_Click(object sender, RoutedEventArgs e)
        {
            Project project = new Project
            {
                ProjectId = int.Parse(txtProject.Text),
            };

            if (cbxWeekDays.Text == "Lundi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Mardi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Mercredi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Jeudi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Vendredi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Samedi")
            {
                modifierDuration(project);
            }
            else if (cbxWeekDays.Text == "Dimanche")
            {
                modifierDuration(project);
            }
        }

        private void modifierDuration(Project project)
        {
            // Hypothèse : Il n'y a pas une infinité de projets, mais quelques-unes et ils ont leur code préétabli
            if (txtProject.Text == "900")
            {
                project.Duration = int.Parse(txtDuration.Text);
            }
            if (txtProject.Text == "1100")
            {
                project.Duration = int.Parse(txtDuration.Text);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Project project = new Project
            {
                ProjectId = int.Parse(txtProject.Text),
                Duration = int.Parse(txtDuration.Text)
            };
            if (cbxWeekDays.Text == "Lundi")
            {
                day1.Remove(project);
            }
            else if (cbxWeekDays.Text == "Mardi")
            {
                day2.Remove(project);
            }
            else if (cbxWeekDays.Text == "Mercredi")
            {
                day3.Remove(project);
            }
            else if (cbxWeekDays.Text == "Jeudi")
            {
                day4.Remove(project);
            }
            else if (cbxWeekDays.Text == "Vendredi")
            {
                day5.Remove(project);
            }
            else if (cbxWeekDays.Text == "Samedi")
            {
                weekend1.Remove(project);
            }
            else if (cbxWeekDays.Text == "Dimanche")
            {
                weekend2.Remove(project);
            }
        }
    }
}
