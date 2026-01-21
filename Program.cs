using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaBibliotecaAula11
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca minhaBiblioteca = new Biblioteca();

            // 5º Passo - Cadastrando alguns livros iniciais
            minhaBiblioteca.CadastrarLivro(new Livro(1, "O Nome da Rosa"));
            minhaBiblioteca.CadastrarLivro(new Livro(2, "Mulheres que Correm com os Lobos"));
            minhaBiblioteca.CadastrarLivro(new Livro(3, "A História Sem Fim"));

            bool emExecucao = true;

            while (emExecucao)
            {
                Console.WriteLine("\n========== SISTEMA DE BIBLIOTECA ==========");
                Console.WriteLine("1 - Listar todos os livros");
                Console.WriteLine("2 - Emprestar um livro");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        minhaBiblioteca.ListarLivros();
                        break;

                    case "2":
                        Console.Write("\nDigite o ID do novo locatário: ");
                        if (int.TryParse(Console.ReadLine(), out int idUser))
                        {
                            Console.Write("Digite o nome do locatário: ");
                            string nomeUser = Console.ReadLine();

                            Pessoa novoUsuario = new Pessoa(idUser, nomeUser);
                            minhaBiblioteca.CadastrarUsuario(novoUsuario);

                            minhaBiblioteca.ListarLivros();
                            Console.Write("\nDigite o Tombo (ID) do livro desejado: ");
                            
                            if (int.TryParse(Console.ReadLine(), out int idLivro))
                            {
                                var livroEscolhido = minhaBiblioteca.Livros.Find(l => l.Tombo == idLivro);

                                if (livroEscolhido != null)
                                {
                                    minhaBiblioteca.EmprestarLivro(livroEscolhido, novoUsuario);
                                }
                                else
                                {
                                    Console.WriteLine("Livro não encontrado.");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido. Use apenas números.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("Encerrando o sistema...");
                        emExecucao = false;
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}