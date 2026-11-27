using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos
{
    public class DetailsModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public DetailsModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.Destinos).ThenInclude(d => d.PaisDestino)
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (pacoteturistico == null)
            {
                return NotFound();
            }

            PacoteTuristico = pacoteturistico;
            return Page();
        }
    }
}
