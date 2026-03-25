using BibliotecaPOO.Interfaces;
namespace BibliotecaPOO.Services;

public class BibliotecaRelatorio
{
    public static int Total(List<IEmprestavel>itens)
    {
        return itens.Count(i => i.EstaEmprestado());
    }
    public static double PercentualEmprestados(List<IEmprestavel> itens)
    {
        if (itens.Count == 0) return 0;

        int emprestados = itens.Count(i => i.EstaEmprestado());
        return (double)emprestados / itens.Count * 100;
    }

}