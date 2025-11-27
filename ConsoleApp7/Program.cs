Console.WriteLine("Zadanie 1");
int suma = 0;
for (int i = 0; i <= 10; i++)//zmieniono warunek z i < 10 na i <= 10
{
    suma += i;
}
Console.WriteLine($"Suma: {suma}");
//Kod nie obliczał sumy liczb od 0 do 10 włącznie, ponieważ pętla for kończyła się na 9 (i < 10).


Console.WriteLine("Zadanie 2");
string haslo = "TajneHaslo123";
string wprowadzoneHaslo = "TajneHaslo123";//Zmieniono wprowadzoneHaslo na poprawne hasło
if (haslo == wprowadzoneHaslo)
{ 
    Console.WriteLine("Dostęp przyznany");
}
else
{
    Console.WriteLine("Błędne hasło");
}
//Kod zawsze wyświetlał "Błędne hasło", ponieważ wprowadzoneHaslo nie zgadzało się z haslo.


Console.WriteLine("Zadanie 3");
int bok = 5;
int pole = bok * bok; // Poprawiono obliczanie pola kwadratu, obliczalo obwód a nie pole
Console.WriteLine($"Pole kwadratu: {pole}");


Console.WriteLine("Zadanie 4");
int celsjusz = 25;
int fahrenheit = celsjusz * 9 / 5 + 32;
Console.WriteLine($"{celsjusz}°C = {fahrenheit}°F");//chyba dobrze


Console.WriteLine("Zadanie 5");
int wiek = 18;
if (wiek >= 18)//Poprawiono warunek z wiek > 18 na wiek >= 18
{ 
    Console.WriteLine("Możesz głosować");
}
else
{
   Console.WriteLine("Nie możesz głosować");

}
//Kod nie pozwalał osobom w wieku 18 lat głosować, ponieważ warunek sprawdzał tylko wiek większy niż 18 (wiek > 18).

Console.WriteLine("Zadanie 6");
int a = 48, b = 18;
int temp;
if (b != 0)//powwinno byc if zamiast while
{
    temp = a % b;

    a = b;

    b = a;

}
Console.WriteLine($"NWD: {a}");
//Kod nie obliczał poprawnie NWD, ponieważ pętla while była niepoprawnie skonstruowana i mogła prowadzić do nieskończonej pętli.




Console.WriteLine("Zadanie 7");
string wyraz1 = "listen";
string wyraz2 = "silent";
char[] tablica1 = wyraz1.ToCharArray();
char[] tablica2 = wyraz2.ToCharArray();
Array.Sort(tablica1);
Array.Sort(tablica2);
bool czyAnagram = tablica1.SequenceEqual(tablica2);
Console.WriteLine(czyAnagram ? "Anagram" : "Nie anagram");

//Kod nie działał poprawnie, ponieważ porównanie tablic znaków za pomocą operatora '==' sprawdzało referencje, a nie zawartość tablic.


Console.WriteLine("Zadanie 8");
string tekst = "programowanie";
Dictionary<char, int> wystapienia = new Dictionary<char, int>();
foreach (char znak in tekst)
{
    if (wystapienia.ContainsKey(znak))
    {
        wystapienia[znak]++;
    }
    else
    { 
        wystapienia[znak] = 1;//tu powinno byc wystapienia[znak] = 1 zamiast wystapienia[znak] = 0
    }
}
Console.WriteLine("Wystąpienia znaków:");
foreach (var para in wystapienia)
{
    Console.WriteLine($"{para.Key}: {para.Value}");
}

Console.WriteLine("Zadanie 9");
Random rand = new Random();
List<int> liczby = new List<int>();
while (liczby.Count < 10)
{
    int losowa = rand.Next(1, 50);
    if (!liczby.Contains(losowa))
    {
        liczby.Add(losowa);
    }
}

Console.WriteLine("Zadanie 10");
string zdanie = "Programowanie w C# jest ciekawe";
string[] slowa = zdanie.Split(' ');
string odwrocone = "";
for (int i = slowa.Length - 1; i >= 0; i--)
{
    odwrocone += slowa[i] + " ";
}
Console.WriteLine(odwrocone.Trim());
//tu warunek w pętli for powinien być i >= 0, aby uwzględnić pierwsze słowo w zdaniu.
