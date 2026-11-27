using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class DescontosModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o preço da diária.")]
    [Range(0.01, 100000, ErrorMessage = "Informe um valor maior que zero.")]
    [Display(Name = "Preço da diária (R$)")]
    public decimal? Preco { get; set; }

    public decimal? PrecoComDesconto { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
            return;

        CalculateDelegate calcular = Calculos.CalcularDesconto;
        PrecoComDesconto = calcular(Preco!.Value);
    }
}
