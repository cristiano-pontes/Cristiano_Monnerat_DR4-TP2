using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        public string? SubmittedCityName { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost(string cityName)
        {
            // Validação simples (você pode trocar por DataAnnotations se quiser)
            if (string.IsNullOrWhiteSpace(cityName))
            {
                ModelState.AddModelError(string.Empty, "Informe o nome da cidade.");
                return Page();
            }

            SubmittedCityName = cityName.Trim();
            return Page();
        }
    }
}