namespace SistemaBibliotecaAula11
{
    public class Livro
    {
        public int Tombo { get; set; }
        public string Titulo { get; set; }
        public string Status { get; set; } // "Disponível" ou "Emprestado"
        public string Locatario { get; set; }

        public Livro(int tombo, string titulo)
        {
            Tombo = tombo;
            Titulo = titulo;
            Status = "Disponível";
            Locatario = "Ninguém";
        }

        public void Emprestar(string nomeLocatario)
        {
            Status = "Emprestado";
            Locatario = nomeLocatario;
        }

        public void Devolver()
        {
            Status = "Disponível";
            Locatario = "Ninguém";
        }
    }
}