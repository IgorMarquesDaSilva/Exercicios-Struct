namespace ExerciciosStruct;

public struct Professor
{
    public string Nome;
    public string Disciplina;
    public decimal Salario;
    public int CargaHorariaSemanal;
    public int QuantidadeFaltas;

    public Professor(
        string nome,
        string disciplina,
        decimal salario,
        int cargaHorariaSemanal)
    {
        Nome = nome;
        Disciplina = disciplina;
        Salario = salario;
        CargaHorariaSemanal = cargaHorariaSemanal;
        QuantidadeFaltas = 0;
    }

    public void ReajusteSalarialEmValor(decimal valor)
    {
        if (valor > 0)
        {
            Salario += valor;
        }
    }

    public void ReajusteSalarialEmPorcentagem(decimal porcentagem)
    {
        if (porcentagem > 0)
        {
            Salario += Salario * (porcentagem / 100);
        }
    }

    public void DescontoSalarialPorFaltaEmValor(decimal valorPorFalta)
    {
        if (valorPorFalta > 0)
        {
            QuantidadeFaltas++;
            Salario -= valorPorFalta;
            CorrigirSalarioNegativo();
        }
    }

    public void DescontoSalarialPorFaltaEmPorcentagem(decimal porcentagem)
    {
        if (porcentagem > 0)
        {
            QuantidadeFaltas++;
            Salario -= Salario * (porcentagem / 100);
            CorrigirSalarioNegativo();
        }
    }

    public void AumentarCargaHorariaDeTrabalho(int horas, decimal reajuste, bool reajusteEmPorcentagem)
    {
        if (horas <= 0)
        {
            return;
        }

        CargaHorariaSemanal += horas;

        if (reajusteEmPorcentagem)
        {
            ReajusteSalarialEmPorcentagem(reajuste);
        }
        else
        {
            ReajusteSalarialEmValor(reajuste);
        }
    }

    public void Imprimir()
    {
        Console.WriteLine("===== Professor =====");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Disciplina: {Disciplina}");
        Console.WriteLine($"Salario: R$ {Salario:F2}");
        Console.WriteLine($"Carga horaria semanal: {CargaHorariaSemanal} horas");
        Console.WriteLine($"Quantidade de faltas: {QuantidadeFaltas}");
        Console.WriteLine();
    }

    private void CorrigirSalarioNegativo()
    {
        if (Salario < 0)
        {
            Salario = 0;
        }
    }
}
