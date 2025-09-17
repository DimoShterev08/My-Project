namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] array = new int[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                array[i] = rnd.Next(1, 101);
            }
            foreach (int i in array)
            {
                Console.Write(i + " ");
            }
        }
    }
}
