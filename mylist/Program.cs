namespace mylist;

class Program
{
    static void Main(string[] args)
    {
        MyList list = new MyList();
        for (int i = 0; i < 10; i++)
        {
            var number = Random.Shared.Next(1, 100);
            list.Add(number);
        }
        
        
        for (int i = 0; i < list.GetCount(); i++)
        {
            if (list.TryGet(i, out var item))
            {
                Console.Write($"{item}");
            }

            Console.Write(' ');
        }
        
    }
}