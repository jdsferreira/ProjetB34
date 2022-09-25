using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using TimeSheetBD.Controller;
using TimeSheetBD.Model;

using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System.Drawing;
using Syncfusion.Pdf.Grid;


namespace TimeSheetBD.View
{
    /// <summary>
    /// Logique d'interaction pour UcTimeCard.xaml
    /// </summary>
    public partial class UcTimeCard : UserControl
    {
        private ProjectTimeEntryController projectTimeEntryController;
        private ProjectController projectController;

        const int NB_DAYS_WEEK = 7;
        DateTime[] weekDays;
        private Employee employee;
        ListView[] daysListView;
        private DateTime date; // Enlever : juste pour des tests

        public UcTimeCard()
        {
            projectTimeEntryController = new ProjectTimeEntryController();
            projectController = new ProjectController();

            weekDays = new DateTime[NB_DAYS_WEEK];
            employee = new Employee();
            daysListView = new ListView[NB_DAYS_WEEK];
            //employee.EmployeeId = Int32.Parse(txtId.Text); // Enlever, juste pour des tests
            date = new DateTime(2022, 09, 30);//Enlever, juste pour des tests

            InitializeComponent();
        }

        private void initUI(object sender, RoutedEventArgs e)
        {
            populateDaysListView();
        }

        private void handlePickDate(object sender, SelectionChangedEventArgs e)
        {
            DayOfWeek dayOfWeek;
            int offset;
            DateTime selectedDate = (DateTime)dtpSelectedDay.SelectedDate;
            dayOfWeek = selectedDate.DayOfWeek;
            foreach (DateTime day in weekDays)
            {
                if (dayOfWeek != DayOfWeek.Sunday)
                {
                    offset = (DayValue(day.DayOfWeek) + 1) - (int)dayOfWeek;
                }
                else
                {
                    offset = DayValue(day.DayOfWeek) - (NB_DAYS_WEEK - 1);
                }
                //day.DayDate = selectedDate.AddDays(offset);
            }
        }

        private void btnSaveClick(object sender, RoutedEventArgs e)
        {

        }

        private void btnInitializeClick(object sender, RoutedEventArgs e)
        {

        }

        private void btnQuitClick(object sender, RoutedEventArgs e)
        {

        }


        private void btnAddClick(object sender, RoutedEventArgs e)
        {
            //TODO AJUSTER POUR CHAQUE JOUR// CHOISIR LA DATE DS LA LISTE DE LA SEMAINE

            int projectId = Int32.Parse(txtProject.Text);
            Project project = new Project();
            project = projectController.getProject(projectId);

            ProjectTimeEntry projectTimeEntry = new ProjectTimeEntry(employee, project, Int32.Parse(txtDuration.Text), DateTime.Parse(dtpSelectedDay.Text));
            projectTimeEntryController.createProjectTimeEntry(projectTimeEntry);

            lstDay2.ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(employee.EmployeeId, date); // AJUSTER : BLOUCLE POUR CHAQUE JOUR

        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            ProjectTimeEntry selectedProjectTimeEntry = (ProjectTimeEntry)lstDay2.SelectedItem;

            if (selectedProjectTimeEntry == null)
            {
                MessageBox.Show("Vous devez sélectionner un projet à supprimer", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                try
                {
                    projectTimeEntryController.deleteProjectTimeEntry(selectedProjectTimeEntry.EntryId);

                    lstDay2.ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(employee.EmployeeId, date);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }

        }

        private void btnModify_Click(object sender, RoutedEventArgs e)
        {
            ProjectTimeEntry selectedProjectTimeEntry = (ProjectTimeEntry)lstDay2.SelectedItem;
            int entryId = selectedProjectTimeEntry.EntryId;

            if (selectedProjectTimeEntry == null)
            {
                MessageBox.Show("Vous devez sélectionner un projet à modifier", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                if (txtProject.Text == "" || txtDuration.Text == "")
                {
                    MessageBox.Show("Le Id du projet et sa duration sont obligatoires", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    ProjectTimeEntry modifiedEntry = projectTimeEntryController.getProjectTimeEntry(entryId);
                    modifiedEntry.Project.ProjectId = Int32.Parse(txtProject.Text);
                    modifiedEntry.Duration = Int32.Parse(txtDuration.Text);

                    projectTimeEntryController.updateProjectTimeEntry(modifiedEntry);

                    /*On met à jour la ListView des contacts.
                    * Cela peut être évité en implémentant INotifyPropertyChanged au niveau de la classe
                    * Contact
                    */

                    lstDay2.ItemsSource = projectTimeEntryController.getProjectListByEmployeeIdAndDate(employee.EmployeeId, date);
                }
            }

        }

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

        private void handleItemSelection(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ProjectTimeEntry projectTimeEntry = (ProjectTimeEntry)lstDay2.SelectedItem;
            txtProject.Text = projectTimeEntry.Project.ProjectId.ToString();
            txtDuration.Text = projectTimeEntry.Duration.ToString();

        }
        private int DayValue(DayOfWeek dayOfWeek)
        {
            int dayValue = 0;
            if (dayOfWeek == DayOfWeek.Monday) dayValue = 0;
            else if (dayOfWeek == DayOfWeek.Tuesday) dayValue = 1;
            else if (dayOfWeek == DayOfWeek.Wednesday) dayValue = 2;
            else if (dayOfWeek == DayOfWeek.Thursday) dayValue = 3;
            else if (dayOfWeek == DayOfWeek.Friday) dayValue = 4;
            else if (dayOfWeek == DayOfWeek.Saturday) dayValue = 5;
            else if (dayOfWeek == DayOfWeek.Sunday) dayValue = 6;

            return dayValue;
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
                //Ajouter une page au document
                PdfPage page = document.Pages.Add();

                //Créer le côté graphique PDF de la page
                PdfGraphics graphics = page.Graphics;

                //Setter la police et taille
                PdfFont font = new PdfStandardFont(PdfFontFamily.TimesRoman, 20);

                //Ajouter du texte
                graphics.DrawString("Info sur la feuille de temps de l'employé no." + txtId.Text, font, PdfBrushes.Black, new PointF(0, 0));

                //Créer le Grid pour le PDF.
                PdfGrid pdfGrid = new PdfGrid();

                // Affectation
                pdfGrid.DataSource = projectTimeEntryController.getProjectListByEmployeeId(employee.EmployeeId);

                // Afficher les résultats sur la page 
                pdfGrid.Draw(page, new PointF(0, 50));

                //Sauvegarder le document
                document.Save("Timecard_exporte.pdf");

                // Afficher le message : PDF exporté
                MessageBox.Show("PDF exporté ici TimeSheetBD -> bin -> Debug -> net6.0-windows", "PDF exporté", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
