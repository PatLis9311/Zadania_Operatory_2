using System;
using System.ComponentModel.Design;
class Program
{
    static void Main()
    {
        Zadanie8();
        Zadanie9();
        Zadanie10();
        Zadanie11();
        Zadanie12();
        Zadanie13();



    }
    // 8. Napisz program, który sprawdzi, czy kandydat może ubiegać się o miejsce na studiach wg.Następujących kryteriów:
    static void Zadanie8()
    {

        Console.WriteLine("Podaj swój wynik z matematyki:");
        int matematyka = int.Parse(Console.ReadLine());

        Console.WriteLine("Podaj swój wynik z fizyki:");
        int fizyka = int.Parse(Console.ReadLine());

        Console.WriteLine("Podaj wynik z chemii: ");
        int chemia = int.Parse(Console.ReadLine());

        bool kryterium1 = matematyka > 70 && fizyka > 55 && chemia > 45 && (matematyka + fizyka + chemia > 180);
        bool kryterium2 = (matematyka + chemia > 150) || (matematyka + fizyka > 150);

        if (kryterium1 || kryterium2)
        {
            Console.WriteLine("Kandydat dopuszczony do rekrutacji");

        }
        else
        {
            Console.WriteLine("Kandydat niedopuszczony do rekrutacji");
        }

    }
    // 9. Napisz program, który odczyta temperaturę I zwróci nazwę jak w poniższych kryteriach
    static void Zadanie9()
    {
        Console.WriteLine("Podaj temperaturę: ");
        int temp = int.Parse(Console.ReadLine());


        if (temp < 0)
        {
            Console.WriteLine("Cholernie piździ");

        }
        else if (temp >= 0 && temp <= 10)
        {
            Console.WriteLine("zimno");
        }
        else if (temp > 10 && temp <= 20)
        {
            Console.WriteLine("Chłodno");

        }
        else if (temp > 20 && temp <= 30)
        {
            Console.WriteLine("W sam raz");
        }
        else if (temp > 30 && temp <= 40)
        {
            Console.WriteLine("Zaczyna być słabo, bo gorąco");
        }
        else if (temp > 40)
        {
            Console.WriteLine("a weź wyprowadzam się na Alaskę");
        }
    }
    // 10. Napisz program, który sprawdzi, czy z 3 podanych długości można stworzyć trójkąt

    static void Zadanie10()
    {
        Console.WriteLine("Podaj pierwszą długość");
        int a = int.Parse(Console.ReadLine());

        Console.WriteLine("Podaj drugą długość");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Podaj trzecią długość");
        int c = int.Parse(Console.ReadLine());

        if (a + b > c && a + c > b && b + c > a)
        {
            Console.WriteLine("Można śmiało zbudować trójkąt");
        }
        else
        {
            {
                Console.WriteLine("Próbuj dalej");
            }
        }
    }

    // 11. Napisz program, który zmieni ocenę ucznia na jej opis wg podanej tabeli

    static void Zadanie11()
    {
        Console.WriteLine("Podaj ocenę w skali 1-6: ");
        int ocena = int.Parse(Console.ReadLine());

        if (ocena == 6)
        {
            Console.WriteLine("celujący");
        }
        else if (ocena == 5)
        {
            Console.WriteLine("bardzo dobry");
        }
        else if (ocena == 4)
        {
            Console.WriteLine("dobry");
        }
        else if (ocena == 3)
        {
            Console.WriteLine("dostateczny");
        }
        else if (ocena == 2)
        {
            Console.WriteLine("dopuszczający");
        }
        else if (ocena == 1)
        {
            Console.WriteLine("niedostateczny");
        }
    }
    // 12. Napisz program, który pobierze numer dnia tygodnia i wyświetli jego nazwę

    static void Zadanie12()
    {
        Console.WriteLine("Podaj dzien tygodnia od 1-7: ");
        int dzien = int.Parse(Console.ReadLine());

        if (dzien == 7)
        {
            Console.WriteLine("niedziela");
        }
        else if (dzien == 6)
        {
            Console.WriteLine("sobota");
        }
        else if (dzien == 5)
        {
            Console.WriteLine("piątek");
        }
        else if (dzien == 4)
        {
            Console.WriteLine("czwartek");
        }
        else if (dzien == 3)
        {
            Console.WriteLine("środa");
        }
        else if (dzien == 2)
        {
            Console.WriteLine("wtorek");
        }
        else if (dzien == 1)
        {
            Console.WriteLine("poniedziałek");
        }
    }

    // 13.Napisz program, który będzie posiadał proste menu (wg. Wzoru poniżej) I będzie prostym kalkulatorem

    static void Zadanie13()
    {

        Console.WriteLine("Podaj pierwszą liczbę: ");
        double liczba1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Podaj drugą liczbę");
        double liczba2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Podaj numer operacji do wykonania:");
        Console.WriteLine("1. Dodawanie");
        Console.WriteLine("2. Odejmowanie");
        Console.WriteLine("3. Mnożenie");
        Console.WriteLine("4. Dzielenie");


        int operacja = int.Parse(Console.ReadLine());
        double wynik = 0;
        bool poprawnaOperacja = true;

        switch (operacja)
        {
            case 1:
                wynik = liczba1 + liczba2;
                break;
            case 2:
                wynik = liczba1 - liczba2;
                break;
            case 3:
                wynik = liczba1 * liczba2;
                break;
            case4:
                if (liczba2 != 0)
                {
                    wynik = liczba1 / liczba2;
                }
                else
                {
                    Console.WriteLine("Pamiętaj cholero nie dziel przez 0!!!");
                    poprawnaOperacja = false;
                }
                break;
            default:
                Console.WriteLine("Niepoprawny numer operacji!");
                poprawnaOperacja = false;
                break;


                if (poprawnaOperacja)
                {
                    Console.WriteLine($"Twój wynik to: {wynik}");
                }
        }


    }
}
