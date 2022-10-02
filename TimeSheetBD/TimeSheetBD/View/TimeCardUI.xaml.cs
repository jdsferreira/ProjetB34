using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using TimeSheetBD.Controller;
using TimeSheetBD.Model;
using TimeSheetBD.Utils;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System.Drawing;
using Syncfusion.Pdf.Grid;
using System.IO;

namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour TimeCardUI.xaml
    /// </summary>
    public partial class TimeCardUI : Window
    {

        private ProjectTimeEntryController projectTimeEntryController;
        private ProjectController projectController;

        /**
         * Les 3 structures suivantes travaillent ensemble, parce que les controles (add, modify et delete) se feront toujours sur une date ( weekDates), sur une journée de la semaine sélectionnée (daysList) et sera affichée sur une listView (daysListView). Les trois structures ont une taille de 7( NB_DAYS_WEEK) et seront appelées dans une boucle allant de l'indice [0] à [6].
         */
        const int NB_DAYS_WEEK = 7;
        String[] daysList; //Tableau pour peupler le combobox de choix du jour de la semaine
        DateTime[] weekDates; //Tableau des dates de la semaine de lundi à dimanche
        ListView[] daysListView; //Tableau des listViews (lundi à dimanche) 

        List<Project> availableProjects;//Liste des projets disponibles

        private Employee connectedEmployee;

        ProjectTimeEntry selectedProjectTimeEntry;

        public TimeCardUI(Employee connectedEmployee)
        {
            projectTimeEntryController = new ProjectTimeEntryController();
            projectController = new ProjectController();

            daysList = new String[NB_DAYS_WEEK];
            weekDates = new DateTime[NB_DAYS_WEEK];
            daysListView = new ListView[NB_DAYS_WEEK];

            availableProjects = new List<Project>();

            this.connectedEmployee = connectedEmployee;

            selectedProjectTimeEntry = new ProjectTimeEntry();

            InitializeComponent();
        }

        /**
         * Lors du chargement de l'interface,  on identifie l'employé en haut de la page, on désabilite les boutons de contrôle avant qu'une date soit sélectionnée et on instancie le tableau des listViews
        */
        private void WindowLoaded(object sender, RoutedEventArgs e)
        {

            txtId.Text = connectedEmployee.EmployeeId.ToString();
            disableControlButtons();
            populateDaysListView();

        }
        /**
         * Le principale controle de l'interface. Avant de choisir une date les controles qui donnent l'accès à la base de données sont bloqués. Lorsque l'utilisateur choisie une date, les tables de dates et des jours de la semaine sont çalculés et chargés pour la semaine choisie, ainsi que les projets disponibles. Les boutons de controle sont débloqués et si la base de données possède déjà des entrées pour l'employée dans cette semaine, ils seront affichés dans les listViews de la feuille de temps. 
        */
        private void handlePickDate(object sender, SelectionChangedEventArgs e)
        {


            DateTime selectedDate = (DateTime)dtpSelectedDay.SelectedDate;

            DateUtils.populateWeekDates(selectedDate, weekDates);
            DateUtils.linkListviewToDaysOfWeek(weekDates, txbStart, txbEnd);

            daysList = DateUtils.populatCbxWeekDays(weekDates);
            availableProjects = projectController.getProjectList();

            cbxWeekDays.ItemsSource = daysList;
            cbxProject.ItemsSource = projectController.getStringProjectList();

            enableControlButtons();

            //Affichage des projects déjà entrées pour la semaine, s'il y en a.
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            { daysListView[i].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[i]); }

        }

        /**
         * Méthode servant à effacer toutes les entrées de l'employée pour la semaine en cours. Cela efface l'affichage et AUSSI les entrées pour cette semaine dans la base de données. Il faut confirmer vouloir les effacer. 
        */
        private void btnInitializeClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult message = MessageBox.Show(
                                            "Toute donnée non enregistré sera perdue. Voulez-vous continuer?",
                                            "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (message == MessageBoxResult.Yes)
            {
                dtpSelectedDay.IsEnabled = true;
                clearAllData();
            }
        }

        /**
         * Méthode pour quitter l'interface
        */
        private void btnQuitClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                                        "Voulez-vous vraiment quitter?",
                                        "Attention", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                LoginUI login = new LoginUI();
                login.ShowDialog();
            }
        }


        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            //Lors qu'on utilise un des boutons de controle, on bloque le calendrier, cela empechera d'entrer des dates de deux semaines différentes sur la même feuille de temps.
            if (dtpSelectedDay.IsEnabled)
            {
                dtpSelectedDay.IsEnabled = false;
            }

            try
            {
                if ((cbxWeekDays.SelectedItem != null) && (cbxProject.SelectedItem != null) && (int.Parse(txtDuration.Text)) > 0)
                {// Les procédures sont valides pour chaque jour choisi dans cbxWeekDays
                    for (int indexDay = 0; indexDay < NB_DAYS_WEEK; indexDay++)
                    {//Un objet Project est créé à partir de la liste de projets, qui a le même index du comboBox des projets cbxProjet
                        Project project = new Project();
                        int projectIndex = cbxProject.SelectedIndex;

                        project = availableProjects[projectIndex];

                        if (cbxWeekDays.Text == daysList[indexDay])
                        {
                            //On vérifie si l'entrée existe déjà pour l'employee pour la date, si non, elle peut être ajoutée
                            if (projectTimeEntryController.ContainsProjectTimeEntry(project.ProjectId, connectedEmployee.EmployeeId, weekDates[indexDay]))
                            {
                                MessageBox.Show("Ce projet existe déjà. Vous pouvez utilisez l'option modifier.");
                            }
                            else
                            {
                                ProjectTimeEntry projectTimeEntry = new ProjectTimeEntry(connectedEmployee, project, weekDates[0], weekDates[6], weekDates[indexDay], Int32.Parse(txtDuration.Text));
                                projectTimeEntryController.createProjectTimeEntry(projectTimeEntry);
                            }

                            //On affiche les projets ajoutés (ainsi que les existants) dans  la listView de la journée 
                            daysListView[indexDay].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[indexDay]);

                        }
                    }
                }

            }
            catch (System.FormatException)
            {
                MessageBox.Show("Veuillez choisir la journée, le projet et entrer une duration valide");
            }


        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            //Lors qu'on utilise un des boutons de controle, on bloque le calendrier, cela empechera d'entrer des dates de deux semaines différentes sur la même feuille de temps.
            if (dtpSelectedDay.IsEnabled)
            {
                dtpSelectedDay.IsEnabled = false;
            }

            if (selectedProjectTimeEntry == null)
            {
                MessageBox.Show("Vous devez sélectionner un projet à supprimer", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {   //Une fois qu'on a l'entrée sélectionnée, on peut la supprimer.
                try
                {
                    projectTimeEntryController.deleteProjectTimeEntry(selectedProjectTimeEntry.EntryId);

                    //Mise à jour de l'affichage des listViews.
                    for (int i = 0; i < NB_DAYS_WEEK; i++)
                    {
                        daysListView[i].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[i]);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }


            }

        }



        private void btnModify_Click(object sender, RoutedEventArgs e)
        {
            //Lors qu'on utilise un des boutons de controle, on bloque le calendrier, cela empechera d'entrer des dates de deux semaines différentes sur la même feuille de temps.
            if (dtpSelectedDay.IsEnabled)
            {
                dtpSelectedDay.IsEnabled = false;
            }


            if (selectedProjectTimeEntry == null)
            {
                MessageBox.Show("Vous devez sélectionner un projet à modifier", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                int entryId = selectedProjectTimeEntry.EntryId;

                if (cbxProject.SelectedItem == null || txtDuration.Text == "")
                {
                    MessageBox.Show("Le Id du projet et sa duration sont obligatoires", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    ProjectTimeEntry modifiedEntry = new ProjectTimeEntry();
                    modifiedEntry = projectTimeEntryController.getProjectTimeEntry(entryId);

                    int projectIndex = cbxProject.SelectedIndex;

                    modifiedEntry.Employee.EmployeeId = selectedProjectTimeEntry.Employee.EmployeeId;
                    modifiedEntry.Project.ProjectId = availableProjects[projectIndex].ProjectId;
                    modifiedEntry.StartDate = selectedProjectTimeEntry.StartDate;
                    modifiedEntry.EndDate = selectedProjectTimeEntry.EndDate;
                    modifiedEntry.Date = selectedProjectTimeEntry.Date;
                    modifiedEntry.Duration = Int32.Parse(txtDuration.Text);


                    if (projectTimeEntryController.ContainsProjectTimeEntry(modifiedEntry.Project.ProjectId, connectedEmployee.EmployeeId, modifiedEntry.Date) && modifiedEntry.Project.ProjectId != selectedProjectTimeEntry.Project.ProjectId)
                    {
                        MessageBox.Show("Ce projet existe déjà. Vous pouvez utilisez l'option modifier.");
                    }
                    else
                    {
                        projectTimeEntryController.updateProjectTimeEntry(modifiedEntry);
                    }

                    for (int i = 0; i < NB_DAYS_WEEK; i++)
                    {
                        daysListView[i].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[i]);
                    }

                }
            }
        }


        private void handleItemSelection(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

            bool foundSelectedItem = false;
            int indexDay = 0;
            int indexProject = 0;
            while (!foundSelectedItem)
            {
                if (daysListView[indexDay].SelectedItem != null)
                {
                    selectedProjectTimeEntry = (ProjectTimeEntry)daysListView[indexDay].SelectedItem;
                    indexProject = projectController.getProjectIndex(availableProjects, selectedProjectTimeEntry.Project.ProjectId);

                    cbxWeekDays.SelectedIndex = indexDay;
                    cbxProject.SelectedIndex = indexProject;
                    txtDuration.Text = selectedProjectTimeEntry.Duration.ToString();
                    foundSelectedItem = true;
                }
                else
                {
                    indexDay++;
                }

            }

        }

        /**
         * La méthode crée une liste avec les 7 listViews de l'interface. Facilite les controles d'ajout, modification, visualisation et suppression des projets dans la feuille de temps, en utilisant une simple boucle pour la liste, au lieu de répéter la même fonction pour chaque listView. 
         * */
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

        //Active les boutons de gestion
        private void enableControlButtons()
        {
            btnAdd.IsEnabled = true;
            btnDelete.IsEnabled = true;
            btnModify.IsEnabled = true;
        }
        //Desactive les boutons de gestion
        private void disableControlButtons()
        {
            btnAdd.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnModify.IsEnabled = false;

        }

        private void clearAllData()
        {
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                projectTimeEntryController.deleteAllbyEmployeeDate(connectedEmployee.EmployeeId, weekDates[i]);
                daysListView[i].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[i]);
            }
            for (int i = 0; i < NB_DAYS_WEEK; i++)
            {
                daysListView[i].ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(connectedEmployee.EmployeeId, weekDates[i]);
            }
            clearEntries();
        }

        private void clearEntries()
        {
            dtpSelectedDay.SelectedDate = null;
            cbxWeekDays.SelectedItem = null;
            cbxProject.SelectedItem = null;
            txtDuration.Clear();
        }

        private void btnExportPdfClick(object sender, RoutedEventArgs e)
        {
            ProjectTimeEntryController fromControllers = new ProjectTimeEntryController();
            List<ProjectTimeEntry> listProjectTimeEntries = fromControllers.getProjectTimeEntryList();
            List<ProjectTimeEntry> liste;

            Employee employee = new Employee();
            employee.EmployeeId = Int32.Parse(txtId.Text);

            Project project = new Project();

            using (PdfDocument document = new PdfDocument())
            {
                PdfPage page = document.Pages.Add();

                PdfGraphics graphics = page.Graphics;

                PdfFont font = new PdfStandardFont(PdfFontFamily.TimesRoman, 20);

                graphics.DrawString("Info sur la feuille de temps de l'employé no." + txtId.Text, font, PdfBrushes.Black, new PointF(0, 0));

                PdfGrid pdfGrid = new PdfGrid();

                pdfGrid.DataSource = projectTimeEntryController.getProjectListByEmployeeId(connectedEmployee.EmployeeId);

                pdfGrid.Draw(page, new PointF(0, 50));
                DirectoryInfo cible = null;
                if (!Directory.Exists("pdf"))
                {
                    try
                    {
                        cible = Directory.CreateDirectory("pdf");
                        
                    }catch(Exception ex){
                        MessageBox.Show("Impossible de créer le répertoire pdf" + ex.Message,
                            "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                try
                {
                    document.Save(cible.FullName + @"\Timecard_exporte" + connectedEmployee.EmployeeId + ".pdf");
                    MessageBox.Show("PDF exporté avec succès", "Informations", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Impossible d'écrire dans le répertoire pdf" + ex.Message,
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }


            }
        }
    }
}