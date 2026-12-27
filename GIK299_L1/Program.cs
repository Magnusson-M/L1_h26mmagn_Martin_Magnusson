using System.Globalization; //För att slippa skriva denna för NumberStyles och CultureInfo. 

namespace GIK299_L1;

internal static class Program
{
    private static void Main() //Startpunkt, en metod som loopar programmet och skriver ut en meny. 
    {
        var runProgram = true; 

        while (runProgram) //Förblir true tills vi väljer att avsluta eller terminalen får ett null värde returnerat. 
        {
            Console.WriteLine("Wind Chill Calculator");
            Console.WriteLine(" 1. Calculate wind chill temperature with meters per second");
            Console.WriteLine(" 2. Calculate wind chill temperature with kilometers per hour");
            Console.WriteLine(" 0. Exit the program");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": //Anropar metoden för uträkning, "windUnit" som efterfrågas av metoden får värdet "m/s".
                    runProgram = RunCalculation("m/s");
                    break;

                case "2": //Anropar metoden för uträkning, "windUnit" som efterfrågas av metoden får värdet "km/h"
                    runProgram = RunCalculation("km/h");
                    break;

                case "0":
                case null:
                    runProgram = false;
                    break;

                default:
                    Console.WriteLine("Invalid menu choice, try again.");
                    break;
            }
        }

        Console.WriteLine("Exiting program.");
    }
    
    private static bool RunCalculation(string windUnit) //Metoden som utför beräkningen och skriver ut resultatet.
    {
        const double maxTemperature = 10.0; //Enligt de flesta källor jag kollat på får jag dessa värden. 
        const double minWindSpeed = 4.8;

        double temperature; 
        while (true)
        {   //Gör en if sats här för att kunna avsluta kalkylatorn om vi får ett null värde. 
                //Anropar input metoden. Stringen används för att kunna skriva ut olika texter i samma input metod. 
            if (!ReadInput("Enter temperature in celsius.", out temperature)) 
            {
                return false;
            }
            
            if (temperature <= maxTemperature) //Kontrollerar denna utanför input metoden då vi inte gör samma för vind.
            {
                break;
            }

            Console.WriteLine("Temperature has to be 10 or lower.");
        }

        double windSpeedKmh;

        while (true)
        {   
            //Gör en if sats här för att kunna avsluta kalkylatorn om vi får ett null värde. Samma som ovan. 
                //Här är variabeln windSpeed inte deklarerad före metodanropet, så vi deklarerar den direkt i anropet. 
            if (!ReadInput($"Enter wind speed in {windUnit}: ", out var windSpeed))
            {
                return false;
            }

            windSpeedKmh = windSpeed;

            if (windUnit == "m/s")
            {
                windSpeedKmh = windSpeed * 3.6;
            }

            //Kontrollerar så att vi inte fått ett oändligt nummer efter eventuell multiplikation. 
            if (!double.IsFinite(windSpeedKmh)) 
            {
                Console.WriteLine("The value is too large. Please enter a smaller number.");
            }
            else if (windSpeedKmh < minWindSpeed)
            {
                Console.WriteLine("The wind speed has to be at least 4.8Km/h or 1⅓m/s");
            }
            else
            {
                break;
            }
        }

        //Själva beräkningen efter att alla nummer är inhämtade. 
        double windFactor = Math.Pow(windSpeedKmh, 0.16); 
        double wct = 13.12
                     + 0.6215 * temperature
                     - 11.37 * windFactor
                     + 0.3965 * temperature * windFactor;
        if (!double.IsFinite(wct)) //Blir talet för stort hoppar vi tillbaka till menyn. 
        {
            Console.WriteLine("Unable to calculate wind chill for these values. Please try again.");
            return true;
        }

        //Här skriver vi ut beräkningen sen anropar vi även metoden för klassificering och skriver ut resultatet. 
        Console.WriteLine($"\nThe wind chill temperature is {wct.ToString("F1", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Classification: {WctClass(wct)}\n");
        return true;
    }

    private static bool ReadInput(string prompt, out double value) //Metoden som anropas när input ska parsas. 
    {
        value = 0; 

        while (true)
        {
            Console.WriteLine(prompt); //Skriver ut uppmaningen som skickats in via parametern prompt. 
            string? input = Console.ReadLine();

            if (input == null)
            {
                return false;
            }

            input = input.Replace(",", ".").Replace('−', '-'); //Matematiskt minus och komma ersätts. 

            //Här parsar vi en input, använder argument för vilken text som accepteras samt för formatregler. 
            var isNumber = double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

            if (isNumber && double.IsFinite(value)) //Kollar om det gick att parsa och att vi fick ett ändligt nummer.
            {
                return true;
            }

            Console.WriteLine("Invalid input, enter a finite number");
        }
    }

    private static string WctClass(double wct) //Metod för klassificering. 
    {
        if (wct > -25)
        {
            return "Cold";
        }
        else if (wct >= -35)
        {
            return "Very cold";
        }
        else if (wct >= -60)
        {
            return "Risk of frostbite";
        }
        else
        {
            return "High risk of frostbite";
        }
    }
}

