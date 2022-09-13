using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
    public class WeekDay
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
        public Day DayValue
        {
            set
            {
                day = value;
            }
            get
            {
                return day;
            }
        }
        //Attribut de type Date qui indique la date du jour
        private DateTime dayDate;
        public DateTime DayDate
        {
            set
            {
                dayDate = value;
            }
            get
            {
                return dayDate;
            }
        }

        private List<Project> projectList;
        public List<Project> ProjectList
        {
            set
            {
                this.projectList = value;
            }
            get
            {
                return projectList;
            }
        }

        public WeekDay()
        {
            projectList = new List<Project>();
        }
        public WeekDay(Day day) : this()
        {
            this.day = day;
        }

        public WeekDay(Day day, DateTime dayDate) : this(day)
        {
            this.dayDate = dayDate;
        }

        public void addProject(Project project)
        {
            projectList.Add(project);
        }

        public bool containsProject(int projectId)
        {
            foreach
                (Project project in projectList)
            {
                if (project.ProjectId == projectId)
                {
                    return true;
                }
            }

            return false;
        }

        /*public Day getDay()
        {
            return day;
        }
        public void setDay(Day day)
        {
            this.day = day;
        }
        public HashSet<Project> getProjectList()
        {
            return projectList;
        }

        /*public void setProjectList(HashSet<Project> projectList)
        {
            this.projectList = projectList;
        }

        public void setDayDate(DateTime dayDate)
        {
            this.dayDate = dayDate;
        }

        public DateTime getDayDate()
        {
            return dayDate;
        }*/

        public bool isBusinessDay()
        {
            return this.day == Day.JOUR1 ||
                    this.day == Day.JOUR2 ||
                    this.day == Day.JOUR3 ||
                    this.day == Day.JOUR4 ||
                    this.day == Day.JOUR5;
        }

        /*
         * Cette méthode vérifie si le jour courant est un jour férié. Pour cela, elle utilise 
         * méthode statique CompateTo() de la classe DateTime.
         * 
         */
        public bool isHoliDay()
        {
            DateTime[] holiDaysDate = {
                new DateTime(2022, 1, 1),
                new DateTime(2022, 4, 15),
                new DateTime(2022, 4, 18),
                new DateTime(2022, 5, 23),
                new DateTime(2022, 6, 24),
                new DateTime(2022, 7, 1),
                new DateTime(2022, 8, 1),
                new DateTime(2022, 9, 5),
                new DateTime(2022, 9, 30),
                new DateTime(2022, 10, 10),
                new DateTime(2022, 11, 11),
                new DateTime(2022, 12, 25),
                new DateTime(2022, 12, 26)
            };
            /*
            * Pour comparer 2 dates, on peut uitliser la méthode static  int Compare (DateTime d1, DateTime d2).
            * Cette méthode renvoie un entier :
            * < 0 si d1 précède chronologiquement d2
            * == 0 si d1 et d2 représentent la même date
            * > 0 si d2 précède chronologiquement d1
            */
            foreach (DateTime holidayDate in holiDaysDate)
            {
                if (DateTime.Compare(dayDate, holidayDate) == 0)
                {
                    return true;
                }
            }
            return false;
        }
        public override string ToString()
        {
            string output = "";
            foreach (Project project in projectList)
                output += project.ToString();
            return "Day of the week : " + DayValue + ", Date : " + DayDate +
                "\n" + output + "\n";
        }

    }
}

