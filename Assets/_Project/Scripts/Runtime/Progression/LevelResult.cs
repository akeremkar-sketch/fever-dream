namespace FeverDream.Progression
{
    /// <summary>What finishing a level earned, for the results screen.</summary>
    public readonly struct LevelResult
    {
        public readonly LevelDefinition Level;
        public readonly int Aura;
        public readonly int Stars;
        public readonly int PreviousStars;
        public readonly int PreviousBest;
        public readonly bool NewBest;
        public readonly bool FirstClear;
        public readonly int BankAfter;
        public readonly float Time;
        public readonly int Kills;
        public readonly int BestCombo;
        public readonly int Downs;

        public LevelResult(LevelDefinition level, int aura, int stars, int previousStars, int previousBest, bool firstClear,
            int bankAfter, float time, int kills, int bestCombo, int downs)
        {
            Level = level;
            Aura = aura;
            Stars = stars;
            PreviousStars = previousStars;
            PreviousBest = previousBest;
            NewBest = aura > previousBest;
            FirstClear = firstClear;
            BankAfter = bankAfter;
            Time = time;
            Kills = kills;
            BestCombo = bestCombo;
            Downs = downs;
        }
    }
}
