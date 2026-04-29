namespace project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> names = new Stack<string>();
            int user = 0;

            while (user != 5)
            {
                Console.WriteLine("\n1.Add string");
                Console.WriteLine("2.print string");
                Console.WriteLine("3.Delete last element");
                Console.WriteLine("4.show all elements");
                Console.WriteLine("5.exit");
                Console.WriteLine("please choose one of these choices");

                user = Convert.ToInt32(Console.ReadLine());

                if (user == 1)
                {
                    Console.WriteLine("please write 5 names");
                    for (int i = 0; i < 5; i++)
                    {
                        string name = Console.ReadLine();
                        names.Push(name);
                    }
                }
                else if (user == 2)
                {
                    if (names.Count > 0)
                        Console.WriteLine(names.Peek());
                    else
                        Console.WriteLine("Stack is empty");
                }
                else if (user == 3)
                {
                    if (names.Count > 0)
                        Console.WriteLine("Deleted: " + names.Pop());
                    else
                        Console.WriteLine("Nothing to delete");
                }
                else if (user == 4)
                {
                    if (names.Count > 0)
                    {
                        foreach (var name in names)
                        {
                            Console.WriteLine(name);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Stack is empty");
                    }
                }
            }
        }
    }
}
