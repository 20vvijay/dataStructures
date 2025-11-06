namespace dataStructures;
using System.Collections;
class Program
{
    static void Main(string[] args)
    {
        List birds = new List();
        birds.Add("owl");
        birds.Add("pigeon");
        birds.Add("hummingbird");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Bird {i}: {birds.GetElement(i)}");
        }

        birds.Remove();
        birds.RemoveFrom(0);
        Console.WriteLine(birds.GetElement(0));
    }

    static void Array()
    {
        object[,] array1 = new object[3, 3];
        object[,] array2 = new object[,] { { "hi", "what", "five" }, { 3, 4, 7 }, { 0, 5, 2 } };

        for (int b = 0; b < 3; b++)
        {

            object c = array2[b, 0];
        }

        foreach (string a in array2.OfType<string>())
        {
            Console.WriteLine(a.GetType());
            Console.WriteLine(a);
        }
    }
}

public class List(int n = 20)
{
    private object[] _items = new object[n];
    private int _endOfList = -1;

    public void Add(object item)
    {
        if (_endOfList == _items.Length)
        {
            Console.WriteLine("Error: cannot add an item as list is full.");
        }
        else
        {
            _endOfList ++;
            _items[_endOfList] = item;
        }
    }

    public void Remove()
    {
        if (_endOfList == -1)
        {
            Console.WriteLine("Error: cannot remove an item as list is empty.");
        }
        else
        {
            _endOfList --;
        }
    }

    public void RemoveFrom(int position)
    {
        if (position <=_endOfList && position > -1)
        {
            for (int i = position; i < _endOfList; i++)
            {
                _items[i] = _items[i + 1];
            }

            _endOfList--;
        }
        else
        {
            Console.WriteLine($"Error: position {position} is invalid");
        }
    }

    public object? GetElement(int position)
    {
        if (position <= _endOfList && position > -1)
        {
            return _items[position];
        }
        else
        {
            Console.WriteLine($"Error: position {position} is invalid");
            return null;
        }
    }

}