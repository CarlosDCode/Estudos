using System;
using System.Globalization;
using System.Security.Cryptography;

/*OLÁ CARO AMIGO, ESTAREMOS MONTANDO UM MAPEAMENTO DOS ESTUDOS, TUDO QUE FOR FEITO APÓS SER
VALIDADO SERÁ COMENTADO, E ASSIM SEGUIREMOS PARA PROXIMO PASSO. ESPERO QUE APRECIEM ESSE "DIARIO"
VAMOS NESSA!.*/


/*// Basico de inserir texto
Console.WriteLine("Olá mundo!");
Console.WriteLine("Vamos dar inicio a jornada!");


Console.WriteLine("Insira seu nome");
//Para deixar o user adentar dados:
Console.ReadLine();
//E definimos oque o usario vai colocar pelas var.
string nome = Console.ReadLine();
//Verificar se deu certo.
//ja adentramos o metodo de usar var nos textos com o $ a frente.
Console.WriteLine($"Olá {nome}, seja bem vindo a jornada");

===========================**********************************=======================*/





/*//Aqui estamos estudando vetores, alem marcializar mais ainda CW e CR.

Console.WriteLine("Olá!\nInforme o seu nome, sua idade e seu sexo (M/F");

//O executor entra com as onformações no metodo ReadLine, e as informações sao armzenadas no vetores.
//A definição da tecla para trocar vetor e definido no Split ' '
string[] vet = Console.ReadLine().Split(' ');
string nome = vet[0];
//todo texto que não seja string usamos o .Parse para conversão.
int idade = int.Parse(vet[1]);
string sexo = vet[2];

Console.WriteLine($"Seja bem vindo {nome}, você tem {idade} anos e se considera {sexo.ToUpper()}.");

        //Vamos fazer outro vett para fixar mais ainda.
        Console.WriteLine($"{nome} informe sua cidade, estado em UF e altura: ");
        string[] vett = Console.ReadLine().Split(' ');

        string cidade = vett[0];
        string estado = vett[1];
        double altura = double.Parse(vett[2]);

        Console.WriteLine($"{nome}, você mora em {cidade.ToUpper(CultureInfo.InvariantCulture) } - {estado.ToUpper()}, e tem {altura} cm.");

*****************************************=============================*************************************************/



/*//Vamos testar operadores e comparativos.
int v1 = 10;
int v2 = 20;
//usaremos boll para validar os coperativos.
bool c1 = v1 > 10;
bool c2 = v1 == 10;
bool c3 = v2 <= 15;
bool c4 = v2 >= 17;

Console.WriteLine($"as afirmações são:\n{c1}\n{c2}\n{c3}\n{c4}");

//LEMBRETE && = "E". || = "OU". ! = "NÃO".    SENDO ! > && > ||

******************************================================********************************/


//Estudando If Else

/*string continuar = "S";

while (continuar == "S")
{
    Console.WriteLine("Insira um número: ");
    int valor = int.Parse(Console.ReadLine());

    if (valor < 0)
    {
        Console.WriteLine("Seu número é negativo!");
    }
    else if (valor == 0)
    {
        Console.WriteLine("Seu número é zero!");
    }
    else
    {
        Console.WriteLine("Seu número é positivo!");
    }

    Console.WriteLine("Deseja jogar novamente? S/N");
    continuar = Console.ReadLine().ToUpper();
}

Console.WriteLine("Programa encerrado!");
****************************-------------------------***********************/

//Aprendendo e testando funções.

/*namespace Funcoes
{
    class Program
    {
       static void Main(string[] args)
        {
            /*Console.WriteLine("Insira 3 numeros");
            int n1 = int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());
            int n3 = int.Parse(Console.ReadLine());

            int resultado = maior(n1, n2, n3);
            Console.WriteLine("O Maior número é: " + resultado);
        }

        static int maior(int a, int b, int c)
        {
            int m;
            if (a >= b && a >= c)
            {
                m = a;
            }
            else if (b >= a && b >= c)
            {
                m = b;
            }
            else
            {
                m = c;
            }
            return m;
        }
   
    Console.WriteLine("Insira um numero: ");
    double n1 = double.Parse(Console.ReadLine(), CultureInfo.InstalledUICulture);

    while (n1 >= 0.0){
    double raiz = Math.Sqrt(n1);
    Console.WriteLine(raiz.ToString("F3", CultureInfo.InvariantCulture));
    Console.WriteLine("Digite outro numero:");
    n1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    }


    }
    }
    }*/
//**********************************-------------------------************************************/

namespace Repeticao
{
    class Program
    {
        static void Main(string[] args)
        {

            /*string continuar = "S";
            while (continuar == "S"){

            Console.WriteLine("Seja bem vindo ao jogo de dados, como vamos chamar você?");
            string nome = Console.ReadLine();
            Console.WriteLine($"{nome}, quantos dados você vai jogar?");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Você tirou " + new Random().Next(1, 7)); }
                Console.WriteLine("Outro jogador vai tentar te vencer? S/N");
                continuar = Console.ReadLine().ToUpper();
                Console.WriteLine("Nos vemos na proxíma!");}

            
            }*/
        
        string cc = "S";
        while (cc == "S")
        {
        Console.WriteLine("Quantos números você quer somar?");
        int n = int.Parse(Console.ReadLine());
        int soma = 0;
        for (int i = 1; i <= n; i++)
            {
            Console.WriteLine("Valor: #{0}", i);
            int valor = int.Parse(Console.ReadLine());
            soma += valor;
            }

            Console.WriteLine("A soma dos valores é: " + soma);
            Console.WriteLine("Deseja somar outros números? S/N");
            cc = Console.ReadLine().ToUpper();

            Console.WriteLine("Nos vemos na proxíma!");
        }
        }
    }
}

