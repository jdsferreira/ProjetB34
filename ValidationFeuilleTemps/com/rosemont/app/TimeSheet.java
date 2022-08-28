package com.rosemont.app;

import com.rosemont.model.*;
import com.rosemont.utils.*;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;

import java.io.FileWriter;
import java.io.IOException;
import java.util.ArrayList;

import static com.rosemont.utils.Calculation.calculerTotalTravailBureauJour;

public class TimeSheet {
    static Message messages = new Message();

    public static void main(String[] argv) {
        if (argv.length != 3) {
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
        verifierNbreHeureMinimumDeTravailParSemaine(employee);
        writeData(outputFileName, messages, employee);
        verifyMaximumWorkHoursPerWeekForAllTypesOfEmployees(employee);
        verifyMaximumRemoteWorkHoursPerWeekForAdmin(employee);
    }

    //TODO À voir dans quelle classe cette méthode sera ajoutée (ProcessingJsonData?)

    /**
     * Cette méthode retoune un objet de la Classe Employee. Elle sert à lire les données d l'objet JSON
     * obtenu à partir du fichier d'entrée .json, et à instancier un objet employee et ses attributs
     * avec les valeurs originaires de cet objet JSON.
     */
    public static Employee initializeEmployee(JSONObject timeCardData) {
        Employee employee = new Employee();
        TimeCard timeCard = new TimeCard();

        employee.setEmployeeId(ProcessingJsonData.getEmployeeIdFromJsonData(timeCardData));
        JSONArray[] daysJSonData = ProcessingJsonData.getDaysFromJsonData(timeCardData);
        DayOfWeek[] daysOfWeek = ProcessingJsonData.getDaysOfWeek(daysJSonData);

        timeCard.setDaysOfWeek(daysOfWeek);
        employee.setTimeCard(timeCard);

        System.out.println("Numéro employé : " + employee.getEmployeeId());
        System.out.println("Type de l'employé : " + employee.getEmployeeType());
        System.out.println("Nombre d'heures de travail au bureau pour la semaine : " + Calculation.calculerTotalTravailBureau(employee.getTimeCard().getDaysOfWeek()) / 60.0 + " heures");
        System.out.println("Nombre d'heures de télétravail pour la semaine : " + Calculation.calculerTotalTeleTravail(employee.getTimeCard().getDaysOfWeek()) / 60.0 + " heures");
        System.out.println("Nombre d'heures de travail au bureau pour les jours ouvrables : " + Calculation.calculerTotalTravailBureauJoursOuvrables(employee.getTimeCard().getDaysOfWeek()) / 60.0 + " heures");

        return employee;
    }


    /**
     * Règles 1 et 2 : Cette methode verifie si l'employé a travaillé le nombre d'heures
     * minimales au bureau par semaine excluant le télétravail.
     */
    public static void verifierNbreHeureMinimumDeTravailParSemaine(Employee employee) {

        final double nbrHeureDeTravailMimumParSemaineEmpNormale = 38;
        final double nbrHeureDeTravailMimumParSemaineEmpAdmin = 36;

        double totalNbrHeureDeTravailParSemaine = Calculation.calculerTotalTravailBureau(employee.getTimeCard().getDaysOfWeek()) / 60.0;

        if (employee.isNormalEmployee()) {
            if ((employee.getEmployeeId() >= 1000) && (totalNbrHeureDeTravailParSemaine < nbrHeureDeTravailMimumParSemaineEmpNormale)) {
                messages.addMessage(" : Nombre minimal d'heures de " + "travail au bureau par semaine NON atteint. ");
            } else {
                messages.addMessage(" : Nombre minimal d'heures de " + "travail au bureau par semaine atteint.");
            }

        } else if ((employee.getEmployeeId() < 1000) && (totalNbrHeureDeTravailParSemaine < nbrHeureDeTravailMimumParSemaineEmpAdmin)) {
            messages.addMessage(" : Nombre minimal d'heures de " + "travail au bureau par semaine NON atteint. ");
        } else {
            messages.addMessage(" : Nombre minimal d'heures de " + "travail au bureau par semaine atteint.");
        }

    }


    /**
     * Règles 6 et 7 : Cette methode verifie si l'employé a travaillé le nombre d'heures
     * minimales au bureau par jour ouvrable incluant les jours fériés.
     */
    public static void verifyMinimumWorkedHourPerBusinessDay(Employee employee) {
        double minimumWorkedMinutesPerDay = 0;

        if (employee.isNormalEmployee()) {
            minimumWorkedMinutesPerDay = 6 * 60;
        } else {
            minimumWorkedMinutesPerDay = 4 * 60;
        }

        DayOfWeek[] daysOfWeek = employee.getTimeCard().getDaysOfWeek();
        for (int i = 0; i < daysOfWeek.length; ++i) {
            DayOfWeek aDayOfWeek = daysOfWeek[i];
            if (aDayOfWeek.isBusinessDay()) {
                double totalNumberOfMinutes = Calculation.calculerTotalTravailBureauJour(aDayOfWeek);
                if (totalNumberOfMinutes < minimumWorkedMinutesPerDay) {
                    messages.addMessage(aDayOfWeek.getDay() + " : Nombre minimal d'heures de " + "travail au bureau par jour ouvrable NON atteint. ");

                }
                if (totalNumberOfMinutes >= (6 * 60)) {
                    messages.addMessage(aDayOfWeek.getDay() + " : Nombre minimal d'heures de " + "travail au bureau par jour ouvrable atteint.");
                }
            }
        }
    }

    public static void writeData(String outputFileName, Message messages, Employee employee) {
        ArrayList<String> messageList = messages.getMessageList();
        JSONObject messagesJsonData = new JSONObject();
        messagesJsonData.put("numeroEmploye : ", employee.getEmployeeId());
        JSONArray entryListJsonData = new JSONArray();
        for (String entry : messageList) {
            entryListJsonData.add(entry);
        }
        messagesJsonData.put("messages", entryListJsonData);

        System.out.println(messagesJsonData);
        //Écriture dans le fichier de sortie
        try {
            FileWriter outputFile = new FileWriter(outputFileName);
            outputFile.write(messagesJsonData.toJSONString());
            outputFile.close();
        } catch (IOException e) {
            System.out.println("Erreur : " + e.getMessage());
        }
    }

    /**
     * Règle 3 : Cette methode verifie qu'aucun employé n’a le droit de passer plus de 43 heures au bureau.
     */
    public static void verifyMaximumWorkHoursPerWeekForAllTypesOfEmployees(Employee employee) {
        double maximumWorkHoursPerWeek = 43;

        double timeOfWorkInHours = (Calculation.calculerTotalTravailBureau(employee.getTimeCard().getDaysOfWeek())) / 60.0;

        if (timeOfWorkInHours > maximumWorkHoursPerWeek) {
            //Pour le fichier de sortie avec mention : Cet employé a dépassé le maximum d'heures de travail au bureau pour la semaine.
        }
    }

    /**
     * Règle 4 : Cette methode verifie que les employés de l’administration ne doivent pas faire plus de 10 heures de télétravail par semaine.
     */
    public static void verifyMaximumRemoteWorkHoursPerWeekForAdmin(Employee employee) {

        double maximumRemoteWorkHoursPerWeek = 10;

        if (!employee.isNormalEmployee()) {
            double timeOfRemoteWorkInHours = (Calculation.calculerTotalTeleTravail(employee.getTimeCard().getDaysOfWeek())) / 60.0;

            if (timeOfRemoteWorkInHours > maximumRemoteWorkHoursPerWeek) {
                //Pour le fichier de sortie avec mention : Cet employé en administration a dépassé le maximum d'heures de télétravail pour la semaine.
            }
        }
    }
}