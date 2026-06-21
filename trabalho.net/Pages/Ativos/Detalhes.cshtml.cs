using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using trabalho.net.Models;
using System.Linq;

namespace trabalho.net.Pages.Ativos
{
    public class DetalhesModel : PageModel
    {
        public Ativo Ativo { get; set; }

        public IActionResult OnGet(int id)
        {
            var ativos = Ativo.CarregarAtivos();

            Ativo = ativos.FirstOrDefault(a => a.Id == id);

            if (Ativo == null)
            {
                return RedirectToPage("/Ativos/Index");
            }
            return Page();
        }
    }
}
