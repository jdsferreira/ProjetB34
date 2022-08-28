package com.rosemont.utils;

import com.rosemont.model.DayOfWeek;
import com.rosemont.model.Project;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Test;

import java.util.HashSet;

import static org.junit.jupiter.api.Assertions.*;

class CalculationTest {

    @Test
    void calculerTotalTravailBureauJour() {
        System.out.print("calculerTotalTravailBureauJour() test");
        Project project = new Project(1,5);
        double duration =  project.getDuration()+0.30;
        DayOfWeek dayOfWeek = new DayOfWeek();
        double expResult = 5.30;
        double result = Calculation.calculerTotalTravailBureauJour(dayOfWeek) + duration;
        assertEquals(expResult,result);
        System.out.println("  ----> OK");
    }

    @Test
    void calculerTotalTravailBureau() {

    }

    @Test
    void calculerTotalTeleTravailJour() {
        System.out.print("calculerTotalTeleTravailJour() test");
        Project project = new Project(1,5);
        double duration =  project.getDuration()+1.30;
        DayOfWeek dayOfWeek = new DayOfWeek();
        double expResult = 6.30;
        double result = Calculation.calculerTotalTeleTravailJour(dayOfWeek) + duration;
        assertEquals(expResult,result);
        System.out.println("  ----> OK");
    }

    @Test
    void calculerTotalTeleTravail() {
    }

    @Test
    void calculerTotalTravailBureauJoursOuvrables() {
    }

    @BeforeAll
    public static void beforeAll() {
        System.out.println("Test ! 420-B34-RO DÉVELOPPEMENT DES APPLICATIONS INFORMATIQUES !!");
        System.out.println("Projet 2022");
    }
}