using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AljabarLibrary
{
    public class Class1
    {
        public static double[] AkarPersamaanKuadrat(double[] persamaan)
        {
            double a = persamaan[0];
            double b = persamaan[1];
            double c = persamaan[2];

            double d = (b * b) - (4 * a * c);

            // Jika diskriminan negatif
            if (d < 0)
            {
                Console.WriteLine("Persamaan tidak memiliki akar real.");
                return new double[] { };
            }

            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);

            return new double[] { x1, x2 };
        }

        public static double[] HasilKuadrat(double[] persamaan)
        {
            double a = persamaan[0];
            double b = persamaan[1];

            double x2 = a * a;
            double x = 2 * a * b;
            double k = b * b;

            return new double[] { x2, x, k };
        }
    }
}
