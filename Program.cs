using System;

namespace NeighborhoodWatch;

class Program
{
    static void Main(string[] args)
    {
        // Consol läser en sträng med två tal separerat med mellanslag
        string input = Console.ReadLine() ?? "";

        // första siffran i strängen avgör hur lång nummerserien ska vara
        long length = int.Parse(input.Split(' ')[0]);

        // andra siffran i strängen avgör antalet dedikerade safehouse
        int NumberOfsafeHouses = int.Parse(input.Split(' ')[1]);

        // Definiera en int array med length som antalet safehouses
        int[] safeHouses = new int[NumberOfsafeHouses];

        // för antalet safehouse fråga vilket husnumret är för varje safehouse
        for (int i = 0; i < NumberOfsafeHouses; i++)
        {
            //Console.WriteLine(i + 1);
            safeHouses[i] = int.Parse(Console.ReadLine() ?? "");
        }

        int currentSafeHouseIndex = 0;
        long lastSafeHouse = 0;
        long totalSafetyRoutes = 0;
        // från adress N till adress NumberOfsafeHouses räkna kombinationer där ett safehouse förekommer
        for (int i = 1; i <= length; i++)
        {
            // Är huset vi står vid (i) ett safehouse? 
            // Vi kollar om i matchar nästa safehouse i vår array
            if (currentSafeHouseIndex < NumberOfsafeHouses && i == safeHouses[currentSafeHouseIndex])
            {
                // Ja! Uppdatera vilket som är det senaste safehouset
                lastSafeHouse = i;
                // Flytta fram siktet till nästa safehouse i listan
                currentSafeHouseIndex++;
            }

            // Varje rutt som slutar vid hus 'i' och startar vid 
            // eller innan 'lastSafeHouse' är säker.
            // Det antalet är exakt samma som numret på lastSafeHouse!
            totalSafetyRoutes += lastSafeHouse;
        }

        // Console.WriteLine("Safe routes: " + totalSafetyRating);
        Console.WriteLine(totalSafetyRoutes);

        //Console.WriteLine("Safehouses: " + string.Join(", ", safeHouses));
        //Console.WriteLine("Neighborhood: " + string.Join(", ", Enumerable.Range(1, length)));
        //Console.ReadLine();

    }
}
