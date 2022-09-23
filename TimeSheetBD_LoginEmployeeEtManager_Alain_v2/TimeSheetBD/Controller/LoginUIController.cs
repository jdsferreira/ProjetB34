using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSheetBD.ImpDao;
using TimeSheetBD.Model;

namespace TimeSheetBD.Controller
{
    public class LoginUIController
    {
        public LoginUIController()
        { }

        LoginUIDAO loginDAO = new LoginUIDAO();
        public Employee GetAnEmployee(Employee employee)
        {
            return loginDAO.findByLoginAndPassword(employee);
        }
    }
}
