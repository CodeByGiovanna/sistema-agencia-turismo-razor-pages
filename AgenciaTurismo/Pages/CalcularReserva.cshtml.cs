using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class CalcularReservaModel : PageModel
{
    [BindProperty]
    [Range(1, 60, ErrorMessage = "A duração deve ser entre 1 e 60 dias.")]
    [Display(Name = "Tamanho do pacote (dias)")]
    public int Dias { get; set; } = 7;

    [BindProperty]
    [Range(1, 100000, ErrorMessage = "Informe um preço válido.")]
    [Display(Name = "Preço da diária (R$)")]
    public int Diaria { get; set; } = 450;

    public decimal? ValorTotal { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (ModelState.IsValid)
            ValorTotal = Calculos.CalcularValorTotal(Dias, Diaria);
    }
}
