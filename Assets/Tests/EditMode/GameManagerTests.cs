using NUnit.Framework;
using UnityEngine;
using LanternHollow;

namespace LanternHollow.Tests
{
    public class GameManagerTests
    {
        [Test]
        public void Restart_ResetsPlayerHealthPositionAndTimer()
        {
            var playerGo = new GameObject("Player");
            var player = playerGo.AddComponent<PlayerController2D>();
            playerGo.transform.position = new Vector3(10f, 5f, 0f);
            player.TakeDamage(30);

            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            gm.Player = player;

            gm.Restart();

            Assert.That(player.CurrentHealth, Is.EqualTo(player.MaxHealth));
            Assert.That(playerGo.transform.position, Is.EqualTo(Vector3.zero).Within(0.001f));
            Assert.That(gm.TimeRemaining, Is.EqualTo(Tuning.SurvivalDuration).Within(0.01f));
        }

        [Test]
        public void Restart_RespawnsInitialEnemies()
        {
            var playerGo = new GameObject("Player");
            var player = playerGo.AddComponent<PlayerController2D>();

            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            gm.Player = player;

            gm.Restart();

            var enemies = UnityEngine.Object.FindObjectsByType<EnemyAI2D>(UnityEngine.FindObjectsSortMode.None);
            Assert.That(enemies.Length, Is.EqualTo(2));
        }
    }
}