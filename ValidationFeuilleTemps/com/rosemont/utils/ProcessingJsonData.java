package com.rosemont.utils;
import java.io.FileReader;
import java.io.FileNotFoundException;
import java.io.IOException;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;
import org.json.simple.parser.ParseException;
import com.rosemont.model.*;

import com.rosemont.model.DayOfWeek;

import org.json.simple.JSONObject;
import static com.rosemont.model.DayOfWeek.Day;
import java.util.HashSet;
import java.util.Map;

public class ProcessingJsonData
{
    public static JSONObject loadData(String fileName)
    {
        FileReader fileReader = null;
        JSONParser jsonParser = new JSONParser();
        JSONObject timeCardData = null;
        try {
            fileReader = new FileReader(fileName);
            timeCardData = (JSONObject) jsonParser.parse(fileReader);
        } catch (FileNotFoundException e) {
            System.out.println("Impossible de trouver le fichier timesheet.json : " + e.getMessage());
        } catch (IOException e)
        {
            System.out.println("Une erreur est survenue lors de l'ouverture du fichier timesheet.json : "
                    + e.getMessage());
        } catch (ParseException e)
        {
            System.out.println("Le format du fichier timesheet.json est invailde " + e.getMessage());
        }
        return timeCardData;
    }

    /*
     * Cette méthode revoie le numéro de l'employé propriétaire de la feuille de temps
     * @param timeCardData : objet JSON représentant les données de la carte de temps
     * @return : numéro de l'employé propriétaire de la carte de temps
     */
    public static int getEmployeeIdFromJsonData(JSONObject timeCardData)
    {

        /*
         * Pour une raison qui m'échappe, une exception de type ClassCastException est levée
         * si on cast directement vers Integer. C'est ce qui justifie le cast vers Long
         */
        return ((Long)timeCardData.get("numero employe")).intValue();
    }

    /*
     * Cette méthode revoie les données associées aux jours de la semaines de travail
     * @param timeCardData : objet JSON représentant les données de la carte de temps
     * @return : tableau d'objet JSONArray, représentant les données associées aux jours de la
     * semaine de travail pour l'employé courant.
     * NB : les données JSON associé à un jour de semaine sont représentées dans le fichier sous
     * forme d'un tableau. Il s'agit donc d'un objet JSONArray
     */
    public static JSONArray[] getDaysFromJsonData(JSONObject timeCardData){
        /*
        * Tableau de 7 objet de type JSONArray, dont les éléments contiennent les entrées liées
        * au temps de travail de l'employé sur les projets durant la journée en question
         */
        String[] dayStrings = Util.stringsFromDays();
        JSONArray[] daysData = new JSONArray[7];
        int i = 0; //Réinitialisation afin de le réutiliser pour indexer le tableau daysData

        for(String dayString : dayStrings)
        {
            JSONArray dayJsonObject = (JSONArray)timeCardData.get(dayString);
            daysData[i] = dayJsonObject;
            i++;
        }
        return daysData;
    }

    public static DayOfWeek[] getDaysOfWeek(JSONArray[] daysJsonData){
        DayOfWeek[] days = new DayOfWeek[daysJsonData.length];
        for(int i = 0; i < daysJsonData.length; i++)
        {
            DayOfWeek day = new DayOfWeek();
            //On récupère la constante de l'énumération Day correspond à l'index i
            day.setDay(Util.intToEnum(i));
            System.out.println("Données associées au jour " + day.getDay() + "\n");
            System.out.println(daysJsonData[i]);

            //Récupérer l'ensemble des projets correspondant au jour courant
            //daysJsonData[i] représente les données sur les projets pour le jour courant
            JSONObject[] projectListJsonData = getDayEntries(daysJsonData[i]);
            //On va parcourir le tableau des données JSON correspondant aux projets et
            //créer les objets Project correspondant au jour courant
            HashSet<Project> projectList = getProject(projectListJsonData);
            day.setProjectList(projectList);
            days[i] = day;
        }
        return days;
    }

    public static HashSet<Project> getProject(JSONObject[] projectListJsonData){
        HashSet<Project> projectList = new HashSet<Project>();
        for(JSONObject projectJsonData : projectListJsonData){
            /*L'API JSON-Simple renvoie des objets de type Long pour les données numériques entières. Pour les
            * valeurs à virgule, l'objet renvoyé est de type Double.
            */
            int projectId = ((Long)projectJsonData.get("projet")).intValue() ;
            int duration = ((Long)projectJsonData.get("minutes")).intValue();
            Project project = new Project(projectId, duration);
            //project.setProjectId(projectId);
           // project.setDuration(duration);
            projectList.add(project);
        }
        return projectList;
    }
    public static JSONObject[] getDayEntries(JSONArray dayJsonData){
        JSONObject[] timeEntriesJsonData = new JSONObject[dayJsonData.size()];
        for(int i = 0; i < timeEntriesJsonData.length; i++){
            JSONObject entryJsonData = (JSONObject) dayJsonData.get(i);
            //On appelle la méthode
            timeEntriesJsonData[i] = entryJsonData;
        }
        return timeEntriesJsonData;
    }

}
