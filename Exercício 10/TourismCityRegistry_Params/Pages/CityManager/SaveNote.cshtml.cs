using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class SaveNoteModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public SaveNoteModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Digite um texto para salvar.")]
            public string? Content { get; set; }
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? DownloadUrl { get; private set; }
        public string? FileName { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            // Pasta física: wwwroot/files
            var filesFolder = Path.Combine(_env.WebRootPath, "files");
            Directory.CreateDirectory(filesFolder);

            // Timestamp para nome único
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
            FileName = $"note-{timestamp}.txt";

            var fullPath = Path.Combine(filesFolder, FileName);

            // Escreve o conteúdo no arquivo (UTF-8)
            System.IO.File.WriteAllText(fullPath, Input.Content ?? string.Empty, Encoding.UTF8);

            // URL pública para download (conteúdo estático do wwwroot)
            DownloadUrl = $"/files/{FileName}";

            return Page();
        }
    }
}