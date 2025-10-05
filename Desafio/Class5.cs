namespace Desafio;
internal class Class5
{
    public void ValidarPlaca()
    {
        Console.Write("Digite a placa: ");
        string placa = Console.ReadLine();

        placa = placa.Replace(" ", "");
        placa = placa.Replace("-", "");
        bool validarTamanho;
        if (placa.Length != 7) validarTamanho = false;
        else validarTamanho = true;
            placa = placa.ToUpper();

        string parteLetras = placa.Substring(0, 3);
        string parteNumeros = placa.Substring(3);

        bool letrasOk = parteLetras.All(Char.IsLetter);
        bool numerosOk = parteNumeros.All(Char.IsDigit);

        if (letrasOk && numerosOk && validarTamanho)
        {
            Console.WriteLine(true);

        }
        else
        {
            Console.WriteLine(false);
        }
    }
}
