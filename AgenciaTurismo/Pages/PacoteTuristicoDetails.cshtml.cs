using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class PacoteTuristicoDetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public PacoteTuristicoDetailsModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public PacoteTuristico Pacote { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Destinos).ThenInclude(d => d.PaisDestino)
            .Include(p => p.Reservas).ThenInclude(r => r.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

        if (pacote == null)
            return NotFound();

        Pacote = pacote;
        return Page();
    }
}
