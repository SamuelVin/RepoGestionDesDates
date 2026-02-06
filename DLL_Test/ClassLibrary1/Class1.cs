using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Class1
    {
        
        public static bool IsBissextile(int year)
        {
            bool isBissextile = false;
            if (year%4 == 0)
            {
                isBissextile = true;
                if (year % 100 == 0)
                {
                    isBissextile = false;
                    if (year % 400 == 0)
                    {
                        isBissextile = true;
                    }
                }
            }
            
            return isBissextile;
        }

        public static int ReturnAmountOfDay(int month, int day, int year)
        {
            // Second month = february 28-29
            List<int> months = new List<int> { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            int dayOfYear = 0;
            int counter = 1;

            while(counter <= month-1)
            {
                dayOfYear += months[counter-1];
                counter++;
            }
            if(month>2 && IsBissextile(year))
            {
                dayOfYear += 1;
            }
            dayOfYear += day;
            
            return dayOfYear;
        }
    }
}
