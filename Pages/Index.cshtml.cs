using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using vertice_web.Services;

namespace vertice_web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly EmailService _emailService;

        public IndexModel(EmailService emailService)
        {
            _emailService = emailService;
        }

        [BindProperty]
        public Contacto Contacto { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _emailService.EnviarCorreoAsync(
                Contacto.Nombre,
                Contacto.Empresa,
                Contacto.Correo,
                Contacto.Telefono,
                Contacto.Mensaje);

            ModelState.Clear();

            Contacto = new Contacto();

            ViewData["Mensaje"] = "¡Tu mensaje fue enviado correctamente!";

            return Page();
        }
    }

    public class Contacto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = "";

        public string Empresa { get; set; } = "";

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        public string Correo { get; set; } = "";

        public string Telefono { get; set; } = "";

        [Required(ErrorMessage = "El mensaje es obligatorio.")]
        public string Mensaje { get; set; } = "";
    }
}
