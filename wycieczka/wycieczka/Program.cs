namespace wycieczka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Liczba uczniów z klasy A: ");
            int uczA = int.Parse(Console.ReadLine());
            Console.WriteLine("Liczba uczniów z klasy B: ");
            int uczB = int.Parse(Console.ReadLine());
            int maks = nwd(uczA, uczB);
            Console.WriteLine("Maksymalny rozmiar zespołu: " + maks);
            Console.WriteLine("Liczba zespołów z klasy A: " + uczA / maks);
            Console.WriteLine("Liczba zespołów z klasy B: " + uczB / maks);
            Console.WriteLine("Łączna liczba zespołów: " + (uczA/maks+uczB/maks) );
        }
        static int nwd(int a, int b)
        {
            while (b != 0)
            {
                int reszta = a % b;
                a = b;
                b = reszta;
            }
            return a;
        }
    }
}
