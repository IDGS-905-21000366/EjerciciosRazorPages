using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Tarea1.Pages
{
    public class EstadisticasArregloModel : PageModel
    {
        public int[] Arreglo { get; set; } = Array.Empty<int>();
        public int[] ArregloOrdenado { get; set; } = Array.Empty<int>();

        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Modas { get; set; } = string.Empty;
        public double Mediana { get; set; }
        public bool MostrarResultados { get; set; } = false;

        public void OnGet()
        {
            GenerarYCalcular();
        }

        public void OnPost()
        {
            GenerarYCalcular();
        }

        private void GenerarYCalcular()
        {
            Random rnd = new Random();
            Arreglo = new int[20];

            for (int i = 0; i < 20; i++)
            {
                Arreglo[i] = rnd.Next(0, 101); 
            }

            CalcularEstadisticas();
            MostrarResultados = true;
        }

        private void CalcularEstadisticas()
        {
            Suma = Arreglo.Sum();

            Promedio = Math.Round((double)Suma / 20, 2);

            ArregloOrdenado = Arreglo.OrderBy(x => x).ToArray();

            Mediana = (ArregloOrdenado[9] + ArregloOrdenado[10]) / 2.0;

            var frecuencias = Arreglo
                .GroupBy(x => x)
                .Select(g => new { Numero = g.Key, Frecuencia = g.Count() })
                .OrderByDescending(g => g.Frecuencia)
                .ToList();

            int maxFrecuencia = frecuencias.First().Frecuencia;

            var modasList = frecuencias
                .Where(g => g.Frecuencia == maxFrecuencia)
                .Select(g => g.Numero)
                .ToList();

            Modas = string.Join(" , ", modasList);
        }
    }
}