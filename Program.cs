//Esercizio 1

var N = 10;
var somma = 0;

for (int i = 1; i <= N; i++)
{
    somma += i;  
}

Console.WriteLine(somma);

//Esercizio 2

var numero = 0;

while (numero <=100)
{
    if (numero % 2 == 0)
        Console.WriteLine(numero);
    numero ++;
    
}


//Esercizio 3

var secretNumber = 7;
var userInput = 0;

do
{
    Console.WriteLine("Input: " + userInput);
    userInput++;
} while (userInput != secretNumber);

Console.WriteLine("Complimenti! Hai indovinato il numero segreto!");



