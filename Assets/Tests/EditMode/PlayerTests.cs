using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using LanternHollow;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        [Test]
        public void Jump_Peaks_Around_0_96_Units()
        {
            var player = new Player(Vector2.zero);
            player.Jump();

            float dt = 1f / 60f;
            float peak = 0f;
            for (int i = 0; i < 90; i++)
            {
                player.Update(dt);
                if (player.Position.y > peak)
                {
                    peak = player.Position.y;
                }
            }

            float expected = Tuning.JumpSpeed * Tuning.JumpSpeed / (2f * Tuning.Gravity);
            Assert.That(peak, Is.EqualTo(expected).Within(0.02f));
        }

        [Test]
        public void Lands_On_Platform_Top_And_Stands()
        {
            // Pip falls onto platform 1 and ends standing on its top.
            var player = new Player(new Vector2(3.6f, 2f));
            player.Platforms = new List<Platform>
            {
                new Platform(Tuning.PlatformLefts[0], Tuning.PlatformTops[0])
            };

            float dt = 1f / 60f;
            for (int i = 0; i < 60; i++)
            {
                player.Update(dt);
            }

            Assert.That(player.Position.y, Is.EqualTo(Tuning.PlatformTops[0]).Within(0.001f));
            Assert.That(player.OnGround, Is.True);
            Assert.That(player.Velocity.y, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Head_Bump_Underside_Does_Not_Land_On_Top()
        {
            // Pip starts on the floor under platform 1, jumps, and his head
            // stops against the underside; he never ends up on top of it.
            var player = new Player(new Vector2(3.6f, 0f));
            player.Jump();
            player.Platforms = new List<Platform>
            {
                new Platform(Tuning.PlatformLefts[0], Tuning.PlatformTops[0])
            };

            float dt = 1f / 60f;
            float maxY = 0f;
            bool everOnTop = false;
            for (int i = 0; i < 120; i++)
            {
                player.Update(dt);
                if (player.Position.y > maxY)
                {
                    maxY = player.Position.y;
                }
                if (Mathf.Approximately(player.Position.y, Tuning.PlatformTops[0]))
                {
                    everOnTop = true;
                }
            }

            // Feet sit at Bottom - Height so the head is exactly at the underside.
            float undersideFeetY = Tuning.PlatformTops[0] - Tuning.PlatformHeight - Player.Height;
            Assert.That(maxY, Is.EqualTo(undersideFeetY).Within(0.001f));
            Assert.That(everOnTop, Is.False);
        }
    }
}
