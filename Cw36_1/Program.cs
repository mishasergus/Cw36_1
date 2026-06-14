namespace Cw36_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var sw = new AppContext())
            {
                sw.Database.EnsureDeleted();
                sw.Database.EnsureCreated();
                Console.WriteLine(423);
            }
        }
    }
}
