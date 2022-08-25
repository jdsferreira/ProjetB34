package com.rosemont.model;

public class TimeCard {
    private DayOfWeek[] daysOfWeek; //tableau des 7 jours de la semaine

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
}
