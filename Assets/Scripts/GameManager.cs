using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    // Drives the Killing Machine survival loop: countdown timer, player health
    // display, periodic enemy spawning, win/lose states, and restart on R.
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private PlayerController2D player;
        public PlayerController2D Player { get => player; set => player = value; }
        [SerializeField] private Sprite enemySprite;
        [SerializeField] private Text timerText;
        [SerializeField] private Text healthText;
        [SerializeField] private Text statusText;

        private float timer;
        private float spawnTimer;
        private bool gameOver;
        private bool gameWon;

        public float TimeRemaining => timer;

        private void Awake()
        {
            Instance = this;

            if (player == null)
            {
                player = FindObjectOfType<PlayerController2D>();
            }

            EnsureUI();
        }

        private void Start()
        {
            timer = Tuning.SurvivalDuration;
            spawnTimer = Tuning.EnemySpawnInterval;
            UpdateUI();
        }

        private void Update()
        {
            if (gameOver || gameWon)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    Restart();
                }
                return;
            }

            timer -= Time.deltaTime;
            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0f)
            {
                spawnTimer = Tuning.EnemySpawnInterval;
                SpawnEnemy(GetRandomSpawnPosition());
            }

            if (timer <= 0f)
            {
                timer = 0f;
                gameWon = true;
                ShowStatus("YOU WIN");
            }
            else if (player != null && player.CurrentHealth <= 0)
            {
                gameOver = true;
                ShowStatus("GAME OVER");
            }

            UpdateUI();
        }

        public void Restart()
        {
            timer = Tuning.SurvivalDuration;
            spawnTimer = Tuning.EnemySpawnInterval;

            if (player != null)
            {
                player.Reset();
            }

            var enemies = FindObjectsOfType<EnemyAI2D>();
            foreach (var enemy in enemies)
            {
                Destroy(enemy.gameObject);
            }

            SpawnEnemy(new Vector2(-4f, -2f));
            SpawnEnemy(new Vector2(4f, -2f));

            gameOver = false;
            gameWon = false;
            if (statusText != null)
            {
                statusText.gameObject.SetActive(false);
            }

            UpdateUI();
        }

        private void SpawnEnemy(Vector2 position)
        {
            var go = new GameObject("Enemy");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = enemySprite ?? GetFallbackEnemySprite();
            sr.sortingOrder = 10;

            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;

            var rigidbody = go.AddComponent<Rigidbody2D>();
            rigidbody.bodyType = RigidbodyType2D.Kinematic;

            var ai = go.AddComponent<EnemyAI2D>();
            ai.SetTarget(player?.transform);
        }

        private Sprite GetFallbackEnemySprite()
        {
            var existing = FindObjectOfType<EnemyAI2D>();
            if (existing != null)
            {
                var sr = existing.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    return sr.sprite;
                }
            }
            return null;
        }

        private Vector2 GetRandomSpawnPosition()
        {
            var angle = Random.Range(0f, Mathf.PI * 2f);
            var dist = Random.Range(6f, 9f);
            return new Vector2(Mathf.Cos(angle) * dist, Mathf.Sin(angle) * dist);
        }

        private void EnsureUI()
        {
            var canvasGo = new GameObject("UICanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            if (timerText == null)
            {
                timerText = CreateUIText(canvasGo.transform, "TimerText", new Vector2(0f, 0.45f), TextAnchor.MiddleCenter, 24);
            }
            if (healthText == null)
            {
                healthText = CreateUIText(canvasGo.transform, "HealthText", new Vector2(-0.45f, 0.4f), TextAnchor.MiddleLeft, 24);
            }
            if (statusText == null)
            {
                statusText = CreateUIText(canvasGo.transform, "StatusText", Vector2.zero, TextAnchor.MiddleCenter, 48);
                statusText.gameObject.SetActive(false);
            }
        }

        private Text CreateUIText(Transform parent, string name, Vector2 anchorPosition, TextAnchor anchor, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchorPosition * 100f;
            rect.sizeDelta = new Vector2(400f, 50f);

            var text = go.AddComponent<Text>();
            text.alignment = anchor;
            text.fontSize = fontSize;
            text.color = Color.white;

            return text;
        }

        private void UpdateUI()
        {
            if (timerText != null)
            {
                timerText.text = $"Time: {Mathf.CeilToInt(timer)}s";
            }

            if (healthText != null && player != null)
            {
                healthText.text = $"Health: {player.CurrentHealth}/{player.MaxHealth}";
            }
        }

        private void ShowStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = gameWon ? Color.green : Color.red;
                statusText.gameObject.SetActive(true);
            }
        }
    }
}