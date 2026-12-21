//Anotações: 
//$ = coloca variável dentro do texto

// Screen Sound
string mensagemDeBoasVindas = "Boas Vindas ao Screen Sound";
Console.WriteLine(mensagemDeBoasVindas);

// Desafio da aula 01
    //Criando variável curso e apresentando-a
string curso = "C#: criando sua primeira aplicação";
Console.WriteLine(curso);

 //Criando variáveis nome e sobrenome e, apresentando-as
string nome = "Guilherme";
string sobrenome = "Schmoller"; 
Console.WriteLine($"{nome} {sobrenome}");

//Coletando variáveis nome e sobrenome e, apresentando-as
Console.WriteLine("Qual é o seu nome?");
string nome1 = Console.ReadLine();
Console.WriteLine("Qual é o seu sobrenome?");
string sobrenome1 = Console.ReadLine();
Console.WriteLine($"Bora, {nome1} {sobrenome1}");


