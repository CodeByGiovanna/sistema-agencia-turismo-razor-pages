using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        private readonly LogService _log;

        public DeleteModel(AgenciaTurismoContext context, LogService log)
        {
            _context = context;
            _log = log;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (pacoteturistico == null)
            {
                return NotFound();
            }
            PacoteTuristico = pacoteturistico;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos.FindAsync(id);
            if (pacoteturistico != null && !pacoteturistico.IsDeleted)
            {
                // exclusão lógica: o registro continua no banco
                pacoteturistico.IsDeleted = true;
                pacoteturistico.DeletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                _log.Registrar($"Pacote \"{pacoteturistico.Titulo}\" excluído logicamente (Id {pacoteturistico.Id}).");
            }

            return RedirectToPage("./Index");
        }
    }
}
