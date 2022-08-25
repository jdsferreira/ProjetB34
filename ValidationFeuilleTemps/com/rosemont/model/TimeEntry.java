package com.rosemont.model;

public class TimeEntry {
    private int duration;
    private Project project;

    public TimeEntry()
    {
    }
    public TimeEntry(int duration)
    {
        this.duration = duration;
    }


    public TimeEntry(int duration, Project project)
    {
        this.duration = duration;
        this.project = project;
    }

    public int getDuration()
    {
        return duration;
    }

    public void setDuration(int duration)
    {

        this.duration = duration;
    }

    public Project getProject()
    {
        return project;
    }

    public void setProject(Project project)
    {
        this.project = project;
    }
}
