/*
1.1 Pętla while

using System.Dynamic;

int count = 0;
while (count < 5)
{
    Console.WriteLine($"Iteration number {count}");
    count++
}

Zadanie 1
string password;
do
{
    Console.Write("Podaj hasło: ");
    password = Console.ReadLine();


} while (password !="admin123");
Console.WriteLine("Zalogowano pomyślnie! ");

1.2 Pętla do...while
string password;
do
{
    Console.Write("Podaj hasło: ");
    password = Console.ReadLine();


} while (password !="admin123");
Console.WriteLine("Zalogowano pomyślnie! ");

Zadanie 2
int number;
do
{
    Console.Write("Podaj liczbę większą od 0 ");
    string usernumber = Console.ReadLine();
    int.TryParse(usernumber, out number);
    if (number >= 0)
    {
        Console.WriteLine("Podaleś dobrą liczbę ");
    }
    else
    {
        Console.WriteLine("Podałeś złą liczbę z zakresu ");
    }
} while (number <=0);


1.3 Pętla foreach
string[] fruits = { "jabłko", "banan", "gruszka" };
foreach (string fruit in fruits)
{
    Console.writeline($"Owoc: {fruit}");
}
Zadanie 3
string[] cities= {"New York", "Warsaw", "Budapest", "Praha", "Wienn"};
foreach (string city in cities)
{
    Console.WriteLine($"City: {city}");
}


const int requiredLoginAge = 14;
const int requiredAddCard = 18;
const string accessDenied =" You must be at least 14 years old.";
const string accessAllowed = "Welcome to shop.";
const string addCardRestriction = "You must be 18 years old to register a SIM card";

int age;

    Console.WriteLine("What is your age?");
    string usernumber = Console.ReadLine();
    int.TryParse(usernumber, out age);
    if(age >= requiredAddCard || age<requiredAddCard)
    {
        Console.WriteLine(accessAllowed);
        Console.WriteLine(addCardRestriction);
    }
    else if (age >= requiredLoginAge)
    {
        Console.WriteLine(accessAllowed);
    }
    else
    {
        Console.WriteLine(accessDenied);
    }


*/
