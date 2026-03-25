using System.Diagnostics.CodeAnalysis;
using BibliotecaPOO.Models;
using BibliotecaPOO.Services;
using BibliotecaPOO.Interfaces;

Console.WriteLine("Procurando livros pelo autor: ");

Livro l1 = new Livro ("O segredo final", "Dan Brown");
Livro l2 = new Livro ("Alchemised", "SenLinYu");

Biblioteca biblioteca = new Biblioteca();
biblioteca.Livros.Add(l1);
biblioteca.Livros.Add(l2);

var resultado = biblioteca.BuscarPorAutor("SenLinYu");

foreach (var livro in resultado)
{
    Console.WriteLine(livro.Titulo);
}

Console.WriteLine("\nSistema de Empréstimo/Devolução: ");
Emprestimo emp = new Emprestimo (
    new DateTime(2026, 3, 20),
    new DateTime(2026, 3, 22)
);

DateTime hoje = new DateTime(2026, 3, 25);
double multa = emp.CalcularMulta(hoje);
Console.WriteLine($"Valor da multa pr atraso: R$ {multa}");

Console.WriteLine("\nUsando o Biblioteca Relatorios: ");

DVD dvd1 = new DVD("Odisseia", "Christopher Nolan");
DVD dvd2 = new DVD("Barbie", "Greta Gerwig");

dvd1.Emprestar();
dvd2.Devolver();

List<IEmprestavel> itens = new List<IEmprestavel>();
itens.Add(dvd1);
itens.Add(dvd2);

int total = BibliotecaRelatorio.Total(itens);
double percentual = BibliotecaRelatorio.PercentualEmprestados(itens);

Console.WriteLine($"Total de livros emprestados: {total}");
Console.WriteLine($"Percentual: {percentual}%");
