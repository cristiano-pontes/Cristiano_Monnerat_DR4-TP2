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
            while (Inputs.Count < 5)
                Inputs.Add(new InputModel());

            // 1) valida DataAnnotations primeiro
            if (!ModelState.IsValid)
                return Page();

            // 2) regra customizada para cada linha
            for (var i = 0; i < Inputs.Count; i++)
            {
                var name = Inputs[i].CountryName?.Trim();
                var code = Inputs[i].CountryCode?.Trim();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
                    continue;

                var firstNameChar = char.ToUpperInvariant(name[0]);
                var firstCodeChar = char.ToUpperInvariant(code[0]);

                if (firstNameChar != firstCodeChar)
                {
                    ModelState.AddModelError($"Inputs[{i}].CountryCode",
                        "O código deve começar com a mesma letra do nome do país.");
                }
            }

            // Se algum erro foi adicionado, precisa interromper e voltar a página
            if (!ModelState.IsValid)
                return Page();

            CreatedCountries = Inputs.Select(i => new Country
            {
                CountryName = i.CountryName?.Trim(),
                CountryCode = i.CountryCode?.Trim()
            }).ToList();

            return Page();
        }
    }
}