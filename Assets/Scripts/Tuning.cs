namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 2.2f;   // units per second
        public const float Gravity = 18f;      // units per second, per second
        public const float JumpSpeed = 5.88f;  // units per second, upwards

        public const float PlatformWidth = 1.28f;   // units
        public const float PlatformHeight = 0.16f;  // units
        public static readonly float[] PlatformTops = { 0.8f, 1.5f, 0.8f };   // top surface Y
        public static readonly float[] PlatformLefts = { 3.0f, 5.2f, 7.4f };  // left edge X

        // Killing Machine (top-down arena)
        public const float PlayerSpeed = 6f;        // units per second
        public const int PlayerMaxHealth = 100;     // hit points
        public const float BulletSpeed = 15f;       // units per second
        public const float FireRate = 0.25f;        // seconds between shots

        // Killing Machine (top-down arena) - cybernetic zombie enemy
        public const float EnemySpeed = 3.5f;       // units per second
        public const int EnemyDamage = 20;          // hit points per contact
        public const float SurvivalDuration = 120f; // seconds
        public const int EnemyMaxHealth = 40;       // hit points
        public const int BulletDamage = 20;         // hit points per bullet
        public const float EnemySpawnInterval = 3f; // seconds between spawns

        // Killing Machine (top-down arena) - automatic weapon mode switching
        public const float WeaponSwitchInterval = 30f;   // seconds between weapon mode toggles
        public const float RapidFireMultiplier = 2f;     // rapid fire shoots twice as fast
    }
}
