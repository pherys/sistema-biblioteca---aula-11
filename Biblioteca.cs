using System;
using System.Collections.Generic;

namespace SistemaBibliotecaAula11
{
    public class Biblioteca
    {
        public List<Livro> Livros { get; set; } = new List<Livro>();
        public List<Pessoa> Usuarios { get; set; } = new List<Pessoa>();

        public void CadastrarLivro(Livro livro) => Livros.Add(livro);
        public void CadastrarUsuario(Pessoa pessoa) => Usuarios.Add(pessoa);

        public void ListarLivros()
        {
            Console.WriteLine("\n--- Acervo da Biblioteca ---");
            foreach (var livro in Livros)
            {
                Console.WriteLine($"ID: {livro.Tombo} | Título: {livro.Titulo} | Status: {livro.Status} | Locatário: {livro.Locatario}");
            }
        }

        public void EmprestarLivro(Livro livro, Pessoa pessoa)
        {
            if (livro.Status == "Disponível")
            {
                livro.Emprestar(pessoa.Nome);
                pessoa.PegarLivro(livro);
                Console.WriteLine($"\nSucesso: '{livro.Titulo}' emprestado para {pessoa.Nome}.");
            }
            else
            {
                Console.WriteLine("\nErro: Este livro já está emprestado.");
            }
        }
    }
}