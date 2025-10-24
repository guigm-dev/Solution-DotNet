//----------Inicio--------------------------------------------------------------------------------------
/*
using System.Net;

Console.WriteLine("E aí!");
*/
//------------------------------------------------------------------------------------------------------



//----------Data Types, Variables and Constants---------------------------------------------------------
/*
var idade = 18446744073709551615;
Console.WriteLine(idade);

byte idadeA = 255;
Console.WriteLine(idadeA);

short idadeB = 32767;
Console.WriteLine(idadeB);

int idadeC = 2147483647;
Console.WriteLine(idadeC);

uint idadeD = 4294967295;
Console.WriteLine(idadeD);

long idadeE = 9223372036854775807;
Console.WriteLine(idadeE);

ulong idadeF = 18446744073709551615;
Console.WriteLine(idadeF);

char letra = 'G';
Console.WriteLine(letra);

string nome = "Guilherme";
Console.WriteLine(nome);

bool valor = true;
Console.WriteLine(valor);

const bool valorA = false;
Console.WriteLine(valorA);
*/
//------------------------------------------------------------------------------------------------------



//----------Comments------------------------------------------------------------------------------------

// Comentário de linha única.

/*
Comentário de múltiplas linhas.
Linha 1
Linha 2
...
*/

//------------------------------------------------------------------------------------------------------



//----------Arithmetic operators------------------------------------------------------------------------
/*
var soma1 = 1 + 2;
Console.WriteLine(soma1);

var valor1 = 1f;
var valor2 = 2f;
var soma2 = valor1 + valor2;
Console.WriteLine(soma2);

var subtracao = valor1 - valor2;
Console.WriteLine(subtracao);

var multiplicacao = valor1 * valor2;
Console.WriteLine(multiplicacao);

float divisao = valor1 / valor2;
Console.WriteLine(divisao);
*/
//------------------------------------------------------------------------------------------------------



//----------Relational operators------------------------------------------------------------------------
/*
bool sentenceA = 2 == 3;
Console.WriteLine(sentenceA);

bool sentenceB = 2 != 3;
Console.WriteLine(sentenceB);

bool sentenceC = 2 > 3;
Console.WriteLine(sentenceC);

bool sentenceD = 2 >= 3;
Console.WriteLine(sentenceD);

bool sentenceE = 2 < 3;
Console.WriteLine(sentenceE);

bool sentenceF = 2 <= 3;
Console.WriteLine(sentenceF);
*/
//---------------------------------------------------------------------------------------------------



//----------Logical operators------------------------------------------------------------------------
/*
//Logical negation operator
Console.WriteLine(!true);

//Conditional logical AND operator
Console.WriteLine(true&&false);

//Conditional logical OR operator
Console.WriteLine(true||false);
*/
//------------------------------------------------------------------------------------------------------



//----------Ternary conditional operator----------------------------------------------------------------
/*
bool cadastro = true;
string status = cadastro ? "Cadastro ativo" : "Cadastro inativo";
Console.WriteLine(status);
*/
//------------------------------------------------------------------------------------------------------



//----------Functions-----------------------------------------------------------------------------------
/*
var nome1 = "Nada";
void NomeCompleto1()
{
    nome1 = "Guilherme Greco Mendes";
}
Console.WriteLine(nome1);
NomeCompleto1();
Console.WriteLine(nome1);


var nome2 = "Nada";
void NomeCompleto2(string a, string b)
{
    nome2 = a + " " + b;
}
Console.WriteLine(nome2);
NomeCompleto2("Guilherme", "Greco Mendes");
Console.WriteLine(nome2);


string NomeCompleto3()
{
    return "Guilherme Greco Mendes";
}
var nome3 = NomeCompleto3();
Console.WriteLine(nome3);


string NomeCompleto4(string a, string b)
{
    return a + " " + b;
}
var nome4 = NomeCompleto4("Guilherme", "Greco Mendes");
Console.WriteLine(nome4);
*/
//------------------------------------------------------------------------------------------------------



//----------Collections---------------------------------------------------------------------------------
/*
//ArrayList
using System.Collections;
var arrayList = new ArrayList();
Console.WriteLine("------------------------------------------------");
foreach (var item in arrayList)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
arrayList.Add(1);
foreach (var item in arrayList)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
arrayList.Add("Guilherme");
foreach (var item in arrayList)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
arrayList.Add(false);
foreach (var item in arrayList)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
arrayList.RemoveAt(1);
foreach (var item in arrayList)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
*/

/*
//Typed Array
Console.WriteLine("------------------------------------------------");
var arrayTipado1 = new int[3] { 1, 2, 3 };
foreach (var item in arrayTipado1)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
arrayTipado1[0] = 5;
foreach (var item in arrayTipado1)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
Array.Resize(ref arrayTipado1, 4);
foreach (var item in arrayTipado1)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");

var arrayTipado2 = new int[3];
foreach (var item in arrayTipado2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
*/

/*
//List
var lista = new List<int>(10) { 0,1,2,3,4,5 };
Console.WriteLine("------------------------------------------------");
Console.WriteLine(lista.Count);
foreach (var item in lista)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
lista.Add(6);
Console.WriteLine(lista.Count);
foreach (var item in lista)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
lista.RemoveAt(4);
Console.WriteLine(lista.Count);
foreach (var item in lista)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
*/

