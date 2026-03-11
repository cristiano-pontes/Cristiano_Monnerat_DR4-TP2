using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    ///CityManager/CityDetails/Rio%20de%20Janeiro (para rodar o sistema) 
    public class CityDetailsModel : PageModel
    {
        public string? CityName { get; private set; }

        public void OnGet(string cityName)
        {
            CityName = cityName;
        }
    }
}