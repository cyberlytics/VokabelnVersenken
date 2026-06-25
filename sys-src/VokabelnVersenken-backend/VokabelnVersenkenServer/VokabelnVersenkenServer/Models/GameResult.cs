namespace VokabelnVersenkenServer
{
    public class GameResult
    {
        public int Id { get; set; }

        public string PlayerName { get; set; } = "";
        public int PlayerId { get; set; }

        public bool Won { get; set; }

        public int Moves { get; set; }

        // Vocabulary
        public int VocabularyQuestions { get; set; }

        public int VocabularyCorrect { get; set; }

        // Shots
        public int ShotsFired { get; set; }

        public int ShotsHit { get; set; }

        // Ships
        public int ShipsSunk { get; set; }

        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

        // Calculated values
        public double VocabularyAccuracy =>
            VocabularyQuestions == 0
                ? 0
                : (double)VocabularyCorrect / VocabularyQuestions * 100;

        public double ShotAccuracy =>
            ShotsFired == 0
                ? 0
                : (double)ShotsHit / ShotsFired * 100;
    }
}
