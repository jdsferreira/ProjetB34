using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
    public class Employee
    {
        public enum EmployeeType
        {
            PRODUCTION,
            EXPLOITATION,
            ADMINISTRATION
        }

        private int employeeID;
        private EmployeeType employeeType;
        private TimeCard timeCard;

        public Employee()
        {

        }

        public Employee(int employeeID, TimeCard timeCard) : this(employeeID)
        {
            this.timeCard = timeCard;
        }
        public Employee(int employeeID)
        {
            this.employeeID = employeeID;
            updateEmployeeType();

        }

        public TimeCard TimeCard { get; set; }
        public int EmployeeID
        {
            get { return employeeID; }
            set
            {
                if (employeeType > 0)
                {
                    employeeID = value;
                }
                updateEmployeeType();
            }
        }

        public EmployeeType getEmployeeType()
        {
            return employeeType;
        }

        private void updateEmployeeType()
        {
            if (employeeID < 1000)
            {
                employeeType = EmployeeType.ADMINISTRATION;
            }
            else if (employeeID >= 1000 && employeeID < 2000)
            {
                employeeType = EmployeeType.PRODUCTION;
            }
            else
            {
                employeeType = EmployeeType.EXPLOITATION;
            }
        }
    }
}
