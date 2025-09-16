
//string para armazenar texto

//Atalho de comentário : ctrl + k + c
string nome = "giovanny borba";

// tipo de variável para valores inteiros inteiros: 1, 2 e etc
int idade = 17;

//
float altura = 1.75f;
double preco = 17.5;
decimal saldo = 1000.50m;

// 
bool estudante = true;

// 
char genero = 'm';

//
const double pi = 3.14;]

//forma 1
Console.WriteLine(nome);

//forma 2
Console.WriteLine($"O {nome} tem {idade} anos ");

//forma 3 -
Console.WriteLine("O " + nome + "tem" + idade + " anos.");

//Utilizando \n para pular uma linha
// Semelhante ao <br> do HTML que já utilizamos
Console.WriteLine($"\n O valor de pi é: {pi}");