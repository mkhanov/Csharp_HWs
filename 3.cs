using System;

public class MyList<T>
{
    private T[] buffer;
    private int size;
    private int capacity;
    
    public MyList()
    {
        capacity = 4;
        buffer = new T[capacity];
        size = 0;
    }

    public MyList(int cap)
    {
        if (cap < 0) 
            throw new ArgumentOutOfRangeException(nameof(cap), "Емкость не может быть отрицательной.");
            
        capacity = cap;
        buffer = new T[capacity];
        size = 0;
    }

    public int Size => size;

    public int Capacity
    {
        get => capacity;
        set
        {
            if (value < size)
            {
                throw new ArgumentOutOfRangeException(nameof(value), 
                    "Новая емкость не может быть меньше текущего количества элементов.");
            }
            
            if (value != capacity)
            {
                T[] newBuffer = new T[value];
                Array.Copy(buffer, newBuffer, size);
                buffer = newBuffer;
                capacity = value;
            }
        }
    }

    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= size)
                throw new IndexOutOfRangeException("Индекс выходит за пределы логического размера списка.");
            return buffer[idx];
        }
        set
        {
            if (idx < 0 || idx >= size)
                throw new IndexOutOfRangeException("Индекс выходит за пределы логического размера списка.");
            buffer[idx] = value;
        }
    }

    public void Add(T el)
    {
        if (size == capacity)
        {
            int newCapacity = capacity == 0 ? 4 : capacity * 2; 
            Capacity = newCapacity;
        }
        
        buffer[size] = el;
        size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= size)
            throw new IndexOutOfRangeException("Индекс выходит за пределы логического размера списка.");

        for (int i = idx; i < size - 1; i++)
        {
            buffer[i] = buffer[i + 1];
        }

        buffer[size - 1] = default;
        size--;
    }
}