using UnityEngine;

namespace LanternHollow
{
    // Cybernetic zombie enemy for the Killing Machine arena.
    // Chases the player's position every frame at Tuning.EnemySpeed and deals
    // Tuning.EnemyDamage on contact with the player. All movement is scaled by
    // Time.deltaTime. ChaseTowards is public so EditMode tests can drive the
    // movement directly without entering Play Mode.
    public class EnemyAI2D : MonoBehaviour
    {
        public float EnemySpeed => Tuning.EnemySpeed;
        public int EnemyDamage => Tuning.EnemyDamage;

        [SerializeField] private Transform target;

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            ChaseTowards(target.position, Time.deltaTime);
        }

        // Moves toward targetPosition at Tuning.EnemySpeed, scaled by dt.
        public void ChaseTowards(Vector2 targetPosition, float dt)
        {
            Vector2 current = (Vector2)transform.position;
            Vector2 toTarget = targetPosition - current;
            if (toTarget.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            Vector2 step = toTarget.normalized * Tuning.EnemySpeed * dt;
            transform.position = current + step;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var player = collision.gameObject.GetComponent<PlayerController2D>();
            if (player != null)
            {
                player.TakeDamage(EnemyDamage);
            }
        }
    }
}