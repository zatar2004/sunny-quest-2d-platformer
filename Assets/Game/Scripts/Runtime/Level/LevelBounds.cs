namespace Sunny.Level
{
    /// <summary>Horizontal extent of a level and its kill plane (2 units under the bottom row).</summary>
    public readonly struct LevelBounds
    {
        public const float KillMargin = 2f;

        public LevelBounds(float minX, float maxX, float bottomY) { MinX = minX; MaxX = maxX; BottomY = bottomY; }
        public float MinX { get; }
        public float MaxX { get; }
        public float BottomY { get; }
        public bool IsBelow(float y) => y < BottomY - KillMargin;
    }
}
