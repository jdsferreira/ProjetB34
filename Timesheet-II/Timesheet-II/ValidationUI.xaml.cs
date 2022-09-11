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
using System.Text.Json;
using Newtonsoft.Json;
using System.Text.Json;

using Timesheet_II.model;
using Timesheet_II.jsonClasses;
using Timesheet_II.utils;
using System.IO;

//using ICSharpCode.AvalonEdit.Utils;

namespace Timesheet_II
{
    /// <summary>
    /// Logique d'interaction pour Validation.xaml
    /// </summary>
    public partial class ValidationUI : Window
    {
        public ValidationUI()
        {
            InitializeComponent();

        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            int employeeId;
            JsonObject timeCardData;
            if (txtId.Text != null)
            {
                try
                {
                    employeeId = int.Parse(txtId.Text);
                    timeCardData = ProcessingJsonData.loadData(employeeId);
                    MessageBox.Show("Id de l'employé : " + timeCardData.NumeroEmploye);
                    MessageBox.Show("Projet 1 id : " + timeCardData.Jour1[0].Projet);
                    MessageBox.Show("Projet 3 duration : " + timeCardData.Jour1[2].Minutes);
                    MessageBox.Show("Type du Projet 1 id : " + timeCardData.Jour1[0].Projet.GetType());

                    lstDay1.Items.Clear();
                    lstDay2.Items.Clear();
                    lstDay3.Items.Clear();
                    lstDay4.Items.Clear();
                    lstDay5.Items.Clear();
                    lstWeekend1.Items.Clear();
                    lstWeekend2.Items.Clear();

                    for (int i = 0; i < timeCardData.Jour1.Count; i++)
                    {
                        lstDay1.Items.Add(new Project { ProjectId = timeCardData.Jour1[i].Projet, Duration = timeCardData.Jour1[i].Minutes });
                    }
                    for (int i = 0; i < timeCardData.Jour2.Count; i++)
                    {
                        lstDay2.Items.Add(new Project { ProjectId = timeCardData.Jour2[i].Projet, Duration = timeCardData.Jour2[i].Minutes });
                    }
                    for (int i = 0; i < timeCardData.Jour3.Count; i++)
                    {
                        lstDay3.Items.Add(new Project { ProjectId = timeCardData.Jour3[i].Projet, Duration = timeCardData.Jour3[i].Minutes });
                    }
                    for (int i = 0; i < timeCardData.Jour4.Count; i++)
                    {
                        lstDay4.Items.Add(new Project { ProjectId = timeCardData.Jour4[i].Projet, Duration = timeCardData.Jour4[i].Minutes });
                    }
                    for (int i = 0; i < timeCardData.Weekend1.Count; i++)
                    {
                        lstWeekend1.Items.Add(new Project { ProjectId = timeCardData.Weekend1[i].Projet, Duration = timeCardData.Weekend1[i].Minutes });
                    }
                    for (int i = 0; i < timeCardData.Weekend2.Count; i++)
                    {
                        lstWeekend2.Items.Add(new Project { ProjectId = timeCardData.Weekend2[i].Projet, Duration = timeCardData.Weekend2[i].Minutes });
                    }



                }
                catch (FileNotFoundException ex)
                {
                    MessageBox.Show("Impossible de trouver le fichier timesheet.json : " + ex.Message);
                    txtId.Clear();//TODO DÉCOUVRIR COMMENT ÉVITER L'EXCEPTION D'ARRETER L'APPLICATION
                   
                }

                
            }
                

        }

    }
}
