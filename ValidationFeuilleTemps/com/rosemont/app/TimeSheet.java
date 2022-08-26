package com.rosemont.app;
import com.rosemont.model.*;
import com.rosemont.utils.*;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;

import java.net.DatagramSocket;
import java.util.HashSet;

public class TimeSheet {
    public static void main(String[] argv){
        String path = "data/timesheet.json";
        JSONObject timeCardData = ProcessingJsonData.loadData(path);
        Employee employee = new Employee();
        employee.setEmployeeId(ProcessingJsonData.getEmployeeIdFromJsonData(timeCardData));
        JSONArray[] daysJSonData = ProcessingJsonData.getDaysFromJsonData(timeCardData);
        DayOfWeek[] daysOfWeek = ProcessingJsonData.getDaysOfWeek(daysJSonData);
        TimeCard timeCard = new TimeCard();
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

    }
}