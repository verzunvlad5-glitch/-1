using System;

public class CircularBuffer<T>
{
    private readonly T[] _items;
    private int _head;   // індекс найстарішого елемента
    private int _count;  // кількість зайнятих комірок

    public CircularBuffer(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _items = new T[capacity];
    }

    public T Read()
    {
        if (_count == 0)
            throw new InvalidOperationException("Buffer is empty.");

        T value = _items[_head];
        _items[_head] = default!;   // звільняємо посилання
        _head = (_head + 1) % _items.Length;
        _count--;

        return value;
    }

    public void Write(T value)
    {
        if (_count == _items.Length)
            throw new InvalidOperationException("Buffer is full.");

        int tail = (_head + _count) % _items.Length;
        _items[tail] = value;
        _count++;
    }

    public void Overwrite(T value)
    {
        if (_count < _items.Length)
        {
            Write(value);
            return;
        }

        _items[_head] = value;                 // замінюємо найстаріший елемент
        _head = (_head + 1) % _items.Length;   // тепер найстаріший наступний
    }

    public void Clear()
    {
        Array.Clear(_items, 0, _items.Length);
        _head = 0;
        _count = 0;
    }
}