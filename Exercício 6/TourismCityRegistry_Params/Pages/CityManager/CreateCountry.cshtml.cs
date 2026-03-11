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

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public Country? CreatedCountry { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            CreatedCountry = new Country
            {
                CountryName = Input.CountryName?.Trim(),
                CountryCode = Input.CountryCode?.Trim()
            };

            return Page();
        }
    }
}