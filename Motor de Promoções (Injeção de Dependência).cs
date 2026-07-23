using System;

// Interface
public interface IDesconto
{
    double Calcular(double valorBase);
}

// Desconto de Estudante (20%)
public class DescontoEstudante : IDesconto
{
    public double Calcular(double valorBase)
    {
        return valorBase * 0.80;
    }
}

// Desconto Sazonal (15%)
public class DescontoSazonal : IDesconto
{
    public double Calcular(double valorBase)
    {
        return valorBase * 0.85;
    }
}

// Sem desconto
public class SemDesconto : IDesconto
{
    public double Calcular(double valorBase)
    {
        return valorBase;
    }
}

// Classe Venda
public class Venda
{
    private IDesconto desconto;

    public Venda(IDesconto desconto)
    {
        this.desconto = desconto;
    }

    public double CalcularValorFinal(double valorBase)
    {
        return desconto.Calcular(valorBase);
    }
}

// Programa Principal
class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("=====================================");
        Console.WriteLine("      MOTOR DE PROMOÇÕES");
        Console.WriteLine("=====================================\n");

        Console.Write("Digite o valor da venda: R$ ");
        double valor = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nEscolha o tipo de desconto:");
        Console.WriteLine("1 - Estudante (20%)");
        Console.WriteLine("2 - Sazonal (15%)");
        Console.WriteLine("3 - Sem desconto");
        Console.Write("\nOpção: ");

        int opcao = Convert.ToInt32(Console.ReadLine());

        IDesconto tipoDesconto;

        switch (opcao)
        {
            case 1:
                tipoDesconto = new DescontoEstudante();
                break;

            case 2:
                tipoDesconto = new DescontoSazonal();
                break;

            default:
                tipoDesconto = new SemDesconto();
                break;
        }

        Venda venda = new Venda(tipoDesconto);

        double valorFinal = venda.CalcularValorFinal(valor);

        Console.WriteLine("\n==============================");
        Console.WriteLine($"Valor Original : R$ {valor:F2}");
        Console.WriteLine($"Valor Final    : R$ {valorFinal:F2}");
        Console.WriteLine("==============================");

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}