using System.ComponentModel.Design;
using static System.Net.Mime.MediaTypeNames;

namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // her udskriver menu.
            Console.WriteLine(Tekst());
            Console.WriteLine(Udskrivning());
            Console.WriteLine("Resultatet af Summen er: " + Summen());
            Console.WriteLine("Resultatet af Subtraktion er: " + Subtraktion());
            Console.WriteLine("Resultatet af Multiplikation er: " + Multiplikaton());
            Console.WriteLine("Resultatet er: " + MultiApp(2,2));
            Console.WriteLine(Brugeren());
            Console.ReadKey();
        }
        // her har jeg lavet en return string
        private static string Tekst()
        {
            return "Hello world!";
        }

        private static string Udskrivning()
        {
            string text;

            Console.WriteLine("Skriv noget: ");
                text = Console.ReadLine();
            return text;
        }

        private static int Summen()
        {
            
            Console.WriteLine("Indtast tal 1:");
            int tal1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 2:");
            int tal2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 3:");
            int tal3 = Convert.ToInt32(Console.ReadLine());

            int resutls = tal1 + tal2 + tal3;

            return resutls;


        }
        private static int Subtraktion()
        {

            Console.WriteLine("Indtast tal 1:");
            int tal1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 2:");
            int tal2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 3:");
            int tal3 = Convert.ToInt32(Console.ReadLine());

            int resutls = tal1 - tal2 - tal3;

            return resutls;


        }

        private static int Multiplikaton()
        {

            Console.WriteLine("Indtast tal 1:");
            int tal1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 2:");
            int tal2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 3:");
            int tal3 = Convert.ToInt32(Console.ReadLine());

            int resutls = tal1 * tal2 * tal3;

            return resutls;
        }

        // her har jeg lavet med pramatier værdi og så ratuner dem.
        private static int MultiApp(int num1, int num2)
        {

            Console.WriteLine("Indtast tal 1:");
            int tal1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 2:");
            int tal2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Indtast tal 3:");
            int tal3 = Convert.ToInt32(Console.ReadLine());

            
            int resultsnum = num1 + num2;

            int resutls = tal1 * tal2 * tal3 / resultsnum;

            return resutls;
        }
        private static string Brugeren()
        {

                Console.WriteLine("Indtast dit navn: ");
                string navn = Console.ReadLine();

                Console.WriteLine("Indtaste din alder: ");
                int alder = Convert.ToInt32(Console.ReadLine());



                if (alder <= 1)
                {
                    Console.WriteLine("Du er nyfødt");

                }
                else if (alder <= 3)
                {
                    Console.WriteLine("Du er i dagpleje eller vuggestue");
                }

                else if (alder <= 5)
                {
                    Console.WriteLine("Du er i børnehave");
                    

                }
                else if (alder <= 18)
                {
                    Console.WriteLine("Du går i skole");


                }
                else{
                    Console.WriteLine("indtaste fejl!");
                }
                

                return Brugeren();

        }




    }
    

}
