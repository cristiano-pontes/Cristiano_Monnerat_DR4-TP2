using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TourismCityRegistry_Params.Models;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class CreateCountryModel : PageModel
    {
        public class InputModel
        {
            [Required(ErrorMessage = "O nome do país é obrigatório.")]
            [MinLength(3, ErrorMessage = "O nome do país deve ter no mínimo 3 caracteres.")]
            public string? CountryName { get; set; }

            [Required(ErrorMessage = "O código do país é obrigatório.")]
            [StringLength(2, MinimumLength = 2,
                ErrorMessage = "O código do país deve ter exatamente 2 caracteres.")]
            public string? CountryCode { get; set; }
        }

        // Lista com 5 linhas (inputs) vinculada via model binding
        [BindProperty]
        public List<InputModel> Inputs { get; set; } = new();

        // Resultado para exibir após submissão
        public List<Country> CreatedCountries { get; private set; } = new();

        public void OnGet()
        {
            // Garante 5 linhas no primeiro carregamento (GET)
            if (Inputs.Count == 0)
            {
                for (var i = 0; i < 5; i++)
                    Inputs.Add(new InputModel());
            }
        }

        public IActionResult OnPost()
        {
            // Regarante 5 linhas caso algo venha diferente no POST
            while (Inputs.Count < 5)
                Inputs.Add(new InputModel());

            if (!ModelState.IsValid)
                return Page();

            // Cria instâncias de Country a partir da lista recebida
            CreatedCountries = Inputs
                .Select(i => new Country
                {
                    CountryName = i.CountryName?.Trim(),
                    CountryCode = i.CountryCode?.Trim()
                })
                .ToList();

            return Page();
        }
    }
}