namespace FeverDream.Enemies
{
    /// <summary>
    /// Alışveriş arabası. Rears up, then charges right across the arena. Weak point: it cannot stop. Lure it into a wall
    /// and it stays stunned with its wheels in the air (<see cref="EnemySettings.wallStunSeconds"/>).
    /// </summary>
    public sealed class ShoppingCart : RushingEnemy
    {
        protected override void OnWallHit()
        {
            if (Feedback != null)
            {
                Feedback.PlayHit();
            }
        }
    }
}
