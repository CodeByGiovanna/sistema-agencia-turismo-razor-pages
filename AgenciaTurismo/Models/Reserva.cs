using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class CapacityReachedEventArgs : EventArgs
{
    public string TituloPacote { get; init; } = string.Empty;
    public int TotalReservas { get; init; }
    public int Capacidade { get; init; }
}

public class Reserva
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do titular é obrigatório.")]
    [MinLength(3, ErrorMessage = "O nome do titular deve ter pelo menos 3 caracteres.")]
    [StringLength(100)]
    [Display(Name = "Nome do titular")]
    public string NomeTitular { get; set; } = string.Empty;

    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Display(Name = "Pacote turístico")]
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico? PacoteTuristico { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data da reserva")]
    public DateTime DataReserva { get; set; }

    public static event EventHandler<CapacityReachedEventArgs>? CapacityReached;

    public static void VerificarCapacidade(PacoteTuristico pacote, int totalReservas)
    {
        if (totalReservas >= pacote.CapacidadeMaxima)
        {
            CapacityReached?.Invoke(null, new CapacityReachedEventArgs
            {
                TituloPacote = pacote.Titulo,
                TotalReservas = totalReservas,
                Capacidade = pacote.CapacidadeMaxima
            });
        }
    }
}
