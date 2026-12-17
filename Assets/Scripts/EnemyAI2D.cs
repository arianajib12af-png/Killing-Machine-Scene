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
        public int EnemyMaxHealth => Tuning.EnemyMaxHealth;
        public int CurrentHealth { get; private set; }

        [SerializeField] private Transform target;

        public void SetTarget(Transform t)
        {
            target = t;
        }

        private void Awake()
        {
            CurrentHealth = EnemyMaxHealth;

            // Only add components if they aren't already present (GameManager may
            // have added them when spawning the enemy).
            var collider = GetComponent<CircleCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<CircleCollider2D>();
            }
            collider.isTrigger = true;

            var rigidbody = GetComponent<Rigidbody2D>();
            if (rigidbody == null)
            {
                rigidbody = gameObject.AddComponent<Rigidbody2D>();
            }
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        private void Start()
        {
            if (target == null)
            {
                var player = FindObjectOfType<PlayerController2D>();
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }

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

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.gameObject.GetComponent<PlayerController2D>();
            if (player != null)
            {
                player.TakeDamage(EnemyDamage);
            }
        }

        public void TakeDamage(int amount)
        {
            CurrentHealth -= amount;
            if (CurrentHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}