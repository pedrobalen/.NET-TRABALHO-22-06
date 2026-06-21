using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using trabalho.net.Models;
using System.IO;
using System.Linq;

namespace trabalho.net.Pages.Ativos
{
    public class EditarModel : PageModel
    {
        [BindProperty]
        public Ativo Ativo { get; set; }

        public void OnGet(int id)
        {
            var ativos = Ativo.CarregarAtivos();
            Ativo = ativos.FirstOrDefault(a => a.Id == id);
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var linhas = System.IO.File.ReadAllLines("ativos.txt").ToList();

            for (int i = 0; i < linhas.Count; i++)
            {
                var dados = linhas[i].Split(';');
                if (int.Parse(dados[0]) == Ativo.Id)
                {
                    linhas[i] = Ativo.Id + ";" + Ativo.Tipo + ";" + Ativo.Processador + ";" + Ativo.Memoria + ";" + Ativo.UsuarioResponsavel;
                    break;
                }
            }

            System.IO.File.WriteAllLines("ativos.txt", linhas);

            return RedirectToPage("/Ativos/Index");
        }
    }
}
