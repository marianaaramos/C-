namespace BibliotecaPOO.Interfaces;

public interface IEmprestavel
{
    void Emprestar();
    void Devolver();
    bool EstaEmprestado();
}