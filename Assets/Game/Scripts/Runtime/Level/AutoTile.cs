namespace Sunny.Level
{
    public enum TileSlot { TopLeft, Top, TopRight, Left, Fill, Right, BottomLeft, Bottom, BottomRight }

    /// <summary>Chooses one of the 9 slots of a 3×3 terrain block from which neighbours are solid.</summary>
    public static class AutoTile
    {
        public static TileSlot Pick(bool up, bool down, bool left, bool right)
        {
            int row = !up ? 0 : !down ? 2 : 1;
            int col = left == right ? 1 : !left ? 0 : 2;
            return (TileSlot)(row * 3 + col);
        }
    }
}
