namespace Desafio;
public class Class2
{
    public void ConcatenarNome()
    {
        Console.WriteLine("Digite seu nome: ");
        string nome = Console.ReadLine();
        Console.WriteLine("Digite seu sobrenome: ");
        string sobrenome = Console.ReadLine();
        string nomeCompleto = nome + " " + sobrenome;
        Console.WriteLine(nomeCompleto);
    }
}
