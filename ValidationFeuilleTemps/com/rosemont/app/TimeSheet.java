package com.rosemont.app;

import com.rosemont.model.*;
import com.rosemont.utils.*;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;

public class TimeSheet {
    public static void main(String[] argv)  {

        if(argv.length != 3)
        {
            System.out.println("Erreur : nombre insuffisant d'arguments");
            System.out.println("Usage : java -jar TimeSheet.jar inputfile.json messages result.json");
            return;
        }
        String inputFileName = argv[0];
        //TODO Doit on vérifier l'option message?)-- Sylvain
        String outputFileName = argv[2];

        JSONObject timeCardData = ProcessingJsonData.loadData(inputFileName);
        Employee employee = initializeEmployee(timeCardData);



    }

    //TODO À voir dans quelle classe cette méthode sera ajoutée (ProcessingJsonData?)
    /**
     * Cette méthode retoune un objet de la Classe Employee. Elle sert à lire les données d l'objet JSON
     * obtenu à partir du fichier d'entrée .json, et à instancier un objet employee et ses attributs
     * avec les valeurs originaires de cet objet JSON.
     */
    public static Employee initializeEmployee( JSONObject timeCardData){
        Employee employee = new Employee();
        TimeCard timeCard = new TimeCard();

        employee.setEmployeeId(ProcessingJsonData.getEmployeeIdFromJsonData(timeCardData));
        JSONArray[] daysJSonData = ProcessingJsonData.getDaysFromJsonData(timeCardData);
        DayOfWeek[] daysOfWeek = ProcessingJsonData.getDaysOfWeek(daysJSonData);

        timeCard.setDaysOfWeek(daysOfWeek);
        employee.setTimeCard(timeCard);

        System.out.println("Numéro employé : " + employee.getEmployeeId());
        System.out.println("Type de l'employé : " + employee.getEmployeeType());
        System.out.println("Nombre d'heures de travail au bureau pour la semaine : " +
                Calculation.calculerTotalTravailBureau(employee.getTimeCard().getDaysOfWeek()) / 60.0
                + " heures");
        System.out.println("Nombre d'heures de télétravail pour la semaine : " +
                Calculation.calculerTotalTeleTravail(employee.getTimeCard().getDaysOfWeek()) / 60.0
                + " heures");
        System.out.println("Nombre d'heures de travail au bureau pour les jours ouvrables : " +
                Calculation.calculerTotalTravailBureauJoursOuvrables(employee.getTimeCard().getDaysOfWeek()) / 60.0
                + " heures");

        return employee;
    }


}