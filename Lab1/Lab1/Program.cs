/*
// 1.1 Pętla while

using System.Dynamic;

int count = 0;
while (count < 5)
{
    Console.WriteLine($"Iteration number {count}");
    count++
}

// Zad 1
string password;
do
{
    Console.Write("Podaj hasło: ");
    password = Console.ReadLine(); 
    
    
} while (password !="admin123");
Console.WriteLine("Zalogowano pomyślnie! ");

//1.2 Pętla do...while
string password;
do
{
    Console.Write("Podaj hasło: ");
    password = Console.ReadLine(); 
    
    
} while (password !="admin123");
Console.WriteLine("Zalogowano pomyślnie! ");

/ Zad 2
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

/*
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
*/