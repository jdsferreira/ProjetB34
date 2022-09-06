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
        /* Ce sera remplacé par le TimeCard TODO faire l'implantation des listViews vers le TimeCard
          static List<Project> day1 = new List<Project>();
          static List<Project> day2 = new List<Project>();
          static List<Project> day3 = new List<Project>();
          static List<Project> day4 = new List<Project>();
          static List<Project> day5 = new List<Project>();
          static List<Project> weekend1 = new List<Project>();
          static List<Project> weekend2 = new List<Project>();
        */

        public Punchcard()
        {
            InitializeComponent();
        }

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {

            txtId.Text = Login.currentEmployeeId;

            List<string> weekDays = new List<string> {"Lundi",
                                                      "Mardi",
                                                      "Mercredi",
                                                      "Jeudi",
                                                      "Vendredi",
                                                      "Samedi",
                                                      "Dimanche"};

            cbxWeekDays.ItemsSource = weekDays;


        }
        private void btnQuitClick(object sender, RoutedEventArgs e)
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


        private void btnAddClick(object sender, RoutedEventArgs e)
        {

            if (cbxWeekDays.Text == "Lundi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstDay1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }

            }
            else if (cbxWeekDays.Text == "Mardi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstDay2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }
            else if (cbxWeekDays.Text == "Mercredi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstDay3.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }
            else if (cbxWeekDays.Text == "Jeudi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstDay4.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }
            else if (cbxWeekDays.Text == "Vendredi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstDay5.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }
            else if (cbxWeekDays.Text == "Samedi")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstWeekend1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }
            else if (cbxWeekDays.Text == "Dimanche")
            {
                try
                {
                    if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                    {
                        lstWeekend2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else
                    {
                        MessageBox.Show("Projet ou duration non valides");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
                }
                catch (System.FormatException)
                {
                    MessageBox.Show("Projet ou duration non valides");
                    txtProject.Clear();
                    txtDuration.Clear();
                }
            }

        }

    }
}
