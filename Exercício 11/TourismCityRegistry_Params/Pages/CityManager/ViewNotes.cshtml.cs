using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace TourismCityRegistry_Params.Pages.CityManager
{
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public ViewNotesModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public List<string> NoteFiles { get; private set; } = new();
        public string? SelectedFile { get; private set; }
        public string? FileContent { get; private set; }

        public void OnGet(string? file)
        {
            var filesFolder = Path.Combine(_env.WebRootPath, "files");
            Directory.CreateDirectory(filesFolder);

            // 1) Lista todos os .txt
            NoteFiles = Directory
                .GetFiles(filesFolder, "*.txt", SearchOption.TopDirectoryOnly)
                .Select(Path.GetFileName)
                .OrderByDescending(f => f)
                .ToList();

            // 2) Se o usuário escolheu um arquivo, abre e lê
            if (string.IsNullOrWhiteSpace(file))
                return;

            // Segurança: permite apenas nome de arquivo (impede ../ etc.)
            var safeName = Path.GetFileName(file);

            // Segurança: só permite .txt
            if (!safeName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                return;

            var fullPath = Path.Combine(filesFolder, safeName);

            if (!System.IO.File.Exists(fullPath))
                return;

            SelectedFile = safeName;
            FileContent = System.IO.File.ReadAllText(fullPath, Encoding.UTF8);
        }
    }
}