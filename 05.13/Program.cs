namespace _05._13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Aligatorok> all = FileManager.ReadFile("aligators.txt");
            Model model = new Model("aligators.txt");


            foreach (Aligatorok item in all)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"Aligatorok szama: {model.Count()}");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine(model.CountThree());
            Console.WriteLine("----------------------------------------------------------------------");

        }

    }
}

