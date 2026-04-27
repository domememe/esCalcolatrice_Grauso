using System.IO;
namespace esCalcolatrice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine(new Calcolatrice().dividi(7, 1));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Operazione conclusa");
            }
        }
    }
}
