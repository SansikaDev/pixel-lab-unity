namespace BugSquash
{
    /// <summary>
    /// Anything the player's bullets can damage (bugs and bosses).
    /// </summary>
    public interface IHittable
    {
        /// <summary>False once the target is dead or dying.</summary>
        bool IsAlive { get; }

        /// <summary>Applies bullet damage.</summary>
        void TakeHit(int damage);
    }
}
