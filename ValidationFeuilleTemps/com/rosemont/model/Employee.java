package com.rosemont.model;
public class Employee {

    public enum EmployeeType {
        NORMAL,
        ADMINISTRATION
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
        this.employeeID = employeeID;
        updateEmployeeType();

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
        updateEmployeeType();
    }
    public int getEmployeeId()
    {
        return employeeID;
    }

    public void setEmployeeType(EmployeeType employeeType)
    {
        if(employeeID < 1000 && this.employeeType == EmployeeType.ADMINISTRATION)
        {
            employeeType = EmployeeType.ADMINISTRATION;
        }

        if(this.getEmployeeId() < 1000 && this.employeeType == EmployeeType.NORMAL)
        {
            employeeType = EmployeeType.NORMAL;
        }
    }

    public EmployeeType getEmployeeType()
    {
        return employeeType;
    }

    public boolean isNormalEmployee()
    {
        return this.employeeType == EmployeeType.NORMAL;
    }
    private void updateEmployeeType()
    {
        if(this.employeeID < 1000)
        {
            employeeType = EmployeeType.ADMINISTRATION;
        }else
        {
            employeeType = EmployeeType.NORMAL;
        }
    }

    @Override
    public String toString() {
        return "Employee : \n" +
                "employeeID=" + employeeID +
                ", employeeType=" + employeeType +
                "\nCarte de temps : \n" + timeCard +
                '\n';
    }
}
