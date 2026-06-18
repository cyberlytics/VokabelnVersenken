using Microsoft.EntityFrameworkCore;

namespace VokabelnVersenkenServer
{
    public static class SeedData
    {
        public static void Initialize(VokabelnContext context)
        {
            // Verhindert doppeltes Einfügen
            if (context.Vocabulary.Any())
            {
                return;
            }

            var lines = File.ReadAllLines("Data/vocabulary.csv");

            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');

                if (parts.Length < 4)
                {
                    continue;
                }

                context.Vocabulary.Add(new Vocabulary
                {
                    GermanWord = parts[0],
                    EnglishWord = parts[1],
                    WrongWord1 = parts[2],
                    WrongWord2 = parts[3]
                });
            }

            context.SaveChanges();
        }
    }
}