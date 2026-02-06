namespace Exercice_AQL;


// fonction qui donne le jour de l'année

public static class DayofYear(int Month, int DayOfMonth, int Year)
{
    bool leapYear = false
    int dayOfYear = 0
    int[] DayInMonth =
            {
                31,28,31,30,31,30,31,31,30,31,30,31
            };

    if (Month > 12 || Month < 1)
    {
        Console.WriteLine("Veuillez entrer un nombre entre 1 et 12 (inclus)")
    }

    if (Year % 4 == 0 and Year % 100 != 0) or(Year % 400 == 0)
        {
            DayInMonth[2] = 29
        };
    else
        {
            DayInMonth[2] = 28
        };

    for (int m = 1; m < Month; m++)
        {
            dayOfYear += daysInMonth[m - 1];
        }


    return dayOfYear
}