/*
//Dictionary
var dic = new Dictionary<int, string>() { { 0, "Gui" }, { 1, "Bil" } };
Console.WriteLine("------------------------------------------------");
foreach (var item in dic)
{
    Console.WriteLine(item);
}
dic.Add(2, "Rorinha");
Console.WriteLine("------------------------------------------------");
foreach (var item in dic)
{
    Console.WriteLine(item);
}
dic[3] = "Isa";
Console.WriteLine("------------------------------------------------");
foreach (var item in dic)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
foreach (var item in dic)
{
    Console.WriteLine(item.Key);
}
Console.WriteLine("------------------------------------------------");
foreach (var item in dic)
{
    Console.WriteLine(item.Value);
}
Console.WriteLine("------------------------------------------------");
*/

/*
//Queue
using System.Collections;
Console.WriteLine("------------------------------------------------");
var queue1 = new Queue();
queue1.Enqueue(1);
queue1.Enqueue("Gui");
queue1.Enqueue('a');
foreach (var item in queue1)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
var queue2 = new Queue<string>();
queue2.Enqueue("Biel");
queue2.Enqueue("Gui");
queue2.Enqueue("Aurorinha");
foreach (var item in queue2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
Console.WriteLine(queue2.Peek());
Console.WriteLine("------------------------------------------------");
foreach (var item in queue2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
Console.WriteLine(queue2.Dequeue());
Console.WriteLine(queue2.Peek());
Console.WriteLine("------------------------------------------------");
foreach (var item in queue2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
*/

/*
//Stack
using System.Collections;
Console.WriteLine("------------------------------------------------");
var stack1 = new Stack();
stack1.Push(1);
stack1.Push("Gui");
stack1.Push('a');
foreach (var item in stack1)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
var stack2 = new Stack<string>();
stack2.Push("Biel");
stack2.Push("Gui");
stack2.Push("Aurorinha");
foreach (var item in stack2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
Console.WriteLine(stack2.Peek());
Console.WriteLine("------------------------------------------------");
foreach (var item in stack2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
Console.WriteLine(stack2.Pop());
Console.WriteLine(stack2.Peek());
Console.WriteLine("------------------------------------------------");
foreach (var item in stack2)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------------------------");
*/
//------------------------------------------------------------------------------------------------------



//----------Estruturas de controle------------------------------------------------------------------------------------
/*
//IF/ELSE IF/ELSE
var diaDaSemana = 0;
if (diaDaSemana == 0)
{
    Console.WriteLine("Hoje é domingo.");
}
else if (diaDaSemana == 1)
{
    Console.WriteLine("Hoje é segunda.");
}
else if (diaDaSemana == 2)
{
    Console.WriteLine("Hoje é terça.");
}
else if (diaDaSemana == 3)
{
    Console.WriteLine("Hoje é quarta.");
}
else if (diaDaSemana == 4)
{
    Console.WriteLine("Hoje é quinta.");
}
else if (diaDaSemana == 5)
{
    Console.WriteLine("Hoje é sexta.");
}
else if (diaDaSemana == 6)
{
    Console.WriteLine("Hoje é sábado.");
}
else
{
    Console.WriteLine("Dia da semana inválido.");
}
*/

/*
//Switch
var diaDaSemana = 0;
switch (diaDaSemana)
{
    case 0:
        {
            Console.WriteLine("Hoje é domingo.");
            break;
        }
    case 1:
        {
            Console.WriteLine("Hoje é segunda.");
            break;
        }
    case 2:
        {
            Console.WriteLine("Hoje é terça.");
            break;
        }
    case 3:
        {
            Console.WriteLine("Hoje é quarta.");
            break;
        }
    case 4:
        {
            Console.WriteLine("Hoje é quinta.");
            break;
        }
    case 5:
        {
            Console.WriteLine("Hoje é sexta.");
            break;
        }
    case 6:
        {
            Console.WriteLine("Hoje é sábado.");
            break;
        }
    default:
        {
            Console.WriteLine("Dia da semana inválido.");
            break;
        }
}
*/

/*
//For
var lista = new List<string>() { "Gui", "Aluno", "Csharp" };
for (var i = 0; i < lista.Count; i++)
{
    Console.WriteLine(lista[i]);
}
*/

/*
//Foreach
var lista = new List<string>() { "Gui", "Aluno", "Csharp" };
foreach (var item in lista)
{
    Console.WriteLine(item);
}

foreach (var letra in "Guilherme Greco")
{
    Console.WriteLine(letra);
}
*/

/*
//While/Do While
var i = 3;
while (i < 2)
{
    Console.WriteLine(i);
    i++;
}

var j = 3;
do
{
    Console.WriteLine(j);
    j++;
} while (j < 2);
*/

/*
//Break/Continue
var i = 0;
while (i < 5)
{
    if (i < 2)
    {
        Console.WriteLine("Continuando...");
        i++;
        continue;
    }
    Console.WriteLine("var i =" + i);
    i++;
    if (i == 2)
    {
        Console.WriteLine("Valor de i é 2.");
        break;
    }
}
*/
//------------------------------------------------------------------------------------------------------