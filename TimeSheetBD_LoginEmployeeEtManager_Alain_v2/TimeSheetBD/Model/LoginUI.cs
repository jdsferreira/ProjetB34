using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheetBD.Model
{
    public class LoginUI
    {
       
        private string login;
        public string Login
        {
            set
            {
                login = value;
            }
            get
            {
                return login;
            }
        }

        private string password;
        public string Password
        {
            set
            {
                password = value;
            }
            get
            {
                return password;
            }
        }


    }
}
