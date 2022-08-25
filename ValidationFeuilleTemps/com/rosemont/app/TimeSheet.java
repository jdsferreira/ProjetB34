package com.rosemont.app;

import java.io.*;

import org.json.simple.JSONArray;
import org.json.simple.parser.JSONParser;
import org.json.simple.parser.ParseException;
import org.json.simple.JSONObject;

import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.*;

public class TimeSheet {
    public static void main(String[] argv) throws IOException {
        enterFileName();


    }

    public static JSONObject enterFileName() {
        Scanner keyboard = new Scanner(System.in);
        String employeeTimesheetPath = null;

        System.out.println("----------Vérification de la Feuille de Temps----------");
        System.out.println("Entrez le code d'employé à vérifier : ");
        String employeeCode = keyboard.nextLine();
        employeeTimesheetPath = "data/"+ employeeCode + ".json";
        JSONObject JSonData = loadData(employeeTimesheetPath);

        keyboard.close();

        return JSonData;

    }

    public static JSONObject loadData(String fileName)
    {
        FileReader fileReader = null;
        JSONParser jsonParser = new JSONParser();
        JSONObject timeCardData = null;
        try
        {
            fileReader = new FileReader(fileName);
            timeCardData = (JSONObject)jsonParser.parse(fileReader);
        }catch(FileNotFoundException e){
            System.out.println("Impossible de trouver le fichier timesheet.json : " + e.getMessage());
        }catch(IOException e)
        {
            System.out.println("Une erreur est survenue lors de l'ouverture du fichier timesheet.json : "
                    + e.getMessage());
        }catch(ParseException e)
        {
            System.out.println("Le format du fichier timesheet.json est invailde " + e.getMessage());
        }
        return timeCardData;
    }

}