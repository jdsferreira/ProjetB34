using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace TimeSheetBD.Models
{
    public class EmployeeDao
    {
        private MySqlConnection connection = ConnectionFactory.getConnection();

        public EmployeeDao()
        {}

        /*
         * Méthode dans le DAO utilisée au niveau du contrôleur pour la mise à jour du mot de passe d'un employé  
         */
        public void update(Employee employee)
        {
            try
            {
                connection.Open();
                string query = "UPDATE Employee SET password = @password" +
                               " WHERE login = @login";
                MySqlCommand command = connection.CreateCommand();
                command.CommandText = query;
                MySqlParameter loginParam = new MySqlParameter("@login", employee.Login);
                MySqlParameter passwordParam = new MySqlParameter("@password", employee.Password);
                command.Parameters.Add(loginParam);
                command.Parameters.Add(passwordParam);
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        /*
        * Méthode qui sert à s'asurer que le login existe avant de mettre à jour du mot de passe d'un employé.
        */
        public Employee findByLogin(String login, String password)
        {
            Employee emp = null;
            try
            {
                connection.Open();
                string query = "SELECT * FROM Employee" +
                               " WHERE login = @login AND password = @password";
                MySqlCommand command = connection.CreateCommand();
                command.CommandText = query;
                MySqlParameter loginParam = new MySqlParameter("@login", login);
                MySqlParameter passwordParam = new MySqlParameter("@password", password);
                command.Parameters.Add(loginParam);
                command.Parameters.Add(passwordParam);
                MySqlDataReader cursor = command.ExecuteReader();
                if (cursor.Read())
                {
                    emp = new Employee()
                    {
                        EmployeeID = cursor.GetInt32(0),
                        FirstName = cursor.GetString(1),
                        LastName = cursor.GetString(2),
                        Address = cursor.GetString(3),
                        Gender = cursor.GetChar(4),
                        Login = cursor.GetString(5),
                        Password = cursor.GetString(6),
                        //Role = cursor.GetString(7) // Impossible d'ajouter cette ligne sans que cela cause une exception ; à investiguer 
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