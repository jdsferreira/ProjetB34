using System;
using System.Collections.Generic;
using System.IO;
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
using Timesheet_II.Controller;


namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Punchcard.xaml
    /// </summary>


    public partial class TimeCardUI : Window
    {
        const int NB_DAYS_WEEK = 7;
        WeekDay[] weekDays;
        Employee employee;
        ListView[] daysListView;
        List<Project>[] projectDayLists;
        List<string> daysList;
     
        public TimeCardUI(int employeeID)
        {
            employee = new Employee(employeeID);
            weekDays = new WeekDay[NB_DAYS_WEEK];
            daysListView = new ListView[NB_DAYS_WEEK];
            projectDayLists = new List<Project>[NB_DAYS_WEEK];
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

            //Attribution des listViews de chaque jour de la semaine au tableau daysListView
            daysListView[0] = lstDay1;
            daysListView[1] = lstDay2;
            daysListView[2] = lstDay3;
            daysListView[3] = lstDay4;
            daysListView[4] = lstDay5;
            daysListView[5] = lstWeekend1;
            daysListView[6] = lstWeekend2;

            //Initialisation d'une liste de projets pour chaque jour de la semaine
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                projectDayLists[i] = new List<Project>();
            }

            // On attribue un liste de projets pour chaque jour de la feuille de temps
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                weekDays[i].ProjectList = projectDayLists[i];
            }
           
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

        private void btnSaveClick(object sender, RoutedEventArgs e)
        {
            dtpSelectedDay.IsEnabled = true;
            string dateMonday = weekDays[0].DayDate.ToString("ddMMyyyy");
            string fileName = "data\\emp" + employee.EmployeeID.ToString() + "-" + dateMonday + ".json";

            // Verifier si fichier existe déja

            bool result = File.Exists(fileName);
            if (result == true)
            {
                MessageBoxResult message = MessageBox.Show("Fichier existant êtes-vous sur de vouloir le remplacer", "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (message == MessageBoxResult.Yes)
                {
                    EmployeeController.createJsonFile(employee, dateMonday);
                    clearAllData();

                }
            }
            else
            {
                //Création du fichier Json avec les données de la feuille de temps de l'employé

                EmployeeController.createJsonFile(employee, dateMonday);
                clearAllData();
            }



        }
        private void btnQuitClick(object sender, RoutedEventArgs e)
        {
            
            MessageBoxResult result = MessageBox.Show("Êtes-vous sûr(e) de vouloir quitter?", "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                Login login = new Login();
                login.ShowDialog();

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


            
            //Peuplement du combobox des jours avec les jours de la semaine
            daysList = new List<string> {"Lundi " + weekDays[0].DayDate.ToString("dd/MM/yyyy"),
                                         "Mardi " + weekDays[1].DayDate.ToString("dd/MM/yyyy"),
                                         "Mercredi " + weekDays[2].DayDate.ToString("dd/MM/yyyy"),
                                         "Jeudi " + weekDays[3].DayDate.ToString("dd/MM/yyyy"),
                                         "Vendredi " + weekDays[4].DayDate.ToString("dd/MM/yyyy"),
                                         "Samedi " + weekDays[5].DayDate.ToString("dd/MM/yyyy"),
                                         "Dimanche " + weekDays[6].DayDate.ToString("dd/MM/yyyy")};

            cbxWeekDays.ItemsSource = daysList;
           
            //Activation des boutons de gestion après avoir sélectionné une date
            btnAdd.IsEnabled = true;
            btnDelete.IsEnabled = true;
            btnModify.IsEnabled = true;
            btnQuit.IsEnabled = true;
        }


        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            // desactive date picker
            dtpSelectedDay.IsEnabled = false;
            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    for (int i = 0; i < NB_DAYS_WEEK; i++)

                    {
                        Project project = (new Project { ProjectId = int.Parse(txtProject.Text), Duration = int.Parse(txtDuration.Text) });


                        if (cbxWeekDays.Text == daysList[i])
                        {

                            if (!weekDays[i].containsProject(project.ProjectId))
                            {
                                //Affichage dans l'interface
                                daysListView[i].Items.Add(project);
                                //Ajout du projet à la journée du TimeCard de l'objet employee
                                weekDays[i].addProject(project);
                            }
                            else
                            {
                                MessageBox.Show("Ce projet existe déjà. Vous pouvez le modifier.");
                            }

                        }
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

        

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Project[] selectedProject = new Project[NB_DAYS_WEEK];
            for(int i = 0; i< NB_DAYS_WEEK; i++)
            {
                selectedProject[i] = daysListView[i].SelectedItem as Project;
            }
                    
            try
            {                
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    for (int i = 0; i < NB_DAYS_WEEK; i++)
                    {
                        if (cbxWeekDays.Text == daysList[i])
                        {
                            int index = daysListView[i].SelectedIndex;

                            if (index >= 0)
                            {
                                daysListView[i].Items.Remove(selectedProject[i]);
                                projectDayLists[i].RemoveAt(index);
                            }
                            else
                            {
                                MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                                unselectAllPunchcard();
                            }
                        }

                    }
                            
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
            Project[] selectedProject = new Project[NB_DAYS_WEEK];
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                selectedProject[i] = daysListView[i].SelectedItem as Project;
            }

            try
            {
                if ((int.Parse(txtProject.Text) > 0 && (int.Parse(txtDuration.Text)) > 0))
                {
                    for (int i = 0; i < NB_DAYS_WEEK; i++)
                    {
                        if (cbxWeekDays.Text == daysList[i] && selectedProject[i] != null)
                        {
                            int index = daysListView[i].SelectedIndex;

                            if (index >= 0)
                            {
                                selectedProject[i].ProjectId = int.Parse(txtProject.Text);
                                selectedProject[i].Duration = int.Parse(txtDuration.Text);
                                daysListView[i].Items.Refresh();

                                projectDayLists[i][index].ProjectId = int.Parse(txtProject.Text);
                                projectDayLists[i][index].Duration = int.Parse(txtDuration.Text);
                            }
                            else
                            {
                                MessageBox.Show("Veuillez selectionner un projet dans la feuille de temps");
                                unselectAllPunchcard();
                            }

                        }

                    }
  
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

        //méthode servant à effacer toutes les valeurs selectionnés dans la feuille de temps. Utile lorsque que l'utilisiteur fait une erreur de selection pour effacer ou modifier un projet dans la feuille. 
        private void unselectAllPunchcard()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                daysListView[i].SelectedItems.Clear();
            }
            cbxWeekDays.SelectedItem = null;
            txtProject.Clear();
            txtDuration.Clear();
        }

        //méthode servant à effacer la feuille de temps et les projectlists. Utile lorsque que l'utilisiteur enregistre une feuille de temps pour une semaine et qu'il décide de remplir une autre feuille de temps. 
        private void clearAllData()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                daysListView[i].Items.Clear();
                projectDayLists[i].Clear();

            }
            cbxWeekDays.SelectedItem = null;
            txtProject.Clear();
            txtDuration.Clear();
        }
    }
}
