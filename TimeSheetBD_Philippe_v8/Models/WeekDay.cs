using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheetBD.Models
{
    public class WeekDay
    {
        //Attribut de type Date qui indique la date du jour
        private DateTime dayDate;
        public DateTime DayDate
        {
            set
            {
                dayDate = value;
            }
            get
            {
                return dayDate;
            }
        }
        HashSet<ProjectTimeEntry> listProjectTimeEntries;
        public WeekDay()
        {
            listProjectTimeEntries = new HashSet<ProjectTimeEntry>();
        }
        public WeekDay(DateTime dayDate)
        {
            this.dayDate = dayDate;
        }


  


        /*
         * Cette méthode vérifie si le jour courant est un jour férié. Pour cela, elle utilise 
         * méthode statique CompateTo() de la classe DateTime.
         * 
         */
        
    }
}
