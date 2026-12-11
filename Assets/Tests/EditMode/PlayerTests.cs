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
    }
}
