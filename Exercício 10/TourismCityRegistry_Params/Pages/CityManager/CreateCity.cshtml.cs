using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        public class InputModel
        {
            [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
            [MinLength(3, ErrorMessage = "O nome da cidade deve ter no mínimo 3 caracteres.")]
            public string? CityName { get; set; }
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? SubmittedCityName { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Exercicio 4 - Regra do servidor (sempre deve existir, mesmo com client-side)
            if (!ModelState.IsValid)
                return Page();

            SubmittedCityName = Input.CityName;
            return Page();
        }
    }
}