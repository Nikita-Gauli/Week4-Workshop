using System;

namespace Week4_Workshop
{
    internal enum DayType
    {
        Weekday,
        Weekend
    }

    internal record Book(string title, string author, double price);
}
