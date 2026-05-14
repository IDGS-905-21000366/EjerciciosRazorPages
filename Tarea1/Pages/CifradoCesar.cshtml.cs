using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tarea1.Pages
{
    public class CifradoCesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = string.Empty;

        [BindProperty]
        public int Desplazamiento { get; set; } = 3;

        public string? MensajeCifrado { get; set; }
        public string? MensajeDescifrado { get; set; }
        public string? Error { get; set; }

        public void OnPostCifrar()
        {
            if (string.IsNullOrWhiteSpace(Mensaje))
            {
                Error = "Por favor ingresa un mensaje.";
                return;
            }

            MensajeCifrado = Cifrar(Mensaje, Desplazamiento);
        }

        public void OnPostDescifrar()
        {
            if (string.IsNullOrWhiteSpace(Mensaje))
            {
                Error = "Por favor ingresa un mensaje.";
                return;
            }

            MensajeDescifrado = Cifrar(Mensaje, -Desplazamiento);
        }

        private string Cifrar(string texto, int desplazamiento)
        {
            texto = texto.ToUpper();
            char[] resultado = new char[texto.Length];

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];

                if (char.IsLetter(c))
                {
                    // Solo letras mayúsculas A-Z (26 letras)
                    char baseChar = 'A';
                    resultado[i] = (char)((c - baseChar + desplazamiento + 26) % 26 + baseChar);
                }
                else
                {
                    // Mantener espacios, números y signos tal cual
                    resultado[i] = c;
                }
            }

            return new string(resultado);
        }
    }
}