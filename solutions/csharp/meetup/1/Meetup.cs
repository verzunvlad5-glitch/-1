using System;

public enum Schedule
{
    Teenth,
    First,
    Second,
    Third,
    Fourth,
    Last
}

public class Meetup
{
    private readonly int _month;
    private readonly int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        // Перший можливий день семиденного проміжку, в якому шукаємо
        int startDay = schedule switch
        {
            Schedule.First => 1,
            Schedule.Second => 8,
            Schedule.Third => 15,
            Schedule.Fourth => 22,
            Schedule.Teenth => 13,
            Schedule.Last => DateTime.DaysInMonth(_year, _month) - 6,
            _ => throw new ArgumentOutOfRangeException(nameof(schedule))
        };

        var start = new DateTime(_year, _month, startDay);
        int offset = ((int)dayOfWeek - (int)start.DayOfWeek + 7) % 7;

        return start.AddDays(offset);
    }
}