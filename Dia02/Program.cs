//**************************************************************
////ANOTAÇÕES:
////$ = coloca variável dentro do texto
//**************************************************************

//**************************************************************
//// DESAFIO DA AULA 01:
//    //Criando variável curso e apresentando-a
//string curso = "C#: criando sua primeira aplicação";
//Console.WriteLine(curso);

// //Criando variáveis nome e sobrenome e, apresentando-as
//string nome = "Guilherme";
//string sobrenome = "Schmoller"; 
//Console.WriteLine($"{nome} {sobrenome}");

////Coletando variáveis nome e sobrenome e, apresentando-as
//Console.WriteLine("Qual é o seu nome?");
//string nome1 = Console.ReadLine();
//Console.WriteLine("Qual é o seu sobrenome?");
//string sobrenome1 = Console.ReadLine();
//Console.WriteLine($"Bora, {nome1} {sobrenome1}");
//**************************************************************

// Screen Sound
string mensagemDeBoasVindas = "Boas Vindas ao Screen Sound";

void ExibirMensagemDeBoasVindas()
{
    Console.WriteLine(@"

░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    Console.WriteLine(mensagemDeBoasVindas);
}

void ExibirOpcoesDoMenu()
{
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
 
    switch (opcaoEscolhidaNumerica)
    {
        case 1: Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        case 2: Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        case 3: Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        case 4: Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        case -1: Console.WriteLine("Tchau tchau :) " + opcaoEscolhidaNumerica);
            break;
        default: Console.WriteLine("Opção inválida");
            break;
    }
}

ExibirMensagemDeBoasVindas();
ExibirOpcoesDoMenu();

//**************************************************************
//DESAFIOS DA AULA 02:

//Desafio 01:
int notaMedia = 5;
if (notaMedia >= 5)
{
    Console.WriteLine("Nota suficiente para aprovação");
}

//Desafio 02:
string nomeAluno = "Guilherme";
Console.WriteLine($"Olá, {nomeAluno}!");

//Desafio 03:

// 1. A função: só fica guardada, esperando alguém chamar
string VerificarNumero(int numero)
{
    if (numero > 0)
    {
        return "Positivo";
    }
    else if (numero < 0)
    {
        return "Negativo";
    }
    else
    {
        return "Zero";
    }
}

// 2. Pergunta e lê o número
Console.WriteLine("Digite um número: ");
string numeroDigitado = Console.ReadLine()!;
int numeroConvertido = int.Parse(numeroDigitado);

// 3. Chama a função e guarda a resposta
string resposta = VerificarNumero(numeroConvertido);

// 4. Mostra a resposta
Console.WriteLine(resposta);

 
