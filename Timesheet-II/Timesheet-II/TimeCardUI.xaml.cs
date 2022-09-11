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
using Timesheet_II.model;


namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Punchcard.xaml
    /// </summary>


    public partial class TimeCardUI : Window
    {
        //Model.WeekDay[] daysOfWeek = new Model.WeekDay[7];
        Employee employee;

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

        public TimeCardUI(int employeeID)
        {
            employee = new Employee(employeeID);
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
            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    if (cbxWeekDays.Text == "Lundi")
                    {
                        lstDay1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
                    else if (cbxWeekDays.Text == "Mardi")
                    {
                        lstDay2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                    else if (cbxWeekDays.Text == "Mercredi")
                    {
                        lstDay3.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                    else if (cbxWeekDays.Text == "Jeudi")
                    {
                        lstDay4.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                    else if (cbxWeekDays.Text == "Vendredi")
                    {
                        lstDay5.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                    else if (cbxWeekDays.Text == "Samedi")
                    {
                        lstWeekend1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                    else if (cbxWeekDays.Text == "Dimanche")
                    {
                        lstWeekend2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                    }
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

        void showProject(Project p)
        {
            txtProject.Text = p.ProjectId.ToString();
            txtDuration.Text = p.Duration.ToString();

        }

        private void lstDay1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay1.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Lundi";
            }
        }

        private void lstDay2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay2.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Mardi";
            }
        }

        private void lstDay3_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay3.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Mercredi";
            }
        }

        private void lstDay4_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay4.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Jeudi";
            }
        }

        private void lstDay5_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay5.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Vendredi";
            }
        }

        private void lstWeekend1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstWeekend1.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Samedi";
            }
        }

        private void lstWeekend2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstWeekend2.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = "Dimanche";
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem1 = lstDay1.SelectedItem as Project;
            var selectedItem2 = lstDay2.SelectedItem as Project;
            var selectedItem3 = lstDay3.SelectedItem as Project;
            var selectedItem4 = lstDay4.SelectedItem as Project;
            var selectedItem5 = lstDay5.SelectedItem as Project;
            var selectedItem6 = lstWeekend1.SelectedItem as Project;
            var selectedItem7 = lstWeekend2.SelectedItem as Project;

            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    if (cbxWeekDays.Text == "Lundi")
                    {
                        lstDay1.Items.Remove(selectedItem1);
                    }
                    else if (cbxWeekDays.Text == "Mardi")
                    {
                        lstDay2.Items.Remove(selectedItem2);

                    }
                    else if (cbxWeekDays.Text == "Mercredi")
                    {
                        lstDay3.Items.Remove(selectedItem3);

                    }
                    else if (cbxWeekDays.Text == "Jeudi")
                    {
                        lstDay4.Items.Remove(selectedItem4);

                    }
                    else if (cbxWeekDays.Text == "Vendredi")
                    {
                        lstDay5.Items.Remove(selectedItem5);

                    }
                    else if (cbxWeekDays.Text == "Samedi")
                    {
                        lstWeekend1.Items.Remove(selectedItem6);

                    }
                    else if (cbxWeekDays.Text == "Dimanche")
                    {
                        lstWeekend2.Items.Remove(selectedItem7);
                    }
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

        private void btnModify_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem1 = lstDay1.SelectedItem as Project;
            var selectedItem2 = lstDay2.SelectedItem as Project;
            var selectedItem3 = lstDay3.SelectedItem as Project;
            var selectedItem4 = lstDay4.SelectedItem as Project;
            var selectedItem5 = lstDay5.SelectedItem as Project;
            var selectedItem6 = lstWeekend1.SelectedItem as Project;
            var selectedItem7 = lstWeekend2.SelectedItem as Project;

            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    if (cbxWeekDays.Text == "Lundi" && selectedItem1 != null)
                    {
                        selectedItem1.ProjectId = int.Parse(txtProject.Text);
                        selectedItem1.Duration = int.Parse(txtDuration.Text);
                        lstDay1.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Mardi" && selectedItem2 != null)
                    {
                        selectedItem2.ProjectId = int.Parse(txtProject.Text);
                        selectedItem2.Duration = int.Parse(txtDuration.Text);
                        lstDay2.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Mercredi" && selectedItem3 != null)
                    {
                        selectedItem3.ProjectId = int.Parse(txtProject.Text);
                        selectedItem3.Duration = int.Parse(txtDuration.Text);
                        lstDay3.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Jeudi" && selectedItem4 != null)
                    {
                        selectedItem4.ProjectId = int.Parse(txtProject.Text);
                        selectedItem4.Duration = int.Parse(txtDuration.Text);
                        lstDay4.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Vendredi" && selectedItem5 != null)
                    {
                        selectedItem5.ProjectId = int.Parse(txtProject.Text);
                        selectedItem5.Duration = int.Parse(txtDuration.Text);
                        lstDay5.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Samedi" && selectedItem6 != null)
                    {
                        selectedItem6.ProjectId = int.Parse(txtProject.Text);
                        selectedItem6.Duration = int.Parse(txtDuration.Text);
                        lstWeekend1.Items.Refresh();
                    }
                    else if (cbxWeekDays.Text == "Dimanche" && selectedItem7 != null)
                    {
                        selectedItem7.ProjectId = int.Parse(txtProject.Text);
                        selectedItem7.Duration = int.Parse(txtDuration.Text);
                        lstWeekend2.Items.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("Veuillez cliquer sur un projet pour le sélectionner");
                        txtProject.Clear();
                        txtDuration.Clear();
                    }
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
