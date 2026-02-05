using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace coloreeeesssss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                ConsoleColor[] colores = {
                ConsoleColor.Black, ConsoleColor.DarkBlue,
                ConsoleColor.Blue, ConsoleColor.Red,
                ConsoleColor.Magenta , ConsoleColor.Cyan};

                Random random = new Random();
                int numero_random = 0;

                numero_random = random.Next(0, colores.Length);

                Console.ForegroundColor = colores[numero_random];

                Console.WriteLine("wjfnewejieqj" +
                    "\nkjwbjhkjwefkwecl" +
                    "\nqfhiwreudjjlweifiwe" +
                    "\nlksnkvlfjernwewkfrg" +
                    "\nlskdrkvnoefkierhfem" +
                    "\nashrgkerwknafknelewjkn" +
                    "\nljbernlkefnwrbfksner" +
                    "\nsjknsdnerhkbkjncjkn" +
                    "\nsjnvvktejerkfoiifwek" +
                    "\ndhgkrefewhfuesg" +
                    "\nsdhfuerjcshuoihi" +
                    "\nlsiihou43jcmkn" +
                    "\njasheiu43hfkjb" +
                    "\nkrreulgkergkjr");

                Thread.Sleep(1000);
            }    }
    }
}
