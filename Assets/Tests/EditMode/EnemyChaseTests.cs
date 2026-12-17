using NUnit.Framework;
using UnityEngine;
using LanternHollow;

namespace LanternHollow.Tests
{
    public class EnemyChaseTests
    {
        [Test]
        public void Enemy_Moves_Toward_Target_Over_One_Second()
        {
            var enemyGo = new GameObject("Enemy");
            var enemy = enemyGo.AddComponent<EnemyAI2D>();

            enemyGo.transform.position = new Vector3(0f, 0f, 0f);
            Vector2 target = new Vector2(10f, 0f);

            float initialDistance = Vector2.Distance(enemyGo.transform.position, target);

            float dt = 0.1f;
            for (int i = 0; i < 10; i++)
            {
                enemy.ChaseTowards(target, dt);
            }

            float remainingDistance = Vector2.Distance(enemyGo.transform.position, target);

            // Distance to the target must decrease over the chase.
            Assert.That(remainingDistance, Is.LessThan(initialDistance));

            // The enemy closes 3.5 units/sec * 1.0 sec = 3.5 units from 10 units away.
            float expectedDistance = initialDistance - Tuning.EnemySpeed * (10f * dt);
            Assert.That(remainingDistance, Is.EqualTo(expectedDistance).Within(0.001f));

            Object.DestroyImmediate(enemyGo);
        }
    }
}