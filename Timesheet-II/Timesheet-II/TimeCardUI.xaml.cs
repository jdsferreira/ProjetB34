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
using Timesheet_II.utils;


namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Punchcard.xaml
    /// </summary>


    public partial class TimeCardUI : Window
    {
        const int NB_DAYS_WEEK = 7;
        WeekDay[] weekDays = new WeekDay[NB_DAYS_WEEK];
        Employee employee;
        List<Project> projectListDay1 = new List<Project>();
        List<Project> projectListDay2 = new List<Project>();
        List<Project> projectListDay3 = new List<Project>();
        List<Project> projectListDay4 = new List<Project>();
        List<Project> projectListDay5 = new List<Project>();
        List<Project> projectListWknd1 = new List<Project>();
        List<Project> projectListWknd2 = new List<Project>();
        List<string> daysList;

        public TimeCardUI(int employeeID)
        {
            employee = new Employee(employeeID);
            InitializeComponent();
        }

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {

            TimeCard timeCard = new TimeCard();
            timeCard.DaysOfWeek = weekDays;
            employee.TimeCard = timeCard;

            //On récupère l'ID de l'employée qui s'est connecté
            txtId.Text = employee.EmployeeID.ToString();

            //On initialise l'attribut day pour chaque objet WeekDay du tableau daysOfWeek
            initDaysOfWeek();

            // On attribue un liste de projets pour chaque jour de la feuille de temps
            weekDays[0].ProjectList = projectListDay1;
            weekDays[1].ProjectList = projectListDay2;
            weekDays[2].ProjectList = projectListDay3;
            weekDays[3].ProjectList = projectListDay4;
            weekDays[4].ProjectList = projectListDay5;
            weekDays[5].ProjectList = projectListWknd1;
            weekDays[6].ProjectList = projectListWknd2;

            //Désactivation des boutons des gestion des projets
            btnAdd.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnModify.IsEnabled = false;
            btnQuit.IsEnabled = false;


        }

        private void initDaysOfWeek()
        {
            for (int i = 0; i < weekDays.Length; i++)
            {
                weekDays[i] = new WeekDay((WeekDay.Day)i);
            }
        }
        

        private void handlePickDate(object sender, SelectionChangedEventArgs e)
        {
            //On récupère le jour de la semaine correspondant à la date sélectionné
            DayOfWeek dayOfWeek;
            int offset;//Décalage par défaut si le jour sélectionné est dimanche
            DateTime selectedDate = (DateTime)dtpSelectedDay.SelectedDate;
            dayOfWeek = selectedDate.DayOfWeek;
            //Calcul du décalage entre le jours courant et un élément du tableau daysOfWeek
            foreach (WeekDay day in weekDays)
            {
                if (dayOfWeek != DayOfWeek.Sunday)
                {
                    offset = ((int)day.DayValue + 1) - (int)dayOfWeek;
                }
                else
                {
                    offset = (int)day.DayValue - (NB_DAYS_WEEK - 1);
                }
                day.DayDate = selectedDate.AddDays(offset);
            }

            //Liaison entre la listeview et le tableau daysOfWeek
            txbStart.Text = "Semaine du " + weekDays[0].DayDate.ToString("dddd dd MMMM yyyy");
            txbEnd.Text = " au " + weekDays[6].DayDate.ToString("dddd dd MMMM yyyy");


            //Création d'une liste DateTime avec les dates de la liste weekDays (de la feuille de temps)
            //Cette liste affichera la date de chaque jour de la semaine dans le combobox
            List<DateTime> dateDaysOfWeek = new List<DateTime>();
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                dateDaysOfWeek.Add(weekDays[i].DayDate);
            }

            //Peuplement du combobox des jours avec les jours de la semaine
            daysList = new List<string> {"Lundi " + dateDaysOfWeek[0].ToString("dd/MM/yyyy"),
                                         "Mardi " + dateDaysOfWeek[1].ToString("dd/MM/yyyy"),
                                         "Mercredi " + dateDaysOfWeek[2].ToString("dd/MM/yyyy"),
                                         "Jeudi " + dateDaysOfWeek[3].ToString("dd/MM/yyyy"),
                                         "Vendredi " + dateDaysOfWeek[4].ToString("dd/MM/yyyy"),
                                         "Samedi " + dateDaysOfWeek[5].ToString("dd/MM/yyyy"),
                                         "Dimanche " + dateDaysOfWeek[6].ToString("dd/MM/yyyy")};

            cbxWeekDays.ItemsSource = daysList;
           
            //Activation des boutons de gestion après avoir sélectionné une date
            btnAdd.IsEnabled = true;
            btnDelete.IsEnabled = true;
            btnModify.IsEnabled = true;
            btnQuit.IsEnabled = true;
        }


        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    if (cbxWeekDays.Text == daysList[0])
                    {
                        //Affichage dans l'interface
                        lstDay1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });
                        //Ajout du projet à la journée du TimeCard de l'objet employee
                        projectListDay1.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[1])
                    {
                        lstDay2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });



                        projectListDay2.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[2])
                    {
                        lstDay3.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                        projectListDay3.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[3])
                    {
                        lstDay4.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                        projectListDay4.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[4])
                    {
                        lstDay5.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                        projectListDay5.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[5])
                    {
                        lstWeekend1.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                        projectListWknd1.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                    }
                    else if (cbxWeekDays.Text == daysList[6])
                    {
                        lstWeekend2.Items.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                        projectListWknd2.Add(new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });

                    }
                }
                else
                {
                    MessageBox.Show("Projet ou duration non valides");
                    unselectAllPunchcard();
                }
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou duration non valides");
                unselectAllPunchcard();
            }

        }

        /*Groupe de méthodes pour afficher la journée et les projects selectionnés sur les listes de la feuille de temps de l'employé. Cela servira à visualiser le bon projet dans la bonne journée avant de le modifier ou effacer quand l'utilisateur le sélectionne. 
         */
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
                cbxWeekDays.Text = daysList[0];
            }
        }

        private void lstDay2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay2.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[1];
            }
        }

        private void lstDay3_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay3.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[2];
            }
        }

        private void lstDay4_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay4.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[3];
            }
        }

        private void lstDay5_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstDay5.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[4];
            }
        }

        private void lstWeekend1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstWeekend1.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[5];
            }
        }

        private void lstWeekend2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = lstWeekend2.SelectedItem as Project;

            if (selectedItem != null)
            {
                showProject(selectedItem);
                cbxWeekDays.Text = daysList[6];
            }
        }

        //méthode servant à effacer toutes les valeurs selectionnés dans la feuille de temps. Utile lorsque que
        //l'utilisiteur fait une erreur de selection pour effacer ou modifier un projet dans la feuille. 
        private void unselectAllPunchcard()
        {
            lstDay1.SelectedItems.Clear();
            lstDay2.SelectedItems.Clear();
            lstDay3.SelectedItems.Clear();
            lstDay4.SelectedItems.Clear();
            lstDay5.SelectedItems.Clear();
            lstWeekend1.SelectedItems.Clear();
            lstWeekend2.SelectedItems.Clear();
            cbxWeekDays.SelectedItem = null;
            txtProject.Clear();
            txtDuration.Clear();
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
                    if (cbxWeekDays.Text == daysList[0])
                    {
                        int index = lstDay1.SelectedIndex;

                        if (index > 0)
                        {
                            lstDay1.Items.Remove(selectedItem1);
                            projectListDay1.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                    else if (cbxWeekDays.Text == daysList[1])
                    {
                        int index = lstDay2.SelectedIndex;

                        if (index > 0)
                        {
                            lstDay2.Items.Remove(selectedItem2);
                            projectListDay2.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }



                    }
                    else if (cbxWeekDays.Text == daysList[2])
                    {
                        int index = lstDay3.SelectedIndex;

                        if (index > 0)
                        {
                            lstDay3.Items.Remove(selectedItem3);
                            projectListDay3.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                    else if (cbxWeekDays.Text == daysList[3])
                    {
                        int index = lstDay4.SelectedIndex;

                        if (index > 0)
                        {
                            lstDay4.Items.Remove(selectedItem4);
                            projectListDay4.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                    else if (cbxWeekDays.Text == daysList[4])
                    {
                        int index = lstDay5.SelectedIndex;

                        if (index > 0)
                        {
                            lstDay5.Items.Remove(selectedItem5);
                            projectListDay5.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                    else if (cbxWeekDays.Text == daysList[5])
                    {
                        int index = lstWeekend1.SelectedIndex;

                        if (index > 0)
                        {
                            lstWeekend1.Items.Remove(selectedItem6);
                            projectListWknd1.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                    else if (cbxWeekDays.Text == daysList[6])
                    {
                        int index = lstWeekend2.SelectedIndex;

                        if (index > 0)
                        {
                            lstWeekend2.Items.Remove(selectedItem7);
                            projectListWknd2.RemoveAt(index);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                            unselectAllPunchcard();
                        }


                    }
                }
                else
                {
                    MessageBox.Show("Veuillez selectionner un projet");
                    unselectAllPunchcard();
                }
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou duration non valides");
                unselectAllPunchcard();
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
                    if (cbxWeekDays.Text == daysList[0] && selectedItem1 != null)
                    {
                        int index = lstDay1.SelectedIndex;
                        selectedItem1.ProjectId = int.Parse(txtProject.Text);
                        selectedItem1.Duration = int.Parse(txtDuration.Text);
                        lstDay1.Items.Refresh();

                        projectListDay1[index].ProjectId = int.Parse(txtProject.Text);
                        projectListDay1[index].Duration = int.Parse(txtDuration.Text);

                    }
                    else if (cbxWeekDays.Text == daysList[1] && selectedItem2 != null)
                    {
                        int index = lstDay2.SelectedIndex;
                        selectedItem2.ProjectId = int.Parse(txtProject.Text);
                        selectedItem2.Duration = int.Parse(txtDuration.Text);
                        lstDay2.Items.Refresh();

                        projectListDay2[index].ProjectId = int.Parse(txtProject.Text);
                        projectListDay2[index].Duration = int.Parse(txtDuration.Text);
                    }
                    else if (cbxWeekDays.Text == daysList[2] && selectedItem3 != null)
                    {
                        int index = lstDay3.SelectedIndex;
                        selectedItem3.ProjectId = int.Parse(txtProject.Text);
                        selectedItem3.Duration = int.Parse(txtDuration.Text);
                        lstDay3.Items.Refresh();

                        projectListDay3[index].ProjectId = int.Parse(txtProject.Text);
                        projectListDay3[index].Duration = int.Parse(txtDuration.Text);
                    }
                    else if (cbxWeekDays.Text == daysList[3] && selectedItem4 != null)
                    {
                        int index = lstDay3.SelectedIndex;
                        selectedItem4.ProjectId = int.Parse(txtProject.Text);
                        selectedItem4.Duration = int.Parse(txtDuration.Text);
                        lstDay4.Items.Refresh();

                        projectListDay4[index].ProjectId = int.Parse(txtProject.Text);
                        projectListDay4[index].Duration = int.Parse(txtDuration.Text);
                    }
                    else if (cbxWeekDays.Text == daysList[4] && selectedItem5 != null)
                    {
                        int index = lstDay5.SelectedIndex;
                        selectedItem5.ProjectId = int.Parse(txtProject.Text);
                        selectedItem5.Duration = int.Parse(txtDuration.Text);
                        lstDay5.Items.Refresh();

                        projectListDay5[index].ProjectId = int.Parse(txtProject.Text);
                        projectListDay5[index].Duration = int.Parse(txtDuration.Text);
                    }
                    else if (cbxWeekDays.Text == daysList[5] && selectedItem6 != null)
                    {
                        int index = lstWeekend1.SelectedIndex;
                        selectedItem6.ProjectId = int.Parse(txtProject.Text);
                        selectedItem6.Duration = int.Parse(txtDuration.Text);
                        lstWeekend1.Items.Refresh();

                        projectListWknd1[index].ProjectId = int.Parse(txtProject.Text);
                        projectListWknd1[index].Duration = int.Parse(txtDuration.Text);


                    }
                    else if (cbxWeekDays.Text == daysList[6] && selectedItem7 != null)
                    {
                        int index = lstWeekend2.SelectedIndex;
                        selectedItem7.ProjectId = int.Parse(txtProject.Text);
                        selectedItem7.Duration = int.Parse(txtDuration.Text);
                        lstWeekend2.Items.Refresh();

                        projectListWknd2[index].ProjectId = int.Parse(txtProject.Text);
                        projectListWknd2[index].Duration = int.Parse(txtDuration.Text);
                    }
                    else
                    {
                        MessageBox.Show("Veuillez cliquer sur un projet pour le sélectionner");
                        unselectAllPunchcard();
                    }
                }
                else
                {
                    MessageBox.Show("Projet ou duration non valides");
                    unselectAllPunchcard();
                }
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou duration non valides");
                unselectAllPunchcard();
            }
        }
        private void btnSaveClick(object sender, RoutedEventArgs e)
        {
            //Création du fichier Json avec les données de la feuille de temps de l'employé
            ProcessingJsonData.createJsonFile(employee);
        }

        private void btnQuitClick(object sender, RoutedEventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.ShowDialog();
        }

    }
}
