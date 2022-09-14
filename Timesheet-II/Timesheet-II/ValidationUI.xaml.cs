using System;
using System.Windows;
using Timesheet_II.Controller;
using Timesheet_II.model;
using System.IO;
using Microsoft.Win32;
using System.Windows.Controls;
using Timesheet_II.utils;
using System.Collections.Generic;
using System.Collections.ObjectModel;

//using ICSharpCode.AvalonEdit.Utils;

namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour ValidationUI.xaml
    /// </summary>
    public partial class ValidationUI : Window
    {
        Employee employee;
        /* 
         *  L'attribut daysListView est un tableau d'objet ListView qui servira à faciliter la gestion
         *  de l'affichage des listes des projets pour chaque jour de la semaine
         */
        ListView[] daysListView;
        public ValidationUI()
        {
            InitializeComponent();
            daysListView = new ListView[7];
        }

        private void btnLoadTimecard_Click(object sender, RoutedEventArgs ex)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Sélectionner une carte de temps";
            openFileDialog.Filter = "Fichiers JSON (*.json)|*.json";
            openFileDialog.InitialDirectory = @"Data\";
            
            if (openFileDialog.ShowDialog() == false)
            {
                MessageBox.Show("Aucune feuille de temps n'a été sélectionné", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string fileName = openFileDialog.FileName;
            string jsonData = EmployeeController.loadJsonData(fileName);

            if (string.IsNullOrEmpty(jsonData))
            {
                MessageBox.Show("Un problème est survenue lors du chargement de la feuille de temps",
                                "Erreur!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            employee = EmployeeController.jsonToEmployee(jsonData);
            if(employee == null)
            {
                MessageBox.Show("Un problème est survenue lors du chargement de la feuille de temps",
                                "Erreur!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            txbResults.Text = string.Empty;
            /*
            *  Mise à jour des listes des projets des jours de la semaine. La mise à jour
            *  doit se faire avec une collection de type ObservableCollection afin de mettre
            *  à jour la liste avec les bonnes données lors du chargement d'une nouvelle 
            *  feuille de temps
            */
            for (int i = 0; i < daysListView.Length; i++)
            {
                ObservableCollection<Project> sourceCollection = new ObservableCollection<Project>(employee.TimeCard.DaysOfWeek[i].ProjectList);
                daysListView[i].ItemsSource = sourceCollection;
            }
            txtId.Text = employee.EmployeeID.ToString();
            // Le bouton de validation de la carte s'active
            btnValidate.IsEnabled = true;  
            
        }

        private void btnQuitterClic(object sender, RoutedEventArgs e)
        {
            this.Close();
            new Login().ShowDialog();
        }

        private void handleClosingWindow(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }


        private void handleWindowLoaded(object sender, RoutedEventArgs e)
        {
            daysListView[0] = lstDay1;
            daysListView[1] = lstDay2;
            daysListView[2] = lstDay3;
            daysListView[3] = lstDay4;
            daysListView[4] = lstDay5;
            daysListView[5] = lstWeekend1;
            daysListView[6] = lstWeekend2;
            btnValidate.IsEnabled = false;
            txbResults.Text = string.Empty;
        }

        /*
         *  On appelle les méthode de validation de la classe RulesValidation afin de lancer
         *  une série de validatation sur la feuille de temps 
         */
        private void btnValidateClick(object sender, RoutedEventArgs e)
        {
            Message messages = new Message();
            string result = EmployeeController.validateTimeCard(employee, messages);
            if (!string.IsNullOrEmpty(result))
            {
                txbResults.Text = result;
            }
            else
            {
                txbResults.Text = "La feuille de temps est valide";
            }
        }

        private void btnQuitClic(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
