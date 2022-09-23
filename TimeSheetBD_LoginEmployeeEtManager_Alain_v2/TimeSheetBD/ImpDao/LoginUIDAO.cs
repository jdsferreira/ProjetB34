using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using TimeSheetBD.Model;

namespace TimeSheetBD.ImpDao
{
    public class LoginUIDAO
    {
        private MySqlConnection connection = ConnectionFactory.getConnection();

        public LoginUIDAO()
        { }

        /*
        * Méthode qui sert à s'asurer que le login et le mot de passe existent.
        */

        
        public Employee findByLoginAndPassword(Employee employee)
        {
            Employee emp = null;
            try
            {
                connection.Open();
                string query = "SELECT employeeId, firstName, lastName, address, login, gender, password, role FROM Employee" +
                               " WHERE login = @login, password = SHA1(@password)";

                //SELECT id FROM utilisateur WHERE login = 'alphonse' AND password = MD5('secret');

                MySqlCommand command = connection.CreateCommand();
                command.CommandText = query;
                MySqlParameter employeeidParam = new MySqlParameter("@employeeId", employee.EmployeeId);
                MySqlParameter firstNameParam = new MySqlParameter("@firstName", employee.FirstName);
                MySqlParameter lastNameParam = new MySqlParameter("@lastName", employee.LastName);
                MySqlParameter addressParam = new MySqlParameter("@address", employee.Address);
                MySqlParameter genderParam = new MySqlParameter("@gender", employee.Gender);
                MySqlParameter loginParam = new MySqlParameter("@login", employee.Login);
                MySqlParameter passwordParam = new MySqlParameter("@password", employee.Password);
                MySqlParameter roleParam = new MySqlParameter("@role", employee.Role);

                command.Parameters.Add(employeeidParam);
                command.Parameters.Add(firstNameParam);
                command.Parameters.Add(lastNameParam);
                command.Parameters.Add(addressParam);
                command.Parameters.Add(genderParam);
                command.Parameters.Add(loginParam);
                command.Parameters.Add(passwordParam);
                command.Parameters.Add(roleParam);
                               
                MySqlDataReader cursor = command.ExecuteReader();
                if (cursor.Read())
                {
                    emp = new Employee()
                    {                        
                        EmployeeId = cursor.GetInt32(0),
                        FirstName = cursor.GetString(1),
                        LastName = cursor.GetString(2),
                        Address = cursor.GetString(3),
                        Gender = cursor.GetChar(4),
                        Login = cursor.GetString(5),
                        Password = cursor.GetString(6),
                        Role = cursor.GetString(7),

                    };
                }
                connection.Close();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return emp;
        }
    }
}
