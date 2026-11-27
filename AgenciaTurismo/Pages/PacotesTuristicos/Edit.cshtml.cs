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
    public class EditModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        private readonly LogService _log;

        public EditModel(AgenciaTurismoContext context, LogService log)
        {
            _context = context;
            _log = log;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new();

        public MultiSelectList Destinos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (pacoteturistico == null)
            {
                return NotFound();
            }
            PacoteTuristico = pacoteturistico;
            DestinosSelecionados = pacoteturistico.Destinos.Select(d => d.Id).ToList();
            await CarregarDestinosAsync();
            return Page();
        }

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

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(p => p.Id == PacoteTuristico.Id && !p.IsDeleted);
            if (pacote == null)
            {
                return NotFound();
            }

            pacote.Titulo = PacoteTuristico.Titulo;
            pacote.DataInicio = PacoteTuristico.DataInicio;
            pacote.QuantidadeDias = PacoteTuristico.QuantidadeDias;
            pacote.CapacidadeMaxima = PacoteTuristico.CapacidadeMaxima;
            pacote.Preco = PacoteTuristico.Preco;
            pacote.Destinos = await _context.CidadesDestino
                .Where(c => DestinosSelecionados.Contains(c.Id)).ToListAsync();

            await _context.SaveChangesAsync();
            _log.Registrar($"Pacote \"{pacote.Titulo}\" alterado (Id {pacote.Id}).");

            return RedirectToPage("./Index");
        }

        private async Task CarregarDestinosAsync()
        {
            var cidades = await _context.CidadesDestino.Include(c => c.PaisDestino).OrderBy(c => c.Nome).ToListAsync();
            Destinos = new MultiSelectList(cidades.Select(c => new { c.Id, Nome = $"{c.Nome} - {c.PaisDestino!.Nome}" }), "Id", "Nome", DestinosSelecionados);
        }
    }
}
