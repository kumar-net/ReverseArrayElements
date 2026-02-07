namespace ReverseArrayElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 3, 4, 5 };
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }
            Array.Reverse(a);
            Console.WriteLine(" ");//Here we are reversing an array using .reverse method
            Console.WriteLine("Reversed Array ");
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.ReadLine();
        }
    }
}
