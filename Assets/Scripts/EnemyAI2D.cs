using UnityEngine;

namespace LanternHollow
{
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
                SoundManager.Instance?.PlayZombieDeath();
                Destroy(gameObject);
            }
        }
    }
}
