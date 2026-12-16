namespace DllExplorer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           string path = Console.ReadLine();
           var core = new DllExplorer.Core.Core();
           var classes = core.LoadDll(path);

        }
    }
}