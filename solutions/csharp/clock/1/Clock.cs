using System;

public class Clock : IEquatable<Clock>
{
    private const int MinutesPerDay = 24 * 60;

    private readonly int _totalMinutes;  // хвилини від півночі: 0..1439

    public Clock(int hours, int minutes)
    {
        int total = (hours * 60 + minutes) % MinutesPerDay;
        _totalMinutes = total < 0 ? total + MinutesPerDay : total;
    }

    public int Hours => _totalMinutes / 60;

    public int Minutes => _totalMinutes % 60;

    public Clock Add(int minutesToAdd) =>
        new Clock(0, _totalMinutes + minutesToAdd % MinutesPerDay);

    public Clock Subtract(int minutesToSubtract) =>
        new Clock(0, _totalMinutes - minutesToSubtract % MinutesPerDay);

    public bool Equals(Clock? other) =>
        other is not null && _totalMinutes == other._totalMinutes;

    public override bool Equals(object? obj) => Equals(obj as Clock);

    public override int GetHashCode() => _totalMinutes;

    public override string ToString() => $"{Hours:D2}:{Minutes:D2}";
}