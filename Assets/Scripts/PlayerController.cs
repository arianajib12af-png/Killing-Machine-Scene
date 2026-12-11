using UnityEngine;

namespace LanternHollow
{
    // MonoBehaviour: reads input, drives Player, moves the transform.
    public class PlayerController : MonoBehaviour
    {
        private const float FeetToCentreY = 0.24f;

        private Player player;
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            // Transform position is the box centre; Player.Position is the feet.
            player = new Player(transform.position - new Vector3(0f, FeetToCentreY, 0f));
            EnsureSprite();
            SyncTransform();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            player.Move(Input.GetAxisRaw("Horizontal"), dt);
            if (Input.GetKeyDown(KeyCode.Space))
            {
                player.Jump();
            }
            player.Update(dt);
            SyncTransform();
        }

        private void EnsureSprite()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            // White square, authored at 0.32 x 0.48 via transform scale.
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            spriteRenderer.sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                1f);
        }

        private void SyncTransform()
        {
            transform.position = new Vector3(player.Position.x, player.Position.y + FeetToCentreY, 0f);
        }
    }
}
