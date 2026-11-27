using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        private readonly LogService _log;

        public CreateModel(AgenciaTurismoContext context, LogService log)
        {
            _context = context;
            _log = log;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = new() { DataInicio = DateTime.Today.AddMonths(1) };

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new();

        public MultiSelectList Destinos { get; set; } = default!;

        public async Task OnGetAsync() => await CarregarDestinosAsync();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!DestinosSelecionados.Any())
            {
                ModelState.AddModelError(nameof(DestinosSelecionados), "Selecione pelo menos um destino.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarDestinosAsync();
                return Page();
            }

            PacoteTuristico.Destinos = await _context.CidadesDestino
                .Where(c => DestinosSelecionados.Contains(c.Id)).ToListAsync();
            _context.PacotesTuristicos.Add(PacoteTuristico);
            await _context.SaveChangesAsync();
            _log.Registrar($"Pacote \"{PacoteTuristico.Titulo}\" cadastrado (Id {PacoteTuristico.Id}).");

            return RedirectToPage("./Index");
        }

        private async Task CarregarDestinosAsync()
        {
            var cidades = await _context.CidadesDestino.Include(c => c.PaisDestino).OrderBy(c => c.Nome).ToListAsync();
            Destinos = new MultiSelectList(cidades.Select(c => new { c.Id, Nome = $"{c.Nome} - {c.PaisDestino!.Nome}" }), "Id", "Nome", DestinosSelecionados);
        }
    }
}
