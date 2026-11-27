using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreateReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly ReservaService _reservaService;

    public CreateReservaModel(AgenciaTurismoContext context, ReservaService reservaService)
    {
        _context = context;
        _reservaService = reservaService;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new() { DataReserva = DateTime.Today };

    public SelectList Clientes { get; set; } = default!;
    public SelectList Pacotes { get; set; } = default!;

    [TempData]
    public string? Mensagem { get; set; }

    public async Task OnGetAsync() => await CarregarListasAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var erro = await _reservaService.ValidarAsync(Reserva);
            if (erro != null)
                ModelState.AddModelError(string.Empty, erro);
        }

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        await _reservaService.CriarAsync(Reserva);
        Mensagem = $"Reserva #{Reserva.Id} registrada para {Reserva.NomeTitular}.";
        return RedirectToPage();
    }

    private async Task CarregarListasAsync()
    {
        Clientes = new SelectList(await _context.Clientes.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");

        var pacotes = await _context.PacotesTuristicos
            .Where(p => !p.IsDeleted)
            .Select(p => new { p.Id, p.Titulo, p.DataInicio, p.CapacidadeMaxima, Total = p.Reservas.Count })
            .ToListAsync();
        Pacotes = new SelectList(pacotes.Select(p => new
        {
            p.Id,
            Descricao = $"{p.Titulo} - {Formato.Data(p.DataInicio)} ({p.Total}/{p.CapacidadeMaxima} reservas)"
        }), "Id", "Descricao");
    }
}
