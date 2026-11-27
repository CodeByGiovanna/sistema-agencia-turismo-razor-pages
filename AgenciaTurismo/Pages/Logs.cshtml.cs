using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

[Authorize]
public class LogsModel : PageModel
{
    private readonly LogService _log;

    public LogsModel(LogService log)
    {
        _log = log;
    }

    public IReadOnlyList<string> LogsMemoria { get; set; } = new List<string>();
    public string ConteudoArquivo { get; set; } = string.Empty;

    public void OnGet()
    {
        LogsMemoria = _log.LogsEmMemoria;
        ConteudoArquivo = System.IO.File.Exists(_log.CaminhoArquivo)
            ? System.IO.File.ReadAllText(_log.CaminhoArquivo)
            : "(arquivo ainda não criado)";
    }
}
