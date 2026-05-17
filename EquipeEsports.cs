namespace ExerciciosStruct;

public struct EquipeEsports
{
    public string Nome;
    public string Jogo;
    public string Pais;
    public DateTime DataEstreia;
    public int NumeroJogadores;
    public int NumeroCampeonatosVencidos;
    public decimal ValorTotalPremiacoes;

    public EquipeEsports(
        string nome,
        string jogo,
        string pais,
        DateTime dataEstreia,
        int numeroJogadores)
    {
        Nome = nome;
        Jogo = jogo;
        Pais = pais;
        DataEstreia = dataEstreia;
        NumeroJogadores = numeroJogadores;
        NumeroCampeonatosVencidos = 0;
        ValorTotalPremiacoes = 0;
    }

    public void RegistrarCampeonatoVencido(decimal valorPremio)
    {
        NumeroCampeonatosVencidos++;
        AtualizarValorTotalPremiacoes(valorPremio);
    }

    public void AtualizarValorTotalPremiacoes(decimal valor)
    {
        if (valor > 0)
        {
            ValorTotalPremiacoes += valor;
        }
    }

    public string VerificarAnoEstreia()
    {
        if (DataEstreia.Year == DateTime.Now.Year)
        {
            return "Novata";
        }

        return "Veterana";
    }

    public void Imprimir()
    {
        Console.WriteLine("===== Equipe de E-sports =====");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Jogo: {Jogo}");
        Console.WriteLine($"Pais: {Pais}");
        Console.WriteLine($"Data de estreia: {DataEstreia:dd/MM/yyyy}");
        Console.WriteLine($"Classificacao: {VerificarAnoEstreia()}");
        Console.WriteLine($"Numero de jogadores: {NumeroJogadores}");
        Console.WriteLine($"Campeonatos vencidos: {NumeroCampeonatosVencidos}");
        Console.WriteLine($"Total de premiacoes: R$ {ValorTotalPremiacoes:F2}");
        Console.WriteLine();
    }
}
