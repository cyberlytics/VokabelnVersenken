namespace VokabelnVersenkenServer
{
    public class ScoreboardEntry
    {
        public int Id { get; set; }

        public string PlayerName { get; set; } = "";

        // Games
        public int GamesPlayed { get; set; }

        public int GamesWon { get; set; }

        public int GamesLost { get; set; }

        // Moves
        public int TotalMoves { get; set; }

        // Vocabulary
        public int VocabularyQuestions { get; set; }

        public int VocabularyCorrect { get; set; }

        // Shots
        public int ShotsFired { get; set; }

        public int ShotsHit { get; set; }

        // Ships
        public int ShipsSunk { get; set; }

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
