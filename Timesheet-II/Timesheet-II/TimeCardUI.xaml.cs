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

            txtId.Text = employee.EmployeeID.ToString();

            disableControlButtons();
            initDaysOfWeek();
            populateDaysListView();
            initProjectDayLists();
            assignProjectDayLists();
        }

        private void disableControlButtons()
        {
            btnAdd.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnModify.IsEnabled = false;
            btnSave.IsEnabled = false;
        }

        //Initialise l'attribut "day" pour chaque objet "WeekDay" du tableau "daysOfWeek[]"
        private void initDaysOfWeek()
        {
            for (int i = 0; i < weekDays.Length; i++)
            {
                weekDays[i] = new WeekDay((WeekDay.Day)i);
            }
        }

        //Attribue une listView pour chaque jour de la semaine au tableau daysListView
        private void populateDaysListView()
        {
            daysListView[0] = lstDay1;
            daysListView[1] = lstDay2;
            daysListView[2] = lstDay3;
            daysListView[3] = lstDay4;
            daysListView[4] = lstDay5;
            daysListView[5] = lstWeekend1;
            daysListView[6] = lstWeekend2;
        }

        //Initialise une liste de projets pour chaque jour de la semaine
        private void initProjectDayLists()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                projectDayLists[i] = new List<Project>();
            }
        }

        //Attribue un liste de projets pour chaque jour de la feuille de temps
        private void assignProjectDayLists()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                weekDays[i].ProjectList = projectDayLists[i];
            }
        }

        //Sauvegarde les entrées de la feuille de temps dans un fichier .json
        private void btnSaveClick(object sender, RoutedEventArgs e)
        {
            string dateMonday = weekDays[0].DayDate.ToString("ddMMyyyy");
            string fileName = "data\\emp" + employee.EmployeeID.ToString() + "-" + dateMonday + ".json";

            bool fileExist = File.Exists(fileName);
            if (fileExist)
            {
                MessageBoxResult message = MessageBox.Show(
                                            "Cette feuille de temps existe déjà. Voulez-vous la remplacer?",
                                            "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (message == MessageBoxResult.No)
                {
                    return;
                }
            }
            dtpSelectedDay.IsEnabled = true;
            EmployeeController.createJsonFile(employee, dateMonday);
            clearAllData();
        }

        private void btnInitializeClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult message = MessageBox.Show(
                                            "Toutes données non enregistré sera perdue. Voulez-vous continuer?",
                                            "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (message == MessageBoxResult.Yes)
            {
                dtpSelectedDay.IsEnabled = true;
                clearAllData();
            }
        }

        private void btnQuitClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                                        "Voulez-vous vraiment quitter?",
                                        "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                Login login = new Login();
                login.ShowDialog();
            }
        }

        /*
         *  Cette méthode récupère le jour de la semaine correspondant à la date sélectionné dans le datePicker.
         *  Calcul le décalage par défaut si le jour sélectionné est un dimanche.
         *  Appelle les fonctions pour relier les dates aux jours et populer le comboBox. 
         */
        private void handlePickDate(object sender, SelectionChangedEventArgs e)
        {
            DayOfWeek dayOfWeek;
            int offset;
            DateTime selectedDate = (DateTime)dtpSelectedDay.SelectedDate;
            dayOfWeek = selectedDate.DayOfWeek;

            //Calcul du décalage entre le jour courant et un élément du tableau daysOfWeek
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

            linkListviewToDaysOfWeek();
            daysList = populatCbxWeekDays();
            cbxWeekDays.ItemsSource = daysList;
            enableControlButtons();
        }

        //Liaison entre la listeview et le tableau daysOfWeek
        private void linkListviewToDaysOfWeek()
        {
            txbStart.Text = "Semaine du " + weekDays[0].DayDate.ToString("dddd dd MMMM yyyy");
            txbEnd.Text = " au " + weekDays[6].DayDate.ToString("dddd dd MMMM yyyy");
        } 


        //Peuple le combobox des jours avec les journées de la semaine
        private List<string> populatCbxWeekDays()
        {
            daysList = new List<string> {"Lundi " + weekDays[0].DayDate.ToString("dd/MM/yyyy"),
                                             "Mardi " + weekDays[1].DayDate.ToString("dd/MM/yyyy"),
                                             "Mercredi " + weekDays[2].DayDate.ToString("dd/MM/yyyy"),
                                             "Jeudi " + weekDays[3].DayDate.ToString("dd/MM/yyyy"),
                                             "Vendredi " + weekDays[4].DayDate.ToString("dd/MM/yyyy"),
                                             "Samedi " + weekDays[5].DayDate.ToString("dd/MM/yyyy"),
                                             "Dimanche " + weekDays[6].DayDate.ToString("dd/MM/yyyy")};
            return daysList;
        }

        //Activate les boutons de gestion
        private void enableControlButtons()
        {
            btnAdd.IsEnabled = true;
            btnDelete.IsEnabled = true;
            btnModify.IsEnabled = true;
            btnSave.IsEnabled = true;
        }

        //Ajoute un projet et une durée à la feuille de temps
        private void btnAddClick(object sender, RoutedEventArgs e)
        {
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
                                //Affiche dans l'interface
                                daysListView[i].Items.Add(project);
                                //Ajoute le projet à la journée du TimeCard de l'objet employee
                                weekDays[i].addProject(project);
                            }
                            else
                            {
                                MessageBox.Show("Ce projet existe déjà. Vous pouvez utilisez l'option modifier.");
                            }
                        }
                    }
                }
                /*
                else
                {
                    MessageBox.Show("Projet ou durée invalide");
                    clearSelectedProject();
                }
                */
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou durée invalide");
                clearSelectedProject();
            }

        }

        //Supprime un projet de la feuille de temps
        private void btnDelete_Click(object sender, RoutedEventArgs e)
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
                                clearSelectedProject();
                            }
                        }

                    }

                }

            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou duration non valides");
                clearSelectedProject();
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
                                clearSelectedProject();
                            }

                        }

                    }

                }

            }
            catch (System.FormatException)
            {
                MessageBox.Show("Projet ou duration non valides");
                clearSelectedProject();
            }
        }

        /*
         *  Groupe de méthodes qui affiche la journée et les projets selectionnées sur les listes de la feuille de temps de l'employé. 
         *  Sert à visualiser le projet dans la journée quand l'utilisateur le sélectionne. 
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

        /*
         *  Cette méthode sert à effacer toutes les valeurs selectionnés dans la feuille de temps. 
         *  Utile si l'utilisiteur fait une erreur de selection pour supprimer ou modifier un projet dans la feuille. 
         */
        private void clearSelectedProject()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                daysListView[i].SelectedItems.Clear();
            }
            clearEntries();
        }

        /*
         * Cette méthode sert à effacer la feuille de temps et les projectlists. Utile quand l'utilisiteur enregistre
         * une feuille de temps pour une semaine et qu'il décide de remplir une autre feuille de temps. 
        */ 
        private void clearAllData()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                daysListView[i].Items.Clear();
                projectDayLists[i].Clear();

            }
            clearEntries();
        }

        private void clearEntries()
        {
            cbxWeekDays.SelectedItem = null;
            txtProject.Clear();
            txtDuration.Clear();
        }

    }
}
