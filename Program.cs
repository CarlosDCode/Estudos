using System;

{
    /*Aqui estamos estudando vetores, alem marcializar 
    mais ainda CW e CR*/

    Console.WriteLine("Olá!\nInforme o seu nome, sua idade e seu sexo (M/F");

    //O executor entra com as onformações no metodo ReadLine, e as informações sao armzenadas no vetores.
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

    Console.WriteLine($"{nome}, você mora em {cidade.ToUpper() } - {estado.ToUpper()}, e tem {altura} cm.");

}