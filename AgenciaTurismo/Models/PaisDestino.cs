using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PaisDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do país.")]
    [StringLength(60, MinimumLength = 3)]
    [Display(Name = "País")]
    public string Nome { get; set; } = string.Empty;

    public List<CidadeDestino> Cidades { get; set; } = new();
}
