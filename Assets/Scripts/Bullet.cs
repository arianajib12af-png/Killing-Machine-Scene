using UnityEngine;

namespace LanternHollow
{
    // A bullet fired by the player. Travels in a straight line at Tuning.BulletSpeed
    // and destroys itself after its lifetime expires. Deals Tuning.BulletDamage to
    // the first enemy it touches.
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
            var enemy = other.gameObject.GetComponent<EnemyAI2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(Damage);
                Destroy(gameObject);
                return;
            }
        }
    }
}