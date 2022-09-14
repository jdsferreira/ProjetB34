using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
    public class Project
    {
        public enum ProjectType
        {

            TELEWORK,
            OFFICE,
            HOLIDAY,
            SICK_LEAVE
        }
        private int projectId;
        public int ProjectId
        {
            set
            {
                projectId = value;
                updateProjectType();
            }
            get
            {
                return projectId;
            }
        }
        private int duration;
        public int Duration
        {
            set
            {
                duration = value;
            }

            get
            {
                return duration;
            }

        }
        private ProjectType projectType;         //Type du projet : énumération de type ProjectType
        public ProjectType TypeOfProject
        {
            get{
                return projectType;
            }
}

        public Project()
        { }

        public Project(int projectId, int duration)
        {
            if (projectId > 0 && duration > 0)
            {
                this.projectId = projectId;
                this.duration = duration;
                //Mise à jour automatique du type de projet
                updateProjectType();
            }

        }



        /*
         * Cette méthode est une méthode interne qui permet de mettre à jour le type d'un projet
         * à chaque modifiaction du code de ce dernier.
         */
        private void updateProjectType()
        {
            if (projectId == 999)
            {
                projectType = ProjectType.SICK_LEAVE;
            }
            else if (projectId == 998)
            {
                projectType = ProjectType.HOLIDAY;
            }
            else if (projectId > 900)
            {
                projectType = ProjectType.TELEWORK;
            }
            else
            {
                projectType = ProjectType.OFFICE;
            }

        }

        public override string ToString()
        {
            return "ProjectID : " + projectId + ", Duration : " + duration + "\n" + 
                ", Type : " + projectType;
        }
    }
}
