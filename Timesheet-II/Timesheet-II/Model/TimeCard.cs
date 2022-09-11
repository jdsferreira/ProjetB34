using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
    public class TimeCard
    {
        private WeekDay[] daysOfWeek;
        public WeekDay[] DaysOfWeek
        {
            set
            {
                daysOfWeek = value;
            }
            get
            {
                return daysOfWeek;
            }
        }

        public TimeCard()
        { }
        public TimeCard(WeekDay[] daysOfWeek)
        {
            this.daysOfWeek = daysOfWeek;
        }

        /*public WeekDay[] getDaysOfWeek()
        {
            return daysOfWeek;
        }*/


        public override string ToString()
        {
            string output = "";
            foreach (WeekDay weekDay in daysOfWeek)
                output += weekDay.ToString();
            return output + "\n";
        }
    }
}

