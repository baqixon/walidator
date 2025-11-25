
Console.WriteLine("podaj wiek");
string tymczasowyWiek= Console.ReadLine();
bool poprawne = true;
int wiek;
if(int.TryParse(tymczasowyWiek, out wiek))
{
    Console.WriteLine($"wiek jest liczbą{wiek}");
    if( wiek >= 18  && wiek <= 100)
    {
        Console.WriteLine("OK mieści się w przedziale 18-100");
    }
    else
    {
        Console.WriteLine("Błąd: wiek nie mieści się w przedziale 18-100");
        poprawne = false;
    }
}
else
{
    Console.WriteLine("Błąd: wiek nie jest liczbą");
}
Console.WriteLine("podaj email");
string Email = Console.ReadLine();

if (Email.Contains("@"))
{
    Console.WriteLine("OK");

}
else
{
    Console.WriteLine("Błąd: Email nie zawiera '@'");
    poprawne = false;
}
Console.WriteLine("podaj numer telefonu");
string Numertelefonu = Console.ReadLine();
if (Numertelefonu.Length != 9)
{
    Console.WriteLine("Błąd: telefon ma za mało/dużo cyfr");
    poprawne = false;
}
else
{
    Console.WriteLine("OK");
    
}
Console.WriteLine("podaj Imie");
string Imie = Console.ReadLine();
Console.WriteLine("podaj nazwisko");
string Nazwisko = Console.ReadLine();
if (string.IsNullOrEmpty(Nazwisko)|| string.IsNullOrEmpty(Imie))
{
    Console.WriteLine("Błąd: musisz wypełnić oba pola");
    poprawne = false;
}
else
{
    Console.WriteLine("OK");
    
}
if (poprawne)
{
    Console.WriteLine("Wszystkie dane są poprawne. Rejestracja zakończona sukcesem!");
}
else
{
    Console.WriteLine("Formularz zawiera błędy. Popraw dane i spróbuj ponownie.");
}