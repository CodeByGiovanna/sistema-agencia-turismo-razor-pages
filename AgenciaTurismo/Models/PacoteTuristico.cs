using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título do pacote é obrigatório.")]
    [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
    [StringLength(100)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de início")]
    public DateTime DataInicio { get; set; }

    [Range(1, 60, ErrorMessage = "A duração deve ser entre 1 e 60 dias.")]
    [Display(Name = "Duração (dias)")]
    public int QuantidadeDias { get; set; }

    [Range(1, 500, ErrorMessage = "A capacidade deve ser entre 1 e 500.")]
    [Display(Name = "Capacidade máxima")]
    public int CapacidadeMaxima { get; set; }

    [Range(1, 100000, ErrorMessage = "Informe um preço válido.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Preço da diária")]
    public decimal Preco { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    [Display(Name = "Destinos")]
    public List<CidadeDestino> Destinos { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
}
