using BibliotecaPOO.Models;

namespace BibliotecaPOO.Services;

public class Biblioteca
{
    public List<Livro> Livros = new List<Livro>();

    public List<Livro> BuscarPorAutor(string autor)
    {
        return Livros
        .Where(l => l.Autor.ToLower() == autor.ToLower())
        .ToList();
    }
}