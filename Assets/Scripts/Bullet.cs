using UnityEngine;

namespace LanternHollow
{
    public class Bullet : MonoBehaviour
    {
        private const float LifeTime = 5f; // seconds

        public Vector2 Direction { get; private set; }
        public float Speed { get; private set; }
        public int Damage => Tuning.BulletDamage;

        private float age;

        private void Awake()
        {
            var collider = gameObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;

            var rigidbody = gameObject.AddComponent<Rigidbody2D>();
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        public void Fire(Vector2 direction, float speed)
        {
            Direction = direction.normalized;
            Speed = speed;
        }

        private void Update()
        {
            transform.position += (Vector3)(Direction * Speed * Time.deltaTime);

            age += Time.deltaTime;
            if (age >= LifeTime)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Ignore the player who fired the bullet
            if (other.GetComponent<PlayerController2D>() != null)
            {
                return;
            }

            // Ignore other bullets
            if (other.GetComponent<Bullet>() != null)
            {
                return;
            }

            // Damage enemy and destroy bullet
            var enemy = other.GetComponent<EnemyAI2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(Damage);
                Destroy(gameObject);
                return;
            }

            // Destroy bullet when hitting solid obstacles like crates
            if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
