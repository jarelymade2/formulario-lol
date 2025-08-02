using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RegistroLoL.Pages
{
    public class RegistroModel : PageModel
    {
        [BindProperty]
        public Jugador Jugador { get; set; }

        public string Mensaje { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                Mensaje = $"Gracias \"{Jugador.Nombre}\" por haberte registrado a nuestro juego de LoL";
            }
        }
    }

    public class Jugador
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string FrecuenciaJuego { get; set; }
        public int AñosDeJuego { get; set; }
    }
}
