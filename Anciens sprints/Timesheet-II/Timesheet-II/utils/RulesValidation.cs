using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Timesheet_II.model;
using static Timesheet_II.model.Employee;
using static Timesheet_II.model.WeekDay;
namespace Timesheet_II.utils
{
    public class RulesValidation
    {
        /*
         * Règles 1 et 2 : Cette methode verifie si l'employé a travaillé le nombre d'heures
         * minimales au bureau par semaine excluant le télétravail.
         * Remarque : les règles 1 et 2 sont mutuellement exclusive, et c'est ce qui justifie
         * leur vérification dans une même méthode
         */
        public static void verifyMinWorkHoursPerWeek(Employee employee, Message messages)
        {
            //Semaine de travail minimale pour les employés de production et d'exploitation
            const double MIN_WORK_HOURS_A_WEEK_EMPLOYEE = 38;

            //Semaine de travail minimale pour les employés d'administration
            const double MIN_WORK_HOURS_A_WEEK_ADMIN_EMPLOYEE = 36;
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            double totalHours = Calculation.getOfficeWorkTimePerWeek(daysOfWeek);

            Employee.EmployeeType employeeType = employee.getEmployeeType();
            if ((employeeType == EmployeeType.EXPLOITATION || employeeType == EmployeeType.PRODUCTION) && 
                (totalHours < MIN_WORK_HOURS_A_WEEK_EMPLOYEE))
            {
                messages.addMessage("Nombre minimal d'heures de travail au bureau par semaine NON ATTEINT");
            }
            else if (employeeType == EmployeeType.ADMINISTRATION && totalHours < MIN_WORK_HOURS_A_WEEK_ADMIN_EMPLOYEE)
            {
                messages.addMessage("Nombre minimal d'heures de travail au bureau par semaine NON ATTEINT");
            }

        }

        /**
         * Règle 3 : Cette methode vérifie qu'aucun employé ne dépasse plus de 43 heures au bureau par semaine.
         */
        public static void verifyMaxWorkHoursPerWeek(Employee employee, Message messages)
        {
            const double MAXIMUM_WORK_HOURS_A_WEEK = 43;
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            double totalHours = Calculation.getOfficeWorkTimePerWeek(daysOfWeek);

            if (totalHours > MAXIMUM_WORK_HOURS_A_WEEK)
            {
                messages.addMessage("Nombre maximal d'heures de travail au bureau par semaine DÉPASSÉ");
            }
        }

        /**
         * Règle 4 : Cette methode verifie que les employés de l’administration ne doivent pas faire
         * plus de 10 heures de télétravail par semaine.
         */
        public static void verifyMaxRemoteHoursPerWeekAdmin(Employee employee, Message messages)
        {

            const double MAX_REMOTEWORK_HOURS_A_WEEK = 10;
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            EmployeeType employeeType = employee.getEmployeeType();
            if (employeeType == EmployeeType.ADMINISTRATION)
            {
                double totalHours = Calculation.getRemoteWorkTimePerWeek(daysOfWeek);

                if (totalHours > MAX_REMOTEWORK_HOURS_A_WEEK)
                {
                    messages.addMessage("Nombre maximal d'heures de télétravail par semaine DÉPASSÉ");
                }
            }
        }

        /**
         * Règles 6 et 7 : Cette methode verifie si l'employé a travaillé le nombre d'heures
         * minimales au bureau par jour ouvrable incluant les jours fériés.
         */
        public static void verifyMinimumWorkedHourPerBusinessDay(Employee employee, Message messages)
        {
            double MINIMUM_WORKED_HOURS_A_DAY = 6;
            EmployeeType employeeType = employee.getEmployeeType();
            if (employeeType == EmployeeType.ADMINISTRATION)
            {
                MINIMUM_WORKED_HOURS_A_DAY = 4;
            }

            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            for (int i = 0; i < daysOfWeek.Length; ++i)
            {
                WeekDay weekDay = daysOfWeek[i];
                if (!weekDay.isBusinessDay())
                {
                    return;
                }

                double totalHours = Calculation.getOfficeWorkTimePerDay(weekDay);
                if (totalHours < MINIMUM_WORKED_HOURS_A_DAY)
                {
                    String message = " : Nombre minimal d'heures de travail au bureau par jour ouvrable NON ATTEINT";
                    messages.addMessage(weekDay.DayValue + message);
                }
            }
        }
        /*
         * Cette méthode vérifie qu'une journée de travail ne dépasse pas 24h
         */
        public static void verifyMaxTimePerDay(Employee employee, Message messages)
        {
            /*
             * Pour chaque jour de la semaine, on vérifie si le temps de travail de 
             * l'employé n'a pas dépassé 2h. On inscrit un message d'erreur avec 
             * le jour dans le cas constraire.
             */
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            foreach (WeekDay weekDay in daysOfWeek)
            {
                double total = 0;
                List<Project> projectList = weekDay.ProjectList;
                foreach (Project project in projectList)
                {
                    total += project.Duration / 60;
                }

                if (total > 24)
                {
                    messages.addMessage(weekDay.DayValue + " : les 24h permises ont été dépassées");
                }

            }
        }

