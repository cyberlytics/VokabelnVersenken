namespace VokabelnVersenkenServer
{
    public class ScoreboardEntry
    {
        public int Id { get; set; }

        public string PlayerName { get; set; } = "";

        // Spiele
        public int GamesPlayed { get; set; }

        public int GamesWon { get; set; }

        public int GamesLost { get; set; }

        // Züge
        public int TotalMoves { get; set; }

        // Vokabeln
        public int VocabularyQuestions { get; set; }

        public int VocabularyCorrect { get; set; }

        // Schüsse
        public int ShotsFired { get; set; }

        public int ShotsHit { get; set; }

        // Schiffe
        public int ShipsSunk { get; set; }

        // Berechnete Werte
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
