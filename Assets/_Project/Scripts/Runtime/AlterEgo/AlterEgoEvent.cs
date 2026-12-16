namespace FeverDream.AlterEgo
{
    /// <summary>
    /// Moments the pigeon alter ego comments on. Values are stored by number in SO_AlterEgo assets:
    /// give new events a new number, never renumber or reuse an existing one.
    /// </summary>
    public enum AlterEgoEvent
    {
        LevelStart = 0,
        ComboSmall = 1,
        ComboBig = 2,
        ComboHuge = 3,
        ComboBroken = 4,
        FellIntoVoid = 5,
        PlayerDied = 6,
        PerfectDodge = 7,
        EnemyKilled = 8,
        CheckpointReached = 9,
        LevelComplete = 10,
        FirstEnemySeen = 11,
        FirstShieldSeen = 12,
        FirstClownSeen = 13,
        FirstWallRun = 14,
        FirstSlide = 15,
        ChainSicklePickup = 16,
        FirstGrapple = 17,
        EnergyDrink = 18,
        LowHealth = 19,
        Idle = 20,
        RepeatedDeath = 21,
        ArenaSkipped = 22,
        SecretFound = 23,
        ShowerShaft = 24,
    }
}
