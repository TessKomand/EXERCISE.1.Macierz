namespace macierznxn
{
    internal class Program {
        static void Main(string[] args) {
            int n;
            Console.WriteLine("Podaj wielkości macierzy kwadratowej:");
            n = Convert.ToInt32(Console.ReadLine());
            int i;
            int j;
            int k;
            double[,] macierz = new double[n, n];
            do {
                Console.WriteLine("Podaj w jakim miejscu w macierzy chcesz napisać, napisz ją w formacie (x y wartość). Podaj wartości ostatniej wartosci marzeczy (n.n) na końcu. ");
                string[] miejsce = Console.ReadLine().Split(' ');
                i = Convert.ToInt32((miejsce[0])) - 1;
                j = Convert.ToInt32((miejsce[1])) - 1;
                k = Convert.ToInt32((miejsce[2]));
                macierz[i, j] = k;
            } while (!(i == n - 1 && j == n - 1));
            double wyznacznik = Wyznacznik(macierz, n);
            Console.WriteLine("Wyznacznik macierzy: " + wyznacznik);
        }
        static double Wyznacznik(double[,]mat, int n) {
            if (n == 1)
                return mat[0, 0];
            if (n == 2)
                return mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0];
            double wynik = 0;
            for (int p = 0; p < n; p++) {
                double[,] min = new double[n - 1, n - 1];
                for (int i = 1; i < n; i++) {
                    int minind = 0;
                    for (int j = 0; j < n; j++) {
                        if (j == p) continue;
                        min[i - 1, minind] = mat[i, j];
                        minind++;
                    }
                }
                wynik += mat[0, p] * Wyznacznik(min, n - 1) * ((p % 2 == 0) ? 1 : -1);
            }
            return wynik;
        }       
    }
}
