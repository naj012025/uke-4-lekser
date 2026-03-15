namespace uke_4_lekser;

class Program
{
    static void Main(string[] args)
    {
        //finner csv fil jeg lastet ned 
        string filePath = "DigiDB_digimonlist.csv";
        //filepath blir til en string array der den leser alle linjer i array.
        string[] lines = File.ReadAllLines(filePath);

        var names = lines
        //gjør at man skipper første linje i datafilen sånn det ikke henter digimon nanvnet og masse annet tull.
            .Skip(1)
            //fjerner , og lager alle names i kolonne i  array nedover via split
            .Select(line => line.Split(',')[1]);

        Console.WriteLine("First 10 Digimon names:");
        // lert om take så her tar den kun 10 name items fra csv ikke all 300. letter og se siden jeg ikke bruker specter enda.
        foreach (var name in names.Take(10))
        {
            Console.WriteLine(name);
        }
        // skip som før tar vekk header linje etc selecter linje og tar bort, where fyrer det inn i column 2
        var megaDigimon = lines
            .Skip(1)
            .Select(line => line.Split(','))
            .Where(columns => columns[2] == "Mega");

            Console.WriteLine("\nMega Digimon:");
        //samme som over hente ut only 10 megaMons ellers monster liste men ka ta vekk take 10 for og finne alle mega.
        foreach (var digi in megaDigimon.Take(10))
        {
            Console.WriteLine(digi[1]);
        }

        //FInner de 5 sterkeste og printer di ut basert på attack power, kan endres til vilken mende man vil ved og endre tallet i strongest.Take()
        var strongest = lines
            .Skip(1)
            .Select(line => line.Split(','))
            .OrderByDescending(columns => int.Parse(columns[9]));

        Console.WriteLine("\nTop 5 strongest:");

        foreach (var Digi in strongest.Take(5))
        {
            Console.WriteLine($"{Digi[1]} ATK:{Digi[9]}");
        }
    }
}

