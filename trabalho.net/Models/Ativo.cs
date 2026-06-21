using System.ComponentModel.DataAnnotations;

namespace trabalho.net.Models
{
    public enum TipoAtivo
    {
        Desktop,
        Notebook,
        Servidor
    }

    public class Ativo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O tipo é obrigatório.")]
        public TipoAtivo Tipo { get; set; }

        [Required(ErrorMessage = "O processador é obrigatório.")]
        public string Processador { get; set; }

        [Required(ErrorMessage = "A memória é obrigatória.")]
        [Range(1, 1024, ErrorMessage = "Apenas valores entre 1 e 1024 GB.")]
        public int Memoria { get; set; }

        [Required(ErrorMessage = "O usuário responsável é obrigatório.")]
        public string UsuarioResponsavel { get; set; }

        public static List<Ativo> CarregarAtivos()
        {
            var lista = new List<Ativo>();
            if (System.IO.File.Exists("ativos.txt"))
            {
                var linhas = System.IO.File.ReadAllLines("ativos.txt");
                foreach (var linha in linhas)
                {
                    var dados = linha.Split(';');
                    lista.Add(new Ativo
                    {
                        Id = int.Parse(dados[0]),
                        Tipo = Enum.Parse<TipoAtivo>(dados[1]),
                        Processador = dados[2],
                        Memoria = int.Parse(dados[3]),
                        UsuarioResponsavel = dados[4]
                    });
                }
            }
            return lista;
        }
    }
}
