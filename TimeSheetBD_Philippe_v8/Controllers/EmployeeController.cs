using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSheetBD.Models;

namespace TimeSheetBD.Controllers
{
    public class EmployeeController
    {
        public EmployeeController()
        {
        }

        EmployeeDao employeeDao = new EmployeeDao();
        public void updatePassword(Employee employee)
        {
            employeeDao.update(employee);
        }

        public Employee showAnEmployee(Employee employee)
        {
            return employeeDao.findByLogin(employee.Login, employee.Password);
        }

    }
}
