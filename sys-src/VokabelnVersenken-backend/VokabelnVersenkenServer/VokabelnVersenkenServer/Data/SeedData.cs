using System;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace VokabelnVersenkenServer
{
    public static class SeedData
    {
        public static void Initialize(VokabelnContext context)
        {
            // Avoid inserting duplicates
            if (context.Vocabulary.Any())
            {
                return;
            }

            var basePath = AppContext.BaseDirectory; // works with Debug, Publish and Docker
            var filePath = Path.Combine(basePath, "Data", "vocabulary.csv");
            var lines = File.ReadAllLines(filePath);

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