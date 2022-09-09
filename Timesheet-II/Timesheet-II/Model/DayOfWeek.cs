using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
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
        //Attribut de type Date qui indique la date du jour
        DateTime dayDate;
        private HashSet<Project> projectList;
        public DayOfWeek()
        {
            projectList = new HashSet<Project>();
        }
        public DayOfWeek(Day day) : this()
        {
            this.day = day;
        }

        public DayOfWeek(Day day, DateTime dayDate) : this(day)
        {
            this.dayDate = dayDate;
        }

        public void addProject(Project project)
        {
            projectList.Add(project);
        }

        public Day getDay()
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

        public void setProjectList(HashSet<Project> projectList)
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
        }

        public bool isBusinessDay()
        {
            return this.day == Day.JOUR1 ||
                    this.day == Day.JOUR2 ||
                    this.day == Day.JOUR3 ||
                    this.day == Day.JOUR4 ||
                    this.day == Day.JOUR5;
        }
    }
}

