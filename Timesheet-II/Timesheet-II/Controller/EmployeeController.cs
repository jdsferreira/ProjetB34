using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using Timesheet_II.model;
using Timesheet_II.utils;

namespace Timesheet_II.Controller
{
    public class EmployeeController
    {
        private Employee employee;

        /*
         * Cette méthode renvoie un objet Employee correspondant aux données JSON de la chaine
         * reçue en paramètres.
         * Elle renvoie null en cas de problème (chaine JSON vide, malformée, etc.)
         */

        public static Employee jsonToEmployee(string jsonString)
        {
            Employee employee = null;

            try
            {
                /*
                 * Désérialiser depuis la chaine Json vers l'objet Employee
                 */
                employee = JsonSerializer.Deserialize<Employee>(jsonString);
            }
            catch (JsonException e)
            {
                MessageBox.Show("Erreur au niveau de la chaine JSON : " + e.Message);
            }
            return employee;
        }

        public static void employeeToJson(Employee employee)
        {
            /*
             * Sérialiser l'employé vers une chaine JSON et écrire cette chaine dans un fichier 
               <employeeID>.json dans le répertoire data (devrait s'appeler timecards_dir
             */

        }

        /*
         * Cette méthode retourne, sous forme d'une chaine de caractères, le contenu d'un fichier 
         * dont le nom (avec le chemin d'accès) lui a été passé en paramèrte.
         * Le fichier en question représente les données JSON de la carte de temps à valider
         * La méthode renvoie une chaine vide si un problème survient lors de la lecture du fichier
         */
        public static string loadJsonData(string fileName)
        {
            string jsonData = "";
            try
            {
                StreamReader fichier = new StreamReader(fileName);
                jsonData = fichier.ReadToEnd();
            }
            catch (FileNotFoundException e)
            {
                MessageBox.Show("Fichier introuvable : " + fileName);
            }
            catch (IOException e)
            {
                MessageBox.Show("Impossible d'ouvrir ou de lire le fichier  " + fileName + 
                                "\nDétais de l'erreur : " + e.Message);
            }
            return jsonData;
        }

        public static string validateTimeCard(Employee employee, Message messages)
        {
            RulesValidation.verifyMinWorkHoursPerWeek(employee, messages);
            RulesValidation.verifyMaxWorkHoursPerWeek(employee, messages);
            RulesValidation.verifyMaxRemoteHoursPerWeekAdmin(employee, messages);
            RulesValidation.verifyMinimumWorkedHourPerBusinessDay(employee, messages);
            RulesValidation.verifyMaxTimePerDay(employee, messages);
            RulesValidation.verifySickLeave(employee, messages);
            RulesValidation.verifyHoliday(employee, messages);
            return messages.ToString();

        }

        public static void createJsonFile(Employee employee, string dateMonday)
        {


            string fileName = "data\\emp" + employee.EmployeeID.ToString() + "-" + dateMonday + ".json";
            try
            {
                JsonSerializerOptions serializingOptions = new JsonSerializerOptions { WriteIndented = true };

                string employeeJson = JsonSerializer.Serialize<Employee>(employee, serializingOptions);

                File.WriteAllText(fileName, employeeJson);

                MessageBox.Show("Feuille de temps enregistrée avec succès.");
            }
            catch (FileNotFoundException e)
            {
                MessageBox.Show("Fichier introuvable : " + fileName);
            }
            catch (IOException e)
            {
                MessageBox.Show("Une erreur est survenue : " + e.Message);
            }
            catch (JsonException e)
            {
                MessageBox.Show("Erreur JSON : " + e.Message);
            }
            catch (Exception e)
            {
                MessageBox.Show("Erreur  : " + e.Message);

                MessageBox.Show("Source  : " + e.StackTrace);
            }


        }
    }
}
