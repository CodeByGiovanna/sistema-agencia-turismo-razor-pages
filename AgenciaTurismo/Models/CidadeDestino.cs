using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da cidade.")]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Cidade")]
    public string Nome { get; set; } = string.Empty;

    public int PaisDestinoId { get; set; }
    public PaisDestino? PaisDestino { get; set; }

    public List<PacoteTuristico> Pacotes { get; set; } = new();
}
