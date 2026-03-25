using BibliotecaPOO.Interfaces;
namespace BibliotecaPOO.Models;

public class DVD : IEmprestavel
{
    public string Titulo {get; set;}
    public string Diretor {get;set;}
    private bool emprestado;
    
    public DVD(string titulo, string diretor)
    {
        Titulo = titulo;
        Diretor = diretor;
        emprestado = false;
    }
    public void Devolver()
    {
        emprestado = false;
    }

    public void Emprestar()
    {
        emprestado = true;
    }

    public bool EstaEmprestado()
    {
        return emprestado;
    }
}