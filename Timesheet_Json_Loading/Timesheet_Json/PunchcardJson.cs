using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;      /// Attention! pour rouler le prog. il est necessaire d'installer System.Text.Json   

namespace Timesheet_Json
{
    
    //---Model--//
    public class Employee
    {
        public int employeeID { get; set; }

    }// Fin class Employee

    public class Project
    {
        public int projectId { get; set; }
        public int duration { get; set; }

    }//Fin class Project

    //--Fin du model & Chargement du fichier Json--//

    public class ChargementJson
    {
        public int employeeID { get; set; }        
        public List<Project>? JOUR1 { get; set; }
        public List<Project>? JOUR2 { get; set; }
        public List<Project>? JOUR3 { get; set; }
        public List<Project>? JOUR4 { get; set; }
        public List<Project>? JOUR5 { get; set; }
        public List<Project>? weekend1 { get; set; }
        public List<Project>? weekend2 { get; set; }
    }


    public partial class PunchcardJson // Debut du program
    {
       
        public static void Main()
        {
            //private void buttonWriteJson_Click(object sender, EventArgs e)
            //{

                var chargementJson = new ChargementJson
                {
                    employeeID = 2,
                    JOUR1= new List<Project>
                    {                    
                        new Project
                        {
                            projectId = 1,   /// lien vers btnQuit_Click ici (car j'ai hardcodé)
                            duration = 500  ///  lien vers btnQuit_Click ici
                        },
                        new Project
                        {
                            projectId = 10,
                            duration = 900
                        }
                    },
                     JOUR2 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,    /// lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    },
                    JOUR3 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,   ///  lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    },
                    JOUR4 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,   ///  lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    },
                    JOUR5 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,   ///  lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    },
                    weekend1 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,   ///  lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    },
                    weekend2 = new List<Project>
                    {
                        new Project
                        {
                            projectId = 1,   ///  lien vers btnQuit_Click ici
                            duration = 500   ///  lien vers btnQuit_Click ici
                        },
                    }

                };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string fileName = "ChargementJson.json"; //Attention le fichier généré se loge quelque part dans le dossier du projet
            string jsonString = JsonSerializer.Serialize(chargementJson, options);

            File.WriteAllText(fileName, jsonString);

            Console.WriteLine(File.ReadAllText(fileName));            


        }//Fin du Main

             
    }//Fin PunchcardJson (Ma class)// Mon program
   


}// namespace Timesheet_Json



