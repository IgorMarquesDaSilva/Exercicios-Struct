namespace ExerciciosStruct;

public struct JogadorFutebol
{
    public string Nome;
    public int Idade;
    public string Posicao;
    public string Clube;
    public int NumeroCamisa;
    public int NumeroGols;
    public int NumeroCartoesAmarelos;
    public int NumeroCartoesVermelhos;

    public JogadorFutebol(
        string nome,
        int idade,
        string posicao,
        string clube,
        int numeroCamisa,
        int numeroGols)
    {
        Nome = nome;
        Idade = idade;
        Posicao = posicao;
        Clube = clube;
        NumeroCamisa = numeroCamisa;
        NumeroGols = numeroGols;
        NumeroCartoesAmarelos = 0;
        NumeroCartoesVermelhos = 0;
    }

    public void RegistrarNumeroCartoesAmarelos()
    {
        NumeroCartoesAmarelos++;
    }

    public void RegistrarNumeroCartoesVermelhos()
    {
        NumeroCartoesVermelhos++;
    }

    public bool VerificarVinculoClube()
    {
        return !string.IsNullOrWhiteSpace(Clube);
    }

    public void Imprimir()
    {
        Console.WriteLine("===== Jogador de Futebol =====");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Idade: {Idade}");
        Console.WriteLine($"Posicao: {Posicao}");
        Console.WriteLine($"Clube: {(VerificarVinculoClube() ? Clube : "Sem clube")}");
        Console.WriteLine($"Numero da camisa: {NumeroCamisa}");
        Console.WriteLine($"Gols: {NumeroGols}");
        Console.WriteLine($"Cartoes amarelos: {NumeroCartoesAmarelos}");
        Console.WriteLine($"Cartoes vermelhos: {NumeroCartoesVermelhos}");
        Console.WriteLine();
    }
}
