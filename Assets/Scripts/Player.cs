using UnityEngine;

namespace LanternHollow
{
    // Pure game logic: no MonoBehaviour. Reads all numbers from Tuning.
    // Position is the feet; the box centre sits 0.24 units above it.
    public class Player
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool OnGround { get; private set; }

        public Player(Vector2 startPosition)
        {
            Position = startPosition;
            if (Position.y <= 0f)
            {
                Position = new Vector2(Position.x, 0f);
                Velocity = Vector2.zero;
                OnGround = true;
            }
            else
            {
                Velocity = Vector2.zero;
                OnGround = false;
            }
        }

        public void Move(float input, float dt)
        {
            Position += new Vector2(input * Tuning.MoveSpeed * dt, 0f);
        }

        public void Jump()
        {
            if (OnGround)
            {
                Velocity = new Vector2(Velocity.x, Tuning.JumpSpeed);
                OnGround = false;
            }
        }

        public void Update(float dt)
        {
            if (OnGround)
            {
                return;
            }

            // Exact constant-acceleration (kinematic) integration over dt so the
            // apex matches JumpSpeed^2 / (2 * Gravity) = ~0.96 units.
            Position += Velocity * dt - 0.5f * Tuning.Gravity * dt * dt * Vector2.up;
            Velocity += new Vector2(0f, -Tuning.Gravity * dt);

            // Floor top is at y = 0. Position is the feet.
            if (Position.y <= 0f)
            {
                Position = new Vector2(Position.x, 0f);
                Velocity = new Vector2(Velocity.x, 0f);
                OnGround = true;
            }
        }
    }
}
