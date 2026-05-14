using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tarea1.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public ResultadoIMC? Resultado { get; set; }

        public void OnPost()
        {
            if (Altura <= 0 || Peso <= 0)
            {
                ModelState.AddModelError("", "El peso y la altura deben ser mayores a 0.");
                return;
            }

            double imc = Peso / (Altura * Altura);

            string clasificacion = "";
            string imagen = "";
            string recomendacion = "";

            if (imc < 18)
            {
                clasificacion = "Peso Bajo";
                imagen = "/images/imc/bajo-peso.jpg";
                recomendacion = "Te recomendamos consultar a un nutricionista para ganar peso de manera saludable.";
            }
            else if (imc < 25)
            {
                clasificacion = "Peso Normal";
                imagen = "/images/imc/normal.jpg";
                recomendacion = "¡Felicidades! Mantén una alimentación equilibrada y ejercicio regular.";
            }
            else if (imc < 27)
            {
                clasificacion = "Sobrepeso";
                imagen = "/images/imc/sobrepeso.jpg";
                recomendacion = "Considera mejorar tus hábitos alimenticios y aumentar la actividad física.";
            }
            else if (imc < 30)
            {
                clasificacion = "Obesidad Grado I";
                imagen = "/images/imc/obesidad1.jpg";
                recomendacion = "Es importante tomar medidas para mejorar tu salud. Consulta a un especialista.";
            }
            else if (imc < 40)
            {
                clasificacion = "Obesidad Grado II";
                imagen = "/images/imc/obesidad2.jpg";
                recomendacion = "Recomendamos atención médica y cambios importantes en tu estilo de vida.";
            }
            else
            {
                clasificacion = "Obesidad Grado III";
                imagen = "/images/imc/obesidad3.jpg";
                recomendacion = "Consulta urgente con un médico especialista.";
            }

            Resultado = new ResultadoIMC
            {
                Imc = Math.Round(imc, 2),
                Clasificacion = clasificacion,
                ImagenUrl = imagen,
                Recomendacion = recomendacion
            };
        }
    }

    public class ResultadoIMC
    {
        public double Imc { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public string Recomendacion { get; set; } = string.Empty;
    }
}