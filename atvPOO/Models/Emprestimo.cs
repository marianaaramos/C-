namespace BibliotecaPOO.Models;

public class Emprestimo
{
    public DateTime DataEmprestimo {get; set;}
    public  DateTime DataDevolucao {get; set;}

    public Emprestimo(DateTime dataEmprestimo, DateTime dataDevolucao)
    {
        if (dataDevolucao <= dataEmprestimo)
        {
            throw new Exception("Data inválida");
        }

        DataEmprestimo = dataEmprestimo;
        DataDevolucao = dataDevolucao;
    }

    public double CalcularMulta(DateTime dataAtual)
    {
        if (dataAtual > DataDevolucao)
        {
            int diasAtraso = (dataAtual - DataDevolucao).Days;
            return diasAtraso * 2.0;
        }
        return 0;
    }
}