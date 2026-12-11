using UnityEngine;

namespace Sunny.Core
{
    /// <summary>Physics layer names (created by Tools/Sunny/Project Setup).</summary>
    public static class Layers
    {
        public const string Ground = "Ground";
        public const string OneWay = "OneWay";
        public const string Player = "Player";
        public const string Enemy = "Enemy";
        public const string Pickup = "Pickup";
        public const string Hazard = "Hazard";
        public const string PlayerAttack = "PlayerAttack";
        public const string Critter = "Critter";

        public static readonly string[] All = { Ground, OneWay, Player, Enemy, Pickup, Hazard, PlayerAttack, Critter };

        public static int Id(string name) => LayerMask.NameToLayer(name);
        public static int SolidMask => LayerMask.GetMask(Ground, OneWay);
        public static int GroundMask => LayerMask.GetMask(Ground);
    }
}
