using System.Diagnostics;
using System.Diagnostics.Tracing;
using exercicios_POO_14_05.Models;
Console.Clear();

// Celular celular = new Celular();

// celular.Marca = "Xiaomi";
// celular.Modelo = "POCO X7 Pro";

// celular.Ligar();
// Thread.Sleep(1000);

// Console.Write($"Digite a bateria atual do {celular.Modelo}: ");
// celular.Bateria = int.Parse(Console.ReadLine());

// Thread.Sleep(1000);

// Console.Write("Deseja carregar o celular? ");
// string resposta = Console.ReadLine();

// if (resposta == "sim")
// {
//     while (celular.Bateria < 100)
//     {
//         celular.Carregar();
//         Console.WriteLine($"Carregando: {celular.Bateria}%");
//         Thread.Sleep(200);
//     }

//     celular.MostrarStatus();
// }
// else
// {
//     celular.MostrarStatus();
// }


// Filme filme = new Filme();

// Console.Write("Digite o nome do filme: ");
// filme.Titulo = Console.ReadLine();
// Console.Write("Digite o gênero do filme: ");
// filme.Genero = Console.ReadLine();
// Console.Write("Digite a duração do filme (hh:mm): ");
// filme.Duracao = TimeSpan.Parse(Console.ReadLine());

// filme.ExibirInformacoes();

// Console.Write("Deseja iniciar o filme? ");
// string resposta = Console.ReadLine();

// if (resposta == "sim")
// {
//     filme.IniciarFilme(filme.Duracao);
// }
// else
// {
//     Console.WriteLine("Filme não iniciado");
// }


// Jogo jogo = new Jogo();

// Console.Write("Nome do jogo: ");
// jogo.Nome = Console.ReadLine();

// Console.Write("Plataforma: ");
// jogo.Plataforma = Console.ReadLine();

// Console.Write("Deseja iniciar o jogo? ");
// string resposta = Console.ReadLine();
// int tempoDeJogo = 0;

// if (resposta == "sim")
// {
//     Console.WriteLine("Jogo iniciado");

//     while (true)
//     {
//         jogo.Jogar();
//         tempoDeJogo++;
//         Thread.Sleep(1000);

//         if (tempoDeJogo == 3 || tempoDeJogo == 6 || tempoDeJogo == 9)
//         {
//             jogo.Pontuacao++;
//         }
//         if (tempoDeJogo == 10)
//         {
//             break;
//         }
//     }
// }
// else
// {
//     Console.WriteLine("Jogo não iniciado");
// }

// jogo.SalvarProgresso(tempoDeJogo);
// jogo.MostrarPontuacao();


// Carro carro = new Carro();

// Console.Write("Marca do carro: ");
// carro.Marca = Console.ReadLine();
// Console.Write("Modelo do carro: ");
// carro.Modelo = Console.ReadLine();

// carro.VelocidadeAtual = 50;
// carro.ExibirVelocidade();

// Console.WriteLine("1 - Acelerar | 2 - Frear");
// int pedal = int.Parse(Console.ReadLine());

// switch (pedal)
// {
//     case 1:
//         carro.Acelerar();
//         break;
//     case 2:
//         carro.Frear();
//         break;
//     default:
//         Console.WriteLine("Opção Inválida, carro explodiu");
//         break;
// }


// Aluno aluno = new Aluno();

// Console.Write("Nome do aluno: ");
// aluno.Nome = Console.ReadLine();

// while (true)
// {
//     Console.Write($"1° nota de {aluno.Nome}: ");
//     aluno.NotaUm = double.Parse(Console.ReadLine());
//     Console.Write($"2° nota de {aluno.Nome}: ");
//     aluno.NotaDois = double.Parse(Console.ReadLine());

//     if (aluno.NotaUm <= 0 || aluno.NotaUm >= 10 || aluno.NotaDois <= 0 || aluno.NotaDois >= 10)
//     {
//         Console.WriteLine("Nota(s) inválida(s). Correto -> 0-10");
//         break;
//     }

//     aluno.Verificacao();
//     break;
// }


// Retangulo retangulo = new Retangulo();

// Console.Write("Base do retângulo: ");
// retangulo.Base = double.Parse(Console.ReadLine());
// Console.Write("Altura do retângulo: ");
// retangulo.Altura = double.Parse(Console.ReadLine());

// Console.WriteLine($@"Área: {retangulo.CalcularArea()}cm²
// Perímetro: {retangulo.CalcularPerimetro()}cm");


// Funcionario funcionario = new Funcionario();

// Console.Write("Digite o nome do funcionário: ");
// funcionario.Nome = Console.ReadLine();

// Console.Write($"Qual o salário de {funcionario.Nome}: R$");
// double valor = double.Parse(Console.ReadLine());
// funcionario.DefinirSalario(valor);

// funcionario.DadosFuncionario();

// Console.Write($"Aumento para {funcionario.Nome} em %: ");
// double porcentagem = double.Parse(Console.ReadLine());
// funcionario.AumentarSalario(porcentagem);

// funcionario.DadosFuncionario();


// Livro livro = new Livro();

// Console.Write("Título do livro: ");
// livro.Titulo = Console.ReadLine();

// Console.Write("Autor: ");
// livro.Autor = Console.ReadLine();

// livro.EmprestarLivro();
// livro.EmprestarLivro();
// livro.DevolverLivro();
// livro.DevolverLivro();


// Animal animal = new Animal();

// Console.WriteLine(@"Escolha um animal:
// cachorro
// gato
// vaca
// pato
// pernilongo
// ");
// animal.Nome = Console.ReadLine();

// animal.EmitirSom();


// Pedido pedido = new Pedido();

// Console.Write("Digite o número do pedido: ");
// pedido.Numero = int.Parse(Console.ReadLine());
// Console.Write("Digite o nome do produto: ");
// pedido.Produto = Console.ReadLine();
// Console.Write($"Digite a quantidade de {pedido.Produto}: ");
// pedido.Quantidade = int.Parse(Console.ReadLine());
// Console.Write($"Digite o preço por unidade de {pedido.Produto}: R$");
// pedido.PrecoUnitario = double.Parse(Console.ReadLine());

// pedido.DadosDoPedido();


SistemaLoja sistemaLoja = new SistemaLoja("", 0, 0);

int opcao = 0;

while (opcao != 3)
{
    Console.Write(@$"Selecione uma opção
1 - Adicionar Produto
2 - Ver Estoque
3 - Sair | Opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Clear();

            Console.Write("Nome do Produto: ");
            sistemaLoja.NomeDoProduto = Console.ReadLine();
            Console.Write("Quantidade de Produto(s): ");
            sistemaLoja.QuantidadeDeProdutos = int.Parse(Console.ReadLine());
            Console.Write("Preço Unitário: R$");
            sistemaLoja.PrecoUnitario = double.Parse(Console.ReadLine());

            sistemaLoja.AdicionarProduto();
            Console.WriteLine("Produto adicionado");
            break;

        case 2:
            Console.Clear();
            sistemaLoja.MostrarProdutos();
            break;

        case 3:
            Console.Clear();
            Console.WriteLine("Saindo..");
            break;

        default:
            Console.Clear();
            Console.WriteLine("Opção inválida");
            break;
    }
}