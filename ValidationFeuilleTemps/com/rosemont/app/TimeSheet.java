package com.rosemont.app;

import java.io.FileReader;
import java.io.FileNotFoundException;
import java.io.IOException;
import org.json.simple.JSONArray;
import org.json.simple.parser.JSONParser;
import org.json.simple.parser.ParseException;
import org.json.simple.JSONObject;
import java.util.*;

public class TimeSheet {
    public static void main(String[] argv){

        System.out.println("Hello world");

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
            System.out.println("Impossible de trouver le fichier : " + e.getMessage());
        }catch(IOException e)
        {
            System.out.println("Une erreur est survenue lors de l'ouverture du fichier : "
                    + e.getMessage());
        }catch(ParseException e)
        {
            System.out.println("Le format du fichier est invailde " + e.getMessage());
        }
        return timeCardData;
    }

}