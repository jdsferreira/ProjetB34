using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.model
{
    public class TimeCard
    {
        private DayOfWeek[] daysOfWeek;

        public TimeCard()
        { }
        public TimeCard(DayOfWeek[] daysOfWeek)
        {
            this.daysOfWeek = daysOfWeek;
        }

        public DayOfWeek[] getDaysOfWeek()
        {
            return daysOfWeek;
        }

        public void setDaysOfWeek(DayOfWeek[] daysOfWeek)
        {
            this.daysOfWeek = daysOfWeek;
        }
    }
}
