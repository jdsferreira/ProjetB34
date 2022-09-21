using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSheetBD.Model;

namespace TimeSheetBD.Controller
{
    public class ProjectController
    {
        ProjectDAO projectDao = new ProjectDAO();

        public List<Project> getProjectList()
        {
            return projectDao.findAll();
        }

        public Project getProject(int projectId)
        {
            return projectDao.findById(projectId);
        }


        public void createProject(Project project)
        {
            projectDao.create(project);
        }

        public void updateProject(Project project)
        {
            projectDao.update(project);
        }

        public void deleteProject(int projectId)
        {
            projectDao.delete(projectId);
        }

        public bool projectExist(int projectId)
        {
            return projectDao.findById(projectId) != null;
        }

    }
}
