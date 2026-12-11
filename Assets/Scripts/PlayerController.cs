using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    // MonoBehaviour: reads input, drives Player, moves the transform.
    public class PlayerController : MonoBehaviour
    {
        private const float FeetToCentreY = 0.24f;
        private static readonly string[] PlatformNames = { "Platform1", "Platform2", "Platform3" };

        private Player player;
        private SpriteRenderer spriteRenderer;
        private Sprite whiteSprite;

        private void Awake()
        {
            // Transform position is the box centre; Player.Position is the feet.
            player = new Player(transform.position - new Vector3(0f, FeetToCentreY, 0f));
            player.Platforms = LoadPlatforms();
            whiteSprite = CreateWhiteSprite();
            EnsureSprite();
            EnsurePlatformSprites();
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

        // Reads the platform GameObjects authored in the scene and converts their
        // centre-position transforms into the left/top Platform data Player uses.
        private List<Platform> LoadPlatforms()
        {
            var platforms = new List<Platform>();
            foreach (var name in PlatformNames)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    continue;
                }

                var t = go.transform;
                // Transform position is the sprite centre; Platform is defined by left edge / top.
                float left = t.position.x - Tuning.PlatformWidth * 0.5f;
                float top = t.position.y + Tuning.PlatformHeight * 0.5f;
                platforms.Add(new Platform(left, top));
            }

            return platforms;
        }

        private Sprite CreateWhiteSprite()
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                1f);
        }

        private void EnsureSprite()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = whiteSprite;
        }

        private void EnsurePlatformSprites()
        {
            foreach (var name in PlatformNames)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    continue;
                }

                var renderer = go.GetComponent<SpriteRenderer>();
                if (renderer == null)
                {
                    renderer = go.AddComponent<SpriteRenderer>();
                }

                renderer.sprite = whiteSprite;
            }
        }

        private void SyncTransform()
        {
            transform.position = new Vector3(player.Position.x, player.Position.y + FeetToCentreY, 0f);
        }
    }
}
