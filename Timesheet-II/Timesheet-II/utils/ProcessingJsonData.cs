using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

using Timesheet_II.model;
using System.IO;
using System.Windows;


namespace Timesheet_II.utils
{
    public class ProcessingJsonData
    {
        /*public static JsonObject loadData(int employeeId)
        {
            string fileName = employeeId + ".json";
            string jsonFilePath = Path.Combine(Environment.CurrentDirectory, @"Data\", fileName);
            string jsonFromFile;
            JsonObject timeCardData = null;

            try
            {
                using (var reader = new StreamReader(jsonFilePath))
                {
                    jsonFromFile = reader.ReadToEnd();
                }
                timeCardData = JsonConvert.DeserializeObject<JsonObject>(jsonFromFile);

            }
            catch (FileNotFoundException e)
            {
                
                MessageBox.Show("Impossible de trouver le fichier timesheet.json : " + e.Message);

            }
            catch (ArgumentNullException e)
            {
                MessageBox.Show("Veuillez entrez un Id valide." + e.Message);

            }
            return timeCardData;

        }*/

        public static void createJsonFile(Employee employee, string dateMonday)
        {


            string fileName = "data\\emp" + employee.EmployeeID.ToString() + "-" + dateMonday + ".json";
            try
            {
                JsonSerializerOptions serializingOptions = new JsonSerializerOptions { WriteIndented = true };


                string employeeJson = JsonSerializer.Serialize<Employee>(employee, serializingOptions);

                File.WriteAllText(fileName, employeeJson);

                // MessageBox.Show(employeeJson);


                MessageBox.Show("Fichier enregistré avec succès.");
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
