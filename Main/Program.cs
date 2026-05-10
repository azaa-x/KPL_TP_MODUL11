using System;
using AljabarLibrary;

namespace Main
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Carilah akar dari persamaaan x2-3x-10 = 0");
            double[] hasil1 = Class1.AkarPersamaanKuadrat(new double[] { 1, -3, -10 });

            Console.WriteLine(
                "Hasil: {" +
                hasil1[0] + ", " +
                hasil1[1] + "}"
            );

            Console.WriteLine("Carilah hasil kuadrat dari  2x-3");
            double[] hasil2 = Class1.HasilKuadrat(new double[] { 2, -3 });

            Console.WriteLine(
                "Hasil: {" +
                hasil2[0] + ", " +
                hasil2[1] + ", " +
                hasil2[2] + "}"
            );
        }
    }
}