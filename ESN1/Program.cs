namespace ESN1
{

    internal class Program
    {
        static string Acronimo(string n)
        {
            string a = "";

            for (int i = 0; i < n.Length; i++)
            {
                if (i == 0)
                {
                    a = a + n[i];
                }
                else if (n[i - 1] == ' ')
                {
                    a = a + n[i];
                }
            }

            return a;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Es 1");

            string n, acronimoFin;

            Console.Write("Dimmi il nome di un nte: ");

            n = Console.ReadLine();

            acronimoFin = Acronimo(n);

            Console.WriteLine(acronimoFin.ToUpper());
        }
    }

}
