using System;

namespace Model
{
    public class TimeCard
    {
        /*
         * daysOfWeek est tableau des 7 entrées de la carte de l'employé. Chacune de ces entrée correspond
         * à un jour de la semaine courante
         */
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