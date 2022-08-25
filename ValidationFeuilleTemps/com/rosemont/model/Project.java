package com.rosemont.model;

public class Project {

    public enum ProjectType {
        TELETRAVAIL, BUREAU
    }
    private int projectId;
    private ProjectType projectType;         //Type du projet : énumération de type ProjectType

    public Project()
    {}

    public Project(int projectId)
    {
        this.projectType = ProjectType.BUREAU;
        this.projectId = projectId;
        if(this.projectId > 900)
        {
            this.projectType = ProjectType.TELETRAVAIL;
        }
    }

    public void setProjectId(int projectID)
    {
        if(projectId > 0)
        {
            this.projectId = projectID;
        }
    }
    public int getProjectId()
    {
        return projectId;
    }

    public void setProjectType(ProjectType projectType)
    {
        /*
         * On s'assure que le type du projet soit compatible avec le code de ce dernier.
         * S'il s'agit d'un code inférieur à 900, le projet doit être de type télétravail,
         * sinon, on rejette la modification
         *
         * On procède de façon analogue pour les code de projets supérieurs ou égaux à 900
         */

        if(projectId > 900 && projectType == ProjectType.TELETRAVAIL)
        {
            projectType = ProjectType.TELETRAVAIL;
        }

        if(projectId <= 900 && projectType == ProjectType.BUREAU)
        {
            projectType = ProjectType.BUREAU;
        }
    }
    public ProjectType getProjectType()
    {
        return projectType;
    }
}