        /*
         * Cette méthode vérfie la validité d'une journée de congé maladie (projet 999).
         * Règles à vérifier : 
         *  -La durrée d'un projet de code 999 doit être égale à 420 min (travail de bureau)
         *  -Une journée de congé maladie doit avoir un comme seul projet 999
         *  -Pas de journée de congé maladie en fin de semaine.
         */
        public static void verifySickLeave(Employee employee, Message messages)
        {
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            foreach(WeekDay weekDay in daysOfWeek)
            {
                List<Project> projectList = weekDay.ProjectList;
                foreach(Project project in projectList)
                {
                    if (project.ProjectId == 999)
                    {
                        if (projectList.Count > 1)
                        {
                            messages.addMessage(weekDay.DayValue + " : " +
                                "Une autre activité professionnelle A EU LIEU durant la journée de congé maladie");
                        }
                        if(project.Duration != 420)
                        {
                            messages.addMessage(weekDay.DayValue + " : " +
                                "la journée de congé maladie a été chargé avec UNE DURÉE AUTRE QUE 420 minutes");
                        }
                        if(weekDay.DayValue == Day.WEEKEND1 || weekDay.DayValue == Day.WEEKEND2)
                        {
                            messages.addMessage(weekDay.DayValue + " : " +
                                "la journée de congé maladie à ÉTÉ PRISE LA FIN DE LA SEMAINE");
                        }
                        /*
                         * Une fois le code 999 a été localisé dans la liste des projets, on arrête le parcours de 
                         * celle-ci (L'ID d'un projet doit être unique dans la liste des projets)
                         * 
                         */
                        break;
                    }
                }
            }

        }

        /*
         * Cette méthode vérfie la validité d'une journée férié (projet 998)
         * Règles à vérifier : 
         *  -La journée DOIT être fériée (parmis les 13 jours fériés du Canada)
         *  -La durrée d'un projet de code 998 doit être égale à 420 min (travail de bureau)
         *  -Le télétravail est autorisé durant une telle journée
         *  -Pas de journée de congé férié en fin de semaine.
         */
        public static void verifyHoliday(Employee employee, Message messages)
        {
            WeekDay[] daysOfWeek = employee.TimeCard.DaysOfWeek;
            foreach (WeekDay weekDay in daysOfWeek)
            {
                List<Project> projectList = weekDay.ProjectList;
                foreach (Project project in projectList)
                {
                    if (project.ProjectId == 998)
                    {
                        if (!weekDay.isHoliDay())
                        {
                            messages.addMessage(weekDay.DayValue + " : n'est pas une journée fériée du Canada");
                        }
                        else
                        {
                            if (projectList.Count > 1 &&  Calculation.getOfficeWorkTimePerDay(weekDay) > 7)
                            {
                                messages.addMessage(weekDay.DayValue + " : " +
                                    "Il n'est pas permis de travailler AU BUREAU durant un congé férié");
                            }
                            if (project.Duration != 420)
                            {
                                messages.addMessage(weekDay.DayValue + " : " +
                                    "la journée de congé férié a été chargé avec UNE DURÉE AUTRE QUE 420 minutes");
                            }
                            if (weekDay.DayValue == Day.WEEKEND1 || weekDay.DayValue == Day.WEEKEND2)
                            {
                                messages.addMessage(weekDay.DayValue + " : " +
                                    "la journée de congé fériée à ÉTÉ PRISE LA FIN DE LA SEMAINE");
                            }
                        }
                        /*
                         * Une fois le code 999 a été localisé dans la liste des projets, on arrête le parcours de 
                         * celle-ci (L'ID d'un projet doit être unique dans la liste des projets)
                         * 
                         */
                        break;
                    }
                }
            }
        }
    }
}
