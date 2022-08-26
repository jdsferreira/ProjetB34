package com.rosemont.model;

import java.util.Arrays;

public class TimeCard {
    private DayOfWeek[] daysOfWeek; //tableau des 7 jours de la semaine

    public TimeCard(){}
    public TimeCard(DayOfWeek[] daysOfWeek)
    {
        this.daysOfWeek = daysOfWeek;
    }

    public DayOfWeek[] getDaysOfWeek()
    {
        return daysOfWeek;
    }

    public void setDaysOfWeek(DayOfWeek[] daysOfWeek)
    {
        this.daysOfWeek = daysOfWeek;
    }

    @Override
    public String toString() {
        String output = "";
        for(DayOfWeek dayOfWeek : daysOfWeek)
            output += dayOfWeek.toString() + "\n";
        return "TimeCard{\n" +
                "daysOfWeek=\n" + output +
                '}';
    }
}
