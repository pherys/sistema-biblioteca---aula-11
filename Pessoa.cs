using System.Collections.Generic;

namespace SistemaBibliotecaAula11
{
    public class Pessoa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<Livro> LivrosEmPosse { get; set; }

        public Pessoa(int id, string nome)
        {
            Id = id;
            Nome = nome;
            LivrosEmPosse = new List<Livro>();
        }

        public void PegarLivro(Livro livro)
        {
            LivrosEmPosse.Add(livro);
        }

        public void DevolverLivro(Livro livro)
        {
            LivrosEmPosse.Remove(livro);
        }
    }
}