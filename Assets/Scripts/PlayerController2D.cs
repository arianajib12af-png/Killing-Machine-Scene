using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    public class PlayerController2D : MonoBehaviour
    {
        private const float AimForwardOffsetDegrees = -90f;
        private const float RotationSpeedDegreesPerSecond = 360f;
        private const float BulletSpawnOffset = 0.25f;
        private const float BulletVisualScale = 0.1f;

        [SerializeField] private Sprite playerSprite;

        private SpriteRenderer spriteRenderer;
        private Rigidbody2D rb;
        private Vector2 aimDirection = Vector2.up;
        private float fireCooldown;

        private bool isRapidFire;
        private float weaponSwitchTimer;
        [SerializeField] private Text weaponModeText;

        public int MaxHealth => Tuning.PlayerMaxHealth;
        public int CurrentHealth { get; set; }

        public void TakeDamage(int amount)
        {
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        }

        public void Reset()
        {
            CurrentHealth = MaxHealth;
            if (rb != null)
            {
                rb.position = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
            }
            transform.position = Vector3.zero;
        }

        private void Awake()
        {
            CurrentHealth = MaxHealth;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (playerSprite != null)
            {
                spriteRenderer.sprite = playerSprite;
            }

            var collider = GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<BoxCollider2D>();
            }
            collider.isTrigger = false;

            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            if (weaponModeText == null)
            {
                var canvasGo = new GameObject("WeaponModeCanvas");
                var canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
                weaponModeText = CreateWeaponModeText(canvasGo.transform);
            }
            UpdateWeaponModeText();
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            AimAtMouse(dt);
            HandleShooting(dt);
            UpdateWeaponMode(dt);
        }

        private void FixedUpdate()
        {
            Vector2 input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical"));

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            if (rb != null)
            {
                rb.linearVelocity = input * Tuning.PlayerSpeed;
            }
        }

        private void AimAtMouse(float dt)
        {
            if (Camera.main == null)
            {
                return;
            }

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = transform.position.z;

            Vector2 toMouse = (Vector2)(mouseWorld - transform.position);
            if (toMouse.sqrMagnitude > 0.0001f)
            {
                aimDirection = toMouse.normalized;
            }

            float targetAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg + AimForwardOffsetDegrees;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                RotationSpeedDegreesPerSecond * dt);
        }

        private void HandleShooting(float dt)
        {
            fireCooldown -= dt;
            if (fireCooldown > 0f || !Input.GetMouseButton(0))
            {
                return;
            }

            fireCooldown = isRapidFire ? Tuning.FireRate / Tuning.RapidFireMultiplier : Tuning.FireRate;
            SpawnBullet(aimDirection);

            if (SoundManager.Instance != null)
            {
                if (isRapidFire)
                    SoundManager.Instance.PlayRapidShot();
                else
                    SoundManager.Instance.PlaySingleShot();
            }
        }

        private void SpawnBullet(Vector2 direction)
        {
            Vector3 spawnPosition = transform.position + (Vector3)(aimDirection * BulletSpawnOffset);

            var bulletGo = new GameObject("Bullet");
            bulletGo.transform.position = spawnPosition;
            bulletGo.transform.localScale = Vector3.one * BulletVisualScale;

            var renderer = bulletGo.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateWhiteSprite();
            renderer.color = isRapidFire ? Color.green : Color.yellow;

            var bullet = bulletGo.AddComponent<Bullet>();
            bullet.Fire(direction, Tuning.BulletSpeed);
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

        private void UpdateWeaponMode(float dt)
        {
            weaponSwitchTimer -= dt;
            if (weaponSwitchTimer <= 0f)
            {
                weaponSwitchTimer = Tuning.WeaponSwitchInterval;
                isRapidFire = !isRapidFire;
                UpdateWeaponModeText();
            }
        }

        private void UpdateWeaponModeText()
        {
            if (weaponModeText != null)
            {
                weaponModeText.text = isRapidFire ? "Weapon: Rapid Fire" : "Weapon: Single Shot";
            }
        }

        private Text CreateWeaponModeText(Transform parent)
        {
            var go = new GameObject("WeaponModeText");
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(20f, -20f);
            rect.sizeDelta = new Vector2(500f, 60f);

            var text = go.AddComponent<Text>();
            text.alignment = TextAnchor.UpperLeft;
            text.fontSize = 32;
            text.color = Color.white;

            return text;
        }
    }
}
