using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class CityListModel : PageModel
    {
        public List<string> Cities { get; } = new()
        {
            "Rio",
            "São Paulo",
            "Brasília"
        };

        public void OnGet()
        {
        }
    }
}