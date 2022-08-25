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

        JSONObject JSonData = enterFileName(argv);

    }

    public static JSONObject enterFileName(String[] argv) {

        JSONObject JSonData = null;

        if(argv.length>0){
           JSonData = loadData(argv[0]);

       }else {
            System.out.println("S'il vous plait, fournir au moins 1 argument:");
            for(int i = 0; i< argv.length; i++) {
                System.out.println(String.format("Argument de ligne de commande %d est %s", i, argv[i]));
            }
        }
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
            System.out.println("Impossible de trouver le fichier : " + e.getMessage());
        }catch(IOException e)
        {
            System.out.println("Une erreur est survenue lors de l'ouverture du fichier : "
                    + e.getMessage());
        }catch(ParseException e)
        {
            System.out.println("Le format du fichier est invalide " + e.getMessage());
        }
        return timeCardData;
    }

}