using System;
using System.Collections.Generic;
using System.Windows;
using Timesheet_II.model;

namespace Timesheet_II.utils
{
    public class Calculation
    {
        /*
         * Cette méthode calcule le total d'heures de travail de bureau par jour
         */
        public static double getOfficeWorkTimePerDay(WeekDay weekDay)
        {

            /*
            * Ici, on comptabilise à la fois les projet de type Bureau (OFFICE) ainsi que
            * les projets de code 999 ou 998. Il faut se rappeler qu'un congé férié et un congé 
            * maladie représentent tous les deux des heures de bureau
            */
            double total = 0.0;
            List<Project> projectList = weekDay.ProjectList;
            if(projectList.Count != 0 )
            {
                foreach(Project project in projectList)
                {
                    //MessageBox.Show("ID : " + project.ProjectId + ", Type du projet : " + project.TypeOfProject);
                    if(project.TypeOfProject == Project.ProjectType.OFFICE || 
                       project.TypeOfProject == Project.ProjectType. SICK_LEAVE ||
                       project.TypeOfProject == Project.ProjectType.HOLIDAY)
                    {
                        total += project.Duration;
                    }
                }
            }
            total /= 60;
            //MessageBox.Show("Total bureau pour " + weekDay.DayValue + " : " +  total + "H");
            return total;
        }

        /*
         * Cette méthode calcule le total d'heures de travail de bureau pour la semaine
         */
        public static double getOfficeWorkTimePerWeek(WeekDay[] weekDays)
        {
            /*Attention : ici on comptabilise le total des HEURES de bureau par jour
            * Le résultat est déjà en heures, non en minutes.
            */
            double total = 0.0;
            foreach(WeekDay weekDay in weekDays)
            {
                total += getOfficeWorkTimePerDay(weekDay);
            }
            //MessageBox.Show("Total bureau par semaine : " + total + "H");
            return total;
        }

        /*
         * Cette méthode calcule le total d'heures de télétravail par jour
         */
        public static double getTeleWorkTimePerDay(WeekDay weekDay)
        {
           /*
            * Comme les projets de code 999 ou 998 entrent dans la catégorie de projets de type
            * télétravail (code > 900), il ne faut pas les comptabliser dans le calcul. Il faut 
            * e rappeler qu'un congé férié et un congé maladie représentent tous les deux des 
            * heures de bureau
            */
            double total = 0.0;
            List<Project> projectList = weekDay.ProjectList;
            if(projectList.Count != 0)
            {
                foreach(Project project in projectList)
                {
                    if(project.TypeOfProject == Project.ProjectType.TELEWORK && 
                            project.TypeOfProject != Project.ProjectType.HOLIDAY &&
                            project.TypeOfProject != Project.ProjectType.SICK_LEAVE)
                    {
                        total += project.Duration;
                    }
                }
            }
            total /= 60;
                //MessageBox.Show("Total télétravail par jour : " + total);
            //MessageBox.Show("Total télétravail pour " + weekDay.DayValue + " : " + total + "H");
            return total;
        }

        /*
         * Cette méthode calcule le total d'heures de télétravail pour la semaine
         */
        public static double getRemoteWorkTimePerWeek(WeekDay[] weekDays)
        {
            /*Attention : ici on comptabilise le total des HEURES de télétravail par jour
            * Le résultat est déjà en heures, non en minutes.
            */        
            double total = 0.0;
            foreach (WeekDay weekDay in weekDays)
            {
                total += getTeleWorkTimePerDay(weekDay);
            }
            //MessageBox.Show("Total télétravail par semaine : " + total + "H");
            return total;
        
        }

        /*
         * Cette méthode calcule le total d'heures de travail de bureau pour les jours ouvrables
         */
        public static double getOfficeWorkTimeOnWorkdays(WeekDay[] weekDays)
        {
            /*Attention : ici on comptabilise le total des HEURES de travail de bureau par jour
            * ouvrable. Le résultat est déjà en heures, non en minutes.
            */
            double total = 0.0;
            foreach (WeekDay weekDay in weekDays)
            {
                if(weekDay.isBusinessDay())
                {
                    total += getOfficeWorkTimePerDay(weekDay);
                }
            // MessageBox.Show("Total bureau par jour ouvrable " + weekDay.DayValue + " : " + total + "H");
            }
            //MessageBox.Show("Total bureau par jour ouvrable: " + total);
        
            return total;
        }
    }
}
