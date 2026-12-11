namespace LanternHollow
{
    // A static horizontal platform. All dimensions come from Tuning.cs.
    public class Platform
    {
        public float Left { get; }
        public float Top { get; }        // top surface Y
        public float Width => Tuning.PlatformWidth;
        public float Height => Tuning.PlatformHeight;
        public float Right => Left + Width;
        public float Bottom => Top - Height;   // underside Y

        public Platform(float left, float top)
        {
            Left = left;
            Top = top;
        }

        // AABB overlap with a box whose feet are at (px, py), size w x h.
        // Contact counts as overlap so landing / head-bump resolve cleanly.
        public bool Overlaps(float px, float py, float w, float h)
        {
            float halfW = w * 0.5f;
            return px - halfW <= Right && px + halfW >= Left &&
                   py <= Top && py + h >= Bottom;
        }
    }
}
