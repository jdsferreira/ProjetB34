using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheetBD.Utils
{
    public class DateUtils
    {
        public static bool isBusinessDay(DateTime date)
        {
            DayOfWeek dayOfWeek = date.DayOfWeek;
            return dayOfWeek != DayOfWeek.Saturday && dayOfWeek != DayOfWeek.Sunday;
        }

        public bool isHoliDay(DateTime date)
        {
            DateTime[] holiDaysDate = {
                new DateTime(2022, 1, 1),
                new DateTime(2022, 4, 15),
                new DateTime(2022, 4, 18),
                new DateTime(2022, 5, 23),
                new DateTime(2022, 6, 24),
                new DateTime(2022, 7, 1),
                new DateTime(2022, 8, 1),
                new DateTime(2022, 9, 5),
                new DateTime(2022, 9, 30),
                new DateTime(2022, 10, 10),
                new DateTime(2022, 11, 11),
                new DateTime(2022, 12, 25),
                new DateTime(2022, 12, 26)
            };
            /*
            * Pour comparer 2 dates, on peut uitliser la méthode static  int Compare (DateTime d1, DateTime d2).
            * Cette méthode renvoie un entier :
            * < 0 si d1 précède chronologiquement d2
            * == 0 si d1 et d2 représentent la même date
            * > 0 si d2 précède chronologiquement d1
            */
            foreach (DateTime holidayDate in holiDaysDate)
            {
                if (DateTime.Compare(date, holidayDate) == 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
