using System.Reflection;

namespace queues;

class Program
{
    static void Main(string[] args)
    {
        Queue<int> customers = new Queue<int>();
        for (int i = 0; i < 15; i++)
        {
            customers.Enqueue(i);
        }
        Console.WriteLine(customers.Count());
        for (int j = 0; j < 15; j++)
        {
            if (customers.Peek() % 2 == 0)
            {
                Console.WriteLine(customers.Dequeue());
            }
            else
            {
                customers.Dequeue();
            }
        }
        Console.WriteLine(customers.Count());
    }
}