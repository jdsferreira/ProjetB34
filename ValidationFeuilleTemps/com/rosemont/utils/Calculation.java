package com.rosemont.utils;

import com.rosemont.model.DayOfWeek;
import com.rosemont.model.Project;
import java.util.HashSet;

public class Calculation
{
    public static double calculerTotalTravailBureauJour(DayOfWeek dayOfWeek)
    {
        double total = 0.0;
        HashSet<Project> projectList = dayOfWeek.getProjectList();
        if(!projectList.isEmpty())
        {
            for(Project project : projectList)
            {
                if(project.getProjectType() == Project.ProjectType.BUREAU)
                {
                    total += project.getDuration();
                }
            }
        }
        return total;
    }
    public static double calculerTotalTravailBureau(DayOfWeek[] daysOfWeek )
    {
        double total = 0.0;
        for(DayOfWeek dayOfWeek : daysOfWeek)
        {
            total += calculerTotalTravailBureauJour(dayOfWeek);
        }

        return total;
    }

    public static double calculerTotalTeleTravailJour(DayOfWeek dayOfWeek)
    {
        double total = 0.0;
        HashSet<Project> projectList = dayOfWeek.getProjectList();
        if(!projectList.isEmpty())
        {
            for(Project project : projectList)
            {
                if(project.getProjectType() == Project.ProjectType.TELETRAVAIL)
                {
                    total += project.getDuration();
                }
            }
        }
        return total;
    }

    public static double calculerTotalTeleTravail(DayOfWeek[] daysOfWeek)
    {
        double total = 0.0;
        for(DayOfWeek dayOfWeek : daysOfWeek)
        {
            total += calculerTotalTeleTravailJour(dayOfWeek);
        }

        return total;
    }

    public static double calculerTotalTravailBureauJoursOuvrables(DayOfWeek[] daysOfWeek)
    {
        double total = 0.0;
        for(DayOfWeek dayOfWeek : daysOfWeek)
        {
            if(dayOfWeek.isBusinessDay())
            {
                total += calculerTotalTravailBureauJour(dayOfWeek);
            }
        }
        return total;
    }
}