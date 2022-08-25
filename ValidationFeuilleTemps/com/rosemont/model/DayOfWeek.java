package com.rosemont.model;
import java.util.HashSet;
/*enum dans une classe */
public class DayOfWeek
{
    public enum Day
    {
        JOUR1,
        JOUR2,
        JOUR3,
        JOUR4,
        JOUR5,
        WEEKEND1,
        WEEKEND2
    }
    private Day day;
    private HashSet<TimeEntry> timeEntries;
    public DayOfWeek()
    {
        timeEntries = new HashSet<TimeEntry>();
    }
    public DayOfWeek(Day day)
    {
        this();
        this.day = day;
    }

    public void createTimeEntry()
    {
        timeEntries.add(new TimeEntry());
    }

    public Day getDay() {
        return day;
    }
    public void setDay(Day day) {
        this.day = day;
    }
    public HashSet<TimeEntry> getTimeEntries() {
        return timeEntries;
    }








}
