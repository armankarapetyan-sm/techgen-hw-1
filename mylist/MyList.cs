namespace mylist;

public class MyList
{
    private int[] _items;
    private int _count;

    private int _a;

    public int A
    {
        get { return _a; }
        set
        {
            if (value < 0)
            {
                _a = 0;
            }

            if (value > 100)
            {
                _a = 99;
            }

            _a = value;
        }
    }


    public int this[int index]
    {
        get
        {
            return _items[index];
        }
        set
        {
            _items[index] = value;
        }
    }

    public MyList(int capacity = 4)
    {
        A = 1;
        _items = new int[capacity];
        _count = 0;
    }


    public int GetCount()
    {
        A = 5;
        return _count;
    }

    public void Add(int item)
    {
        if (_count == _items.Length)
        {
            Grow();
        }

        _items[_count++] = item;
    }

    public bool Remove(int item)
    {
        var index = IndexOf(item);
        if (index == -1)
            return false;

        for (int j = index; j < _count - 1; j++)
        {
            _items[j] = _items[j + 1];
        }

        _items[--_count] = 0;
        return true;
    }

    public bool TryGet(int index, out int item)
    {
        if (index < 0 || index >= _count)
        {
            item = 0;
            return false;
        }

        item = _items[index];
        return true;
    }

    public int IndexOf(int item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_items[i] == item)
                return i;
        }

        return -1;
    }

    private void Grow()
    {
        int[] arr = new int[_items.Length * 2];
        for (int i = 0; i < _count; i++)
        {
            arr[i] = _items[i];
        }

        _items = arr;
    }
}