using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Tarea1.Pages
{
    public class ExpansionBinomialModel : PageModel
    {
        [BindProperty]
        public double A { get; set; }
        [BindProperty]
        public double B { get; set; }
        [BindProperty]
        public double X { get; set; }
        [BindProperty]
        public double Y { get; set; }
        [BindProperty]
        public int N { get; set; } = 5;

        public List<TerminoBinomial> Terminos { get; set; } = new();
        public double ResultadoDirecto { get; set; }
        public double ResultadoExpansion { get; set; }
        public bool MostrarResultados { get; set; } = false;
        public string? Error { get; set; }

        public void OnPost()
        {
            if (N < 0 || N > 20)
            {
                Error = "n debe estar entre 0 y 20";
                return;
            }

            // Método 1: Cálculo directo
            ResultadoDirecto = Math.Pow((A * X) + (B * Y), N);

            // Método 2: Expansión Binomial
            Terminos.Clear();
            ResultadoExpansion = 0;
            StringBuilder expansion = new StringBuilder();

            for (int k = 0; k <= N; k++)
            {
                long coeficiente = BinomialCoefficient(N, k);
                double ax = A * X;
                double by = B * Y;

                double termino = coeficiente * Math.Pow(ax, N - k) * Math.Pow(by, k);

                Terminos.Add(new TerminoBinomial
                {
                    K = k,
                    Coeficiente = coeficiente,
                    Termino = termino,
                    Expresion = $"C({N},{k}) × ({A}x)^{N - k} × ({B}y)^{k}"
                });

                ResultadoExpansion += termino;
            }

            MostrarResultados = true;
        }

        private long BinomialCoefficient(int n, int k)
        {
            if (k > n - k) k = n - k;
            long c = 1;
            for (int i = 0; i < k; i++)
            {
                c = c * (n - i) / (i + 1);
            }
            return c;
        }
    }

    public class TerminoBinomial
    {
        public int K { get; set; }
        public long Coeficiente { get; set; }
        public double Termino { get; set; }
        public string Expresion { get; set; } = string.Empty;
    }
}