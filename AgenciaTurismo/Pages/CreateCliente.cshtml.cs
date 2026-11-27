using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreateClienteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly LogService _log;

    public CreateClienteModel(AgenciaTurismoContext context, LogService log)
    {
        _context = context;
        _log = log;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public List<Cliente> ClientesCadastrados { get; set; } = new();

    public async Task OnGetAsync() => await CarregarAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (await _context.Clientes.AnyAsync(c => c.Email == Cliente.Email))
            ModelState.AddModelError("Cliente.Email", "Já existe um cliente com este e-mail.");

        if (!ModelState.IsValid)
        {
            await CarregarAsync();
            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();
        _log.Registrar($"Cliente {Cliente.Nome} cadastrado (Id {Cliente.Id}).");
        return RedirectToPage();
    }

    private async Task CarregarAsync() =>
        ClientesCadastrados = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
}
