using P02_SalesDatabase.Data;

namespace P02_SalesDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SalesContext context = new SalesContext();
            Console.WriteLine("SalesDatabase ready.");
        }
    }
}
