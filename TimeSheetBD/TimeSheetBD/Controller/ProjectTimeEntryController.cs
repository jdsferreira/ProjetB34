using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSheetBD.Model;

namespace TimeSheetBD.Controller
{
    public class ProjectTimeEntryController
    {
        ProjectTimeEntryDao projectTimeEntryDao = new ProjectTimeEntryDao();

        public List<ProjectTimeEntry> getProjectTimeEntryList()
        {
            return projectTimeEntryDao.findAll();
        }

        public List<ProjectTimeEntry> getProjectListByEmployeeIdAndDate(int employeeId, DateTime date)
        {
            List<ProjectTimeEntry> projectList =  projectTimeEntryDao.findAll();
            List<ProjectTimeEntry> projectListByIdEmployeeAndDate = new List<ProjectTimeEntry>();
            foreach(var projectTimeEntry in projectList)
            {
                if(projectTimeEntry.Employee.EmployeeId == employeeId && projectTimeEntry.Date == date)
                {
                    projectListByIdEmployeeAndDate.Add(projectTimeEntry);
                }
            }


            return projectListByIdEmployeeAndDate;

        }

        public ProjectTimeEntry getProjectTimeEntry(int entryId)
        {
            return projectTimeEntryDao.findById(entryId);
        }

        public void createProjectTimeEntry(ProjectTimeEntry projectTimeEntry)
        {
            projectTimeEntryDao.create(projectTimeEntry);
        }

        public void updateProjectTimeEntry(ProjectTimeEntry projectTimeEntry)
        {
            projectTimeEntryDao.update(projectTimeEntry);
        }

        public void deleteProjectTimeEntry(int entryId)
        {
            projectTimeEntryDao.delete(entryId);
        }

        public List<ProjectTimeEntry> getProjectListByEmployeeId(int employeeId)
        {
            List<ProjectTimeEntry> projectList = projectTimeEntryDao.findAll();
            List<ProjectTimeEntry> projectListByIdEmployee = new List<ProjectTimeEntry>();
            foreach (var projectTimeEntry in projectList)
            {
                if (projectTimeEntry.Employee.EmployeeId == employeeId)
                {
                    projectListByIdEmployee.Add(projectTimeEntry);
                }
            }
            return projectListByIdEmployee;
        }


    }


}
