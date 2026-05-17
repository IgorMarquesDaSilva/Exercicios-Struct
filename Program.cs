using ExerciciosStruct;

Console.WriteLine("ATIVIDADE - STRUCT EM C#");
Console.WriteLine();

JogadorFutebol jogador = new(
    nome: "Lucas Almeida",
    idade: 22,
    posicao: "Atacante",
    clube: "Fatec FC",
    numeroCamisa: 9,
    numeroGols: 15);

jogador.RegistrarNumeroCartoesAmarelos();
jogador.RegistrarNumeroCartoesAmarelos();
jogador.RegistrarNumeroCartoesVermelhos();
jogador.Imprimir();

EquipeEsports equipe = new(
    nome: "Fatec Gaming",
    jogo: "Valorant",
    pais: "Brasil",
    dataEstreia: new DateTime(DateTime.Now.Year, 3, 10),
    numeroJogadores: 5);

equipe.RegistrarCampeonatoVencido(5000);
equipe.RegistrarCampeonatoVencido(12000);
equipe.Imprimir();

Produto produto = new(
    codigo: 101,
    nome: "Teclado Gamer",
    categoria: "Informatica",
    preco: 250,
    quantidadeEstoque: 8);

produto.AplicarCupomDescontoValor(25);
produto.AplicarCupomDescontoPorcentagem(10);
produto.Imprimir();

Console.WriteLine($"Existe estoque para comprar 3 unidades? {(produto.VerificarQuantidadeEmEstoque(3) ? "Sim" : "Nao")}");
Console.WriteLine();

Professor professor = new(
    nome: "Marcos Souza",
    disciplina: "Estrutura de Dados",
    salario: 3500,
    cargaHorariaSemanal: 20);

professor.ReajusteSalarialEmValor(300);
professor.ReajusteSalarialEmPorcentagem(5);
professor.DescontoSalarialPorFaltaEmValor(100);
professor.DescontoSalarialPorFaltaEmPorcentagem(2);
professor.AumentarCargaHorariaDeTrabalho(
    horas: 5,
    reajuste: 8,
    reajusteEmPorcentagem: true);
professor.Imprimir();