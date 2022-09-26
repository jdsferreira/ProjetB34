using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheetBD.Model
{
    /*
     * Cette classe modélise une entrée de temps pour un jour de la semaine.
     * Elle est caractérisé par un attribut Project rerésentant le projet sur lequel
     * a travaillé l'employé et un attribut duration pour la durée de travail de cet
     * employé sur ce projet. L'attribut date, de type DateTime, représente le jour 
     * de la semaine durant lequel l'employé a travaillé sur le projet
     */
    public class ProjectTimeEntry
    {
        private int entryId;
        public int EntryId { get { return entryId; } set { entryId = value; } }

        private Employee employee;

        public Employee Employee
        {
            set
            {
                employee = value;
            }
            get
            {
                return employee;
            }
        }

        private Project project;
        public Project Project
        {
            set
            {
                project = value;
            }
            get
            {
                return project;
            }
        }

        private DateTime date;
        public DateTime Date
        {
            set
            {
                date = value;   
            }
            get
            {
                return date;
            }
        }
        private int duration;
        public int Duration
        {
            set
            {
                if(value > 0)
                {
                    duration = value;
                }
            }
            get
            {
                return duration;
            }
        }
        public ProjectTimeEntry()
        {}

        public ProjectTimeEntry(Project project, int duration, DateTime date)
        {
            this.project = project;
            this.duration = duration;
            this.date = date;
        }

        /* 
         * idealement ici on devrait faire appel au constructeur précédent : this() 
         * mais avant de faire ce changement, il faudrait s'assurer que l'ordre dans la Dao est le même
         * sinon on obtient une erreur fatale
         */
        public ProjectTimeEntry(Employee employee, Project project, DateTime date, int duration)
        {

            this.employee = employee;
            this.project = project;
            this.duration = duration;
            this.date = date;
        }

        public ProjectTimeEntry(int entryId, Employee employee, Project project, DateTime date, int duration)
        {
            this.entryId = entryId;
            this.employee = employee;
            this.project = project;
            this.duration = duration;
            this.date = date;
        }


        public Boolean contains(int projectID, DateTime date) { return false; }//TODO implémenter
        public Boolean addProject(int projectID, DateTime date) { return false; }//TODO implémenter

        /*
        private bool containsProjectTimeEntry(int projectId, DateTime date)
        {
            foreach
                (ProjectTimeEntry projectTimeEntry in projectTimeEntries)
            {
                if (projectTimeEntry.Project.ProjectId == projectId && projectTimeEntry.Date == date)
                {
                    return true;
                }
            }
            return false;
        }

        /*
         *Ajout d'une nouvelle entrée de temps pour un projet 
         */

        /*
        public bool addProjectTimeEntry(Project project, int duration, DateTime date)
        {
            if (!containsProjectTimeEntry(project.ProjectId, date))
            {
                projectTimeEntries.Add(new ProjectTimeEntry(project, duration, date));
                return true;
            }
            return false;
        } */
    }
}
