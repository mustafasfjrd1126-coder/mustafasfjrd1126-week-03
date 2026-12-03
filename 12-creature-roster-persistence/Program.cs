string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

// 1. Nesneleri satırlara çevir ve dosyaya yaz
List<string> lines = new List<string>();

foreach (Creature item in creatures)
{
    lines.Add(item.ToFileLine());
}

File.WriteAllLines(path, lines);

Console.WriteLine($"coming from readalltext:\n{File.ReadAllText(path)}");

// 2. Dosyayı satır satır oku
string[] fileLines = File.ReadAllLines(path);

// 3. Geçerli satırlardan yeni liste kur
List<Creature> reCreated = new List<Creature>();

for (int i = 0; i < fileLines.Length; i++)
{
    string[] indexes = fileLines[i].Split(",");

    if (indexes.Length != 3)
    {
        continue;
    }

    if (!int.TryParse(indexes[2], out int energy))
    {
        continue;
    }

    reCreated.Add(new Creature(indexes[0], indexes[1], energy));
}

// 4. Sonucu yazdır
Console.WriteLine("Rebuilt creatures:");

foreach (Creature c in reCreated)
{
    Console.WriteLine($"{c.Name}, {c.Species}, {c.Energy}");
}