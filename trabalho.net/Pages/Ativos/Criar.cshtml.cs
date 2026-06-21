using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using trabalho.net.Models;
using System.IO;

namespace trabalho.net.Pages.Ativos
{
    public class CriarModel : PageModel
    {
        [BindProperty]
        public Ativo Ativo { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            int novoId = 1;

            if (System.IO.File.Exists("ativos.txt"))
            {
                var linhas = System.IO.File.ReadAllLines("ativos.txt");
                foreach (var linha in linhas)
                {
                    var dados = linha.Split(';');
                    int idExistente = int.Parse(dados[0]);
                    if (idExistente >= novoId)
                    {
                        novoId = idExistente + 1;
                    }
                }
            }

            using (var writer = new StreamWriter("ativos.txt", true))
            {
                writer.WriteLine(novoId + ";" + Ativo.Tipo + ";" + Ativo.Processador + ";"
                    + Ativo.Memoria + ";" + Ativo.UsuarioResponsavel);
            }

            return RedirectToPage("/Ativos/Index");
        }
    }
}
