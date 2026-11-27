using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos
{
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public IList<PacoteTuristico> PacoteTuristico { get; set; } = default!;
        public IList<PacoteTuristico> PacotesExcluidos { get; set; } = new List<PacoteTuristico>();

        public async Task OnGetAsync()
        {
            PacoteTuristico = await _context.PacotesTuristicos
                .Where(p => !p.IsDeleted)
                .Include(p => p.Destinos).ThenInclude(d => d.PaisDestino)
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();

            if (User.Identity?.IsAuthenticated == true)
            {
                PacotesExcluidos = await _context.PacotesTuristicos
                    .Where(p => p.IsDeleted)
                    .OrderByDescending(p => p.DeletedAt)
                    .ToListAsync();
            }
        }
    }
}
