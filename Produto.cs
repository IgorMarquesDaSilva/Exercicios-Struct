namespace ExerciciosStruct;

public struct Produto
{
    public int Codigo;
    public string Nome;
    public string Categoria;
    public decimal Preco;
    public int QuantidadeEstoque;

    public Produto(
        int codigo,
        string nome,
        string categoria,
        decimal preco,
        int quantidadeEstoque)
    {
        Codigo = codigo;
        Nome = nome;
        Categoria = categoria;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
    }

    public void AplicarCupomDescontoValor(decimal valorDesconto)
    {
        if (valorDesconto > 0)
        {
            Preco -= valorDesconto;
        }

        if (Preco < 0)
        {
            Preco = 0;
        }
    }

    public void AplicarCupomDescontoPorcentagem(decimal porcentagem)
    {
        if (porcentagem > 0)
        {
            decimal desconto = Preco * (porcentagem / 100);
            AplicarCupomDescontoValor(desconto);
        }
    }

    public bool VerificarQuantidadeEmEstoque(int quantidadeDesejada)
    {
        return QuantidadeEstoque >= quantidadeDesejada;
    }

    public void Imprimir()
    {
        Console.WriteLine("===== Produto =====");
        Console.WriteLine($"Codigo: {Codigo}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Categoria: {Categoria}");
        Console.WriteLine($"Preco: R$ {Preco:F2}");
        Console.WriteLine($"Quantidade em estoque: {QuantidadeEstoque}");
        Console.WriteLine($"Possui 1 unidade em estoque? {(VerificarQuantidadeEmEstoque(1) ? "Sim" : "Nao")}");
        Console.WriteLine();
    }
}
