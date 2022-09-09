using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text.Json;

using Timesheet_II.model;
using Timesheet_II.jsonClasses;
using System.IO;
using System.Windows;

namespace Timesheet_II.utils
{
    public class ProcessingJsonData
    {
        public static JsonObject loadData(int employeeId)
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

        }
    }
}
