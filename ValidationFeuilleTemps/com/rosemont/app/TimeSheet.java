package com.rosemont.app;

import com.rosemont.model.*;
import com.rosemont.utils.*;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;

import static com.rosemont.utils.Calculation.calculerTotalTravailBureauJour;

public class TimeSheet
{
    static Message messages = new Message();

    public static void main(String[] argv)
    {
        if (argv.length != 3)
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
        verifyMinimumWorkedHourPerBusinessDay(employee);
        messages.printMessages();
    }

    //TODO À voir dans quelle classe cette méthode sera ajoutée (ProcessingJsonData?)

    /**
     * Cette méthode retoune un objet de la Classe Employee. Elle sert à lire les données d l'objet JSON
     * obtenu à partir du fichier d'entrée .json, et à instancier un objet employee et ses attributs
     * avec les valeurs originaires de cet objet JSON.
     */
    public static Employee initializeEmployee(JSONObject timeCardData)
    {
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

    /**
     *  Règle 6 : Cette methode verifie si l'employé a travaillé le nombre d'heures minimales au
     *  bureau par jour ouvrable incluant les jours fériés.
     */
    public static void verifyMinimumWorkedHourPerBusinessDay(Employee employee)
    {
        DayOfWeek[] daysOfWeek = employee.getTimeCard().getDaysOfWeek();
        for (int i=0; i < daysOfWeek.length; ++i)
        {
            DayOfWeek aDayOfWeek = daysOfWeek[i];
            if(aDayOfWeek.isBusinessDay())
            {
                double totalNumberOfMinutes = Calculation.calculerTotalTravailBureauJour(aDayOfWeek);
                if (totalNumberOfMinutes < (6*60))
                {
                    //System.out.println(aDayOfWeek.getDay() + " : Nombre minimal d'heures de travail au bureau par jour ouvrable non atteint. ");
                    messages.addMessage(aDayOfWeek.getDay() + " : Nombre minimal d'heures de " +
                            "travail au bureau par jour ouvrable NON atteint. ");

                }
                if(totalNumberOfMinutes >= (6*60))
                {
                    //System.out.println(aDayOfWeek.getDay() + " : Nombre minimal d'heures de travail au bureau par jour ouvrable non atteint. ");
                    messages.addMessage(aDayOfWeek.getDay() + " : Nombre minimal d'heures de " +
                            "travail au bureau par jour ouvrable atteint.");
                }
            }
        }
    }
}