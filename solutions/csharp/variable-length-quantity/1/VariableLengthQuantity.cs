using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            var bytes = new Stack<uint>();

            // Молодші 7 бітів - останній байт, біт №7 нульовий
            bytes.Push(number & 0x7F);

            // Решта груп по 7 бітів отримують встановлений біт №7
            for (uint rest = number >> 7; rest > 0; rest >>= 7)
                bytes.Push((rest & 0x7F) | 0x80);

            result.AddRange(bytes);  // стек віддає байти від старшого до молодшого
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint value = 0;
        bool incomplete = false;

        foreach (uint b in bytes)
        {
            // Перевіряємо, що після зсуву число не вийде за 32 біти
            if (value > (uint.MaxValue >> 7))
                throw new InvalidOperationException("Value exceeds 32 bits.");

            value = (value << 7) | (b & 0x7F);
            incomplete = (b & 0x80) != 0;

            if (!incomplete)
            {
                result.Add(value);
                value = 0;
            }
        }

        if (incomplete)
            throw new InvalidOperationException("Incomplete sequence.");

        return result.ToArray();
    }
}