using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TourismCityRegistry_Params.Models;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    //Exercicio 5 do TP2
    public class CreateCountryModel : PageModel
    {
        public class InputModel
        {
            [Required(ErrorMessage = "O nome do país é obrigatório.")]
            [MinLength(3, ErrorMessage = "O nome do país deve ter no mínimo 3 caracteres.")]
            public string? CountryName { get; set; }

            [Required(ErrorMessage = "O código do país é obrigatório.")]
            [MinLength(2, ErrorMessage = "O código do país deve ter no mínimo 2 caracteres.")]
            public string? CountryCode { get; set; }
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Só para exibir o resultado após o POST
        public Country? CreatedCountry { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            // Cria a instância "complexa" a partir do InputModel
            CreatedCountry = new Country
            {
                CountryName = Input.CountryName?.Trim(),
                CountryCode = Input.CountryCode?.Trim()
            };

            return Page();
        }
    }
}