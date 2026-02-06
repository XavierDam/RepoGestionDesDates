using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDesDates
{
    public class GDates
    {
        public static int GetDayNumberInYear(int day, int month, int year)
        {
            // Validation du mois
            if (month < 1 || month > 12)
                throw new ArgumentException("Le mois doit être entre 1 et 12.");

            // Nombre de jours par mois (février sera ajusté)
            int[] daysInMonth =
            {
                31, 28, 31, 30, 31, 30,
                31, 31, 30, 31, 30, 31
            };

            // Gestion année bissextile
            if (isLeapYear(year))
            {
                daysInMonth[1] = 29;  // février = index 1
            }

            // Validation du jour
            if (day < 1 || day > daysInMonth[month - 1])
                throw new ArgumentException("Le jour est invalide pour ce mois et cette année.");

            // Calcul du jour dans l’année
            int dayOfYear = day;
            for (int i = 1; i < month; i++)
            {
                dayOfYear += daysInMonth[i - 1];
            }

            return dayOfYear;
        }

        public static bool isLeapYear(int year)
        {
            return (year % 400 == 0)
                || (year % 4 == 0 && year % 100 != 0);
        }
    }

}

