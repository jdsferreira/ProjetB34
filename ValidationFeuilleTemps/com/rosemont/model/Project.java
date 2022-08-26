package com.rosemont.model;

public class Project {

    public enum ProjectType {
        TELETRAVAIL, BUREAU
    }
    private int projectId;
    private int duration;
    private ProjectType projectType;         //Type du projet : énumération de type ProjectType

    public Project()
    {}

    public Project(int projectId, int duration)
    {
        if(projectId > 0 && duration > 0)
        {
            this.projectId = projectId;
            this.duration = duration;
            updateProjectType();
        }

    }

    public void setProjectId(int projectId)
    {
        if(projectId > 0)
        {
            this.projectId = projectId;
            updateProjectType();
        }
    }
    public int getProjectId()
    {
        return projectId;
    }


    private void updateProjectType()
    {
        //. Les codes de projet supérieurs à 900 sont des codes de télétravail
        if(projectId <= 900) {
            projectType = ProjectType.BUREAU;
        }else
        {
            projectType = ProjectType.TELETRAVAIL;
        }

    }

    /*public void setProjectType(ProjectType projectType)
    {
        /*
         * On s'assure que le type du projet soit compatible avec le code de ce dernier.
         * S'il s'agit d'un code inférieur à 900, le projet doit être de type télétravail,
         * sinon, on rejette la modification
         *
         * On procède de façon analogue pour les code de projets supérieurs ou égaux à 900


        if(projectId > 900 && projectType == ProjectType.TELETRAVAIL)
        {
            projectType = ProjectType.TELETRAVAIL;
        }

        if(projectId <= 900 && projectType == ProjectType.BUREAU)
        {
            projectType = ProjectType.BUREAU;
        }
    }*/

    public ProjectType getProjectType()
    {
        return projectType;
    }

    public void setDuration(int duration)
    {
        if(duration > 0)
        {
            this.duration = duration;
            updateProjectType();
        }
    }

    public long getDuration()
    {
        return duration;
    }

    @Override
    public String toString() {
        return "Project{" +
                "projectId=" + projectId +
                ", duration=" + duration +
                ", projectType=" + projectType +
                '}';
    }
}
