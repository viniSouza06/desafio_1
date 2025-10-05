namespace Desafio;
internal class Class4
{
    public void TamanhoPalavra()
    {
        string palavra = Console.ReadLine();
        int cont = 0;

        foreach (char letra in palavra)
        {
            if (letra != ' ')
            {
                cont++;
            }
        }
        Console.WriteLine($"tem {cont} caracteres");
    }
}
