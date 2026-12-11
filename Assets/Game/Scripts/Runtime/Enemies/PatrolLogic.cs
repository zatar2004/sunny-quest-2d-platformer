namespace Sunny.Enemies
{
    public static class PatrolLogic
    {
        /// <summary>Walkers turn around at walls and ledges.</summary>
        public static int NextDir(int dir, bool wallAhead, bool groundAhead) =>
            wallAhead || !groundAhead ? -dir : dir;
    }
}
