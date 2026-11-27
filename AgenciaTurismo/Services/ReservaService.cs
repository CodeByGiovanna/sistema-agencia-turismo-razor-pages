using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services;

public class ReservaService
{
    private readonly AgenciaTurismoContext _context;
    private readonly LogService _log;

    public ReservaService(AgenciaTurismoContext context, LogService log)
    {
        _context = context;
        _log = log;
    }

    public async Task<string?> ValidarAsync(Reserva reserva)
    {
        var pacote = await _context.PacotesTuristicos
            .FirstOrDefaultAsync(p => p.Id == reserva.PacoteTuristicoId && !p.IsDeleted);

        if (pacote == null)
            return "Pacote turístico não encontrado.";

        if (pacote.DataInicio.Date <= DateTime.Today)
            return "Só é possível reservar pacotes com data futura.";

        int total = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id);
        if (total >= pacote.CapacidadeMaxima)
            return $"O pacote \"{pacote.Titulo}\" não possui vagas disponíveis ({total}/{pacote.CapacidadeMaxima}).";

        bool duplicada = await _context.Reservas.AnyAsync(r =>
            r.ClienteId == reserva.ClienteId &&
            r.PacoteTuristicoId == reserva.PacoteTuristicoId &&
            r.DataReserva == reserva.DataReserva.Date);
        if (duplicada)
            return "Este cliente já possui uma reserva deste pacote para a mesma data.";

        return null;
    }

    public async Task CriarAsync(Reserva reserva)
    {
        reserva.DataReserva = reserva.DataReserva.Date;
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        var pacote = await _context.PacotesTuristicos.FirstAsync(p => p.Id == reserva.PacoteTuristicoId);
        var cliente = await _context.Clientes.FirstAsync(c => c.Id == reserva.ClienteId);
        int total = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id);

        _log.Registrar($"Reserva #{reserva.Id} criada: cliente {cliente.Nome}, pacote \"{pacote.Titulo}\" ({total}/{pacote.CapacidadeMaxima}).");

        Reserva.VerificarCapacidade(pacote, total);
    }
}
