using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class ViewNotesModel : PageModel
{
    private readonly string _pastaNotas;

    public ViewNotesModel(IWebHostEnvironment env)
    {
        _pastaNotas = Path.Combine(env.WebRootPath, "files");
        Directory.CreateDirectory(_pastaNotas);
    }

    [BindProperty]
    [Required(ErrorMessage = "Informe um título para a nota.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 50 caracteres.")]
    [Display(Name = "Título")]
    public string? Titulo { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Escreva o conteúdo da nota.")]
    [Display(Name = "Anotação")]
    public string? Conteudo { get; set; }

    public List<string> Arquivos { get; set; } = new();
    public string? ArquivoSelecionado { get; set; }
    public string? ConteudoSelecionado { get; set; }

    public void OnGet(string? arquivo)
    {
        CarregarArquivos();

        if (string.IsNullOrEmpty(arquivo))
            return;

        // Path.GetFileName impede caminhos como ../../appsettings.json
        var nome = Path.GetFileName(arquivo);
        var caminho = Path.Combine(_pastaNotas, nome);
        if (Path.GetExtension(nome) == ".txt" && System.IO.File.Exists(caminho))
        {
            ArquivoSelecionado = nome;
            ConteudoSelecionado = System.IO.File.ReadAllText(caminho);
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }

        var nomeSeguro = string.Concat(Titulo!.Trim().Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        var nomeArquivo = $"{DateTime.Now:yyyyMMdd_HHmmss}_{nomeSeguro}.txt";
        System.IO.File.WriteAllText(Path.Combine(_pastaNotas, nomeArquivo), Conteudo);

        return RedirectToPage(new { arquivo = nomeArquivo });
    }

    private void CarregarArquivos()
    {
        Arquivos = Directory.GetFiles(_pastaNotas, "*.txt")
            .Select(Path.GetFileName)
            .OrderByDescending(n => n)
            .ToList()!;
    }
}
