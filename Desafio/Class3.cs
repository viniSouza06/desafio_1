
namespace Desafio;
internal class Class3
{
    public void Calculadora()
    {
        double num1 = double.Parse(Console.ReadLine());
        double num2 = double.Parse(Console.ReadLine());

        double soma = num1 + num2;
        Console.WriteLine($"A soma é{soma}");
        
        double subtracao = num1 - num2;
        Console.WriteLine($"A subtração é {subtracao}");
        
        double multiplicacao = num1 * num2;
        Console.WriteLine($"A multiplicação é {multiplicacao}");

        if (num2 != 0) Console.WriteLine($"A divisão é {num1 / num2}");
        else Console.WriteLine("Não pode dividir por 0");

        double media = soma / 2;
        Console.WriteLine($"a media entre eles é {media}");

    }
}
