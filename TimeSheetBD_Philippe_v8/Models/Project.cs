using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheetBD.Models
{
    public class Project
    {
        private int projectId;
        public int ProjectId
        {
            set
            {
                if(value > 0)
                {
                    projectId = value;
                }   
            }
            get
            {
                return projectId;
            }
        }

        public Project()
        { }

        public Project(int projectId)
        {
            if (projectId > 0)
            {
                this.projectId = projectId;
            }
        }

        public override string ToString()
        {
            return "ProjectID : " + projectId + "\n";
        }
    }
}
