using System;
using System.Runtime.InteropServices.JavaScript;

class Program
{
    static void Main()
    {
        // 1. Powitanie użytkownika
        Console.WriteLine("=== KALKULATOR BMI ===");
        Console.WriteLine(); //tutaj odstęp żeby się nie zlewało
        // 2. Pobierz wagę
        Console.Write("Podaj swoją wagę w kg: "); // tutaj kod prosi użytkownika o podanie wagi
        double waga =  double.Parse(Console.ReadLine()); // a tutaj zczytuje dane od użytkownika
        Console.Write("Podaj swój wzrost w metrach: "); // tutaj to samo tylko że z wzrostem
        double wzrost =  double.Parse(Console.ReadLine());
        // 4. Oblicz BMI
        // TODO: Oblicz BMI według wzoru
        
        double bmi =  waga / (wzrost * wzrost); // tutaj oblicza wzorem na bmi  waga / (wzrost * wzrost)
        // 5. Wyświetl wynik
        Console.WriteLine();
        Console.WriteLine($"Twoje BMI wynosi: {bmi:F2}"); //tutaj wyświetla obliczone już bmi
        // 6. Określ kategorię i wyświetl komunikat
        // TODO: Użyj instrukcji if–else if–else
        if (bmi < 18.5) //a tu wyświetla czy jesteś za chudy czy za gruby
        {
                Console.WriteLine("Niedowaga, musisz więcej spożywać kalorii");// UZUPEŁNIJ: Niedowaga
        }
        else if (bmi < 25)
        {
                Console.WriteLine("Waga Prawidłowa, gratulacje! Jesteś w idealnej formie :)");
        }
        else if (bmi < 30)
        {
                Console.WriteLine("Nadwaga, uważaj, musisz troche schudnąć, sugerowana niższa ilość kalorii dziennie oraz większa aktywność fizyczna");
        }
        else
        {
                Console.WriteLine("Otyłość, bardzo nie dobrze, zalecana wizyta u dietetyka w jak najszybszym czasie!");
        }
        
    }
    
}


// UZUPEŁNIJ: Nadwaga