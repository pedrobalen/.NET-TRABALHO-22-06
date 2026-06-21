using trabalho.net.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace trabalho.net.Pages.Ativos
{
    public class IndexModel : PageModel
    {
        public List<Ativo> Ativos { get; set; }

        public void OnGet()
        {
            Ativos = Ativo.CarregarAtivos();
        }
    }
}
