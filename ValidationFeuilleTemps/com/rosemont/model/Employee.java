package com.rosemont.model;
public class Employee {

    public enum EmployeeType {
        NORMAL,
        ADMINISTRATION
    }
    // Cree par Philippe (temporaire pour tester ma methode)
    private double workHours;

    // Cree par Philippe (temporaire pour tester ma methode)
    public double getWorkHours() {
        return workHours;
    }

    // Cree par Philippe (temporaire pour tester ma methode)
    public void setWorkHours(double workHours) {
        this.workHours = workHours;
    }

    private int employeeID;
    private EmployeeType employeeType;
    private TimeCard timeCard;
    public Employee()
    {}
    public Employee(int employeeID, TimeCard timeCard) {
        this(employeeID);
        this.timeCard = timeCard;
    }
    public Employee(int employeeID)
    {
        this.employeeType = EmployeeType.NORMAL;
        this.employeeID = employeeID;
        if(this.employeeID < 1000)
        {
            employeeType = EmployeeType.ADMINISTRATION;
        }
    }

    public TimeCard getTimeCard() {
        return timeCard;
    }
    public void setTimeCard(TimeCard timeCard) {
        this.timeCard = timeCard;
    }
    public void setEmployeeId(int employeeID)
    {
        if(employeeID > 0)
        {
            this.employeeID = employeeID;
        }
    }
    public int getEmployeeId()
    {
        return employeeID;
    }

    public void setEmployeeType(EmployeeType employeeType)
    {
        if(this.getEmployeeId() < 1000 && this.employeeType == EmployeeType.ADMINISTRATION)
        {
            employeeType = EmployeeType.ADMINISTRATION;
        }

        if(this.getEmployeeId() < 1000 && this.employeeType == EmployeeType.NORMAL)
        {
            employeeType = EmployeeType.NORMAL;
        }
    }
    public EmployeeType getEmployeeType() {
        return employeeType;
    }


}
