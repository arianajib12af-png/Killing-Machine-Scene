using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    // Pure game logic: no MonoBehaviour. Reads all numbers from Tuning.
    // Position is the feet; the box centre sits 0.24 units above it.
    public class Player
    {
        // Size matches the authored transform scale in PlayerController (0.32 x 0.48).
        public const float Width = 0.32f;
        public const float Height = 0.48f;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool OnGround { get; private set; }
        public IReadOnlyList<Platform> Platforms { get; set; }

        public Player(Vector2 startPosition)
        {
            Platforms = new List<Platform>();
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

            float previousY = Position.y;

            // Exact constant-acceleration (kinematic) integration over dt so the
            // apex matches JumpSpeed^2 / (2 * Gravity) = ~0.96 units.
            Position += Velocity * dt - 0.5f * Tuning.Gravity * dt * dt * Vector2.up;
            Velocity += new Vector2(0f, -Tuning.Gravity * dt);

            // Platforms: X and Y are moved separately (X is handled by Move).
            // Land on top only when falling and feet were above the top last frame.
            // Bump the head against the underside only when rising and the head
            // was at or below the underside last frame.
            foreach (var platform in Platforms)
            {
                if (!platform.Overlaps(Position.x, Position.y, Width, Height))
                {
                    continue;
                }

                if (Velocity.y < 0f && previousY > platform.Top)
                {
                    // Land on top of the platform.
                    Position = new Vector2(Position.x, platform.Top);
                    Velocity = new Vector2(Velocity.x, 0f);
                    OnGround = true;
                    break;
                }
                else if (Velocity.y > 0f && previousY + Height <= platform.Bottom)
                {
                    // Head against the underside of the platform.
                    Position = new Vector2(Position.x, platform.Bottom - Height);
                    Velocity = new Vector2(Velocity.x, 0f);
                    // Not on ground; gravity pulls Pip back down next frame.
                    break;
                }
            }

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
