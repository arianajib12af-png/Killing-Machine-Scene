using UnityEngine;

namespace LanternHollow
{
    // A bullet fired by the player. Travels in a straight line at Tuning.BulletSpeed
    // and destroys itself after its lifetime expires.
    public class Bullet : MonoBehaviour
    {
        private const float LifeTime = 5f; // seconds

        public Vector2 Direction { get; private set; }
        public float Speed { get; private set; }

        private float age;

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
    }
}