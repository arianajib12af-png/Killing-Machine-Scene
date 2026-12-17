using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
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
        }

        private void Start()
        {
            timer = Tuning.SurvivalDuration;
            spawnTimer = Tuning.EnemySpawnInterval;
        }

        private void Update()
        {
            // Allow pressing R at any time to restart cleanly
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
                return;
            }

            if (gameOver || gameWon)
            {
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
            }
            else if (player != null && player.CurrentHealth <= 0)
            {
                gameOver = true;
            }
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
                if (Application.isPlaying)
                {
                    Destroy(enemy.gameObject);
                }
                else
                {
                    DestroyImmediate(enemy.gameObject);
                }
            }

            SpawnEnemy(new Vector2(-4f, -2f));
            SpawnEnemy(new Vector2(4f, -2f));

            gameOver = false;
            gameWon = false;
        }

        private void SpawnEnemy(Vector2 position)
        {
            var go = new GameObject("Enemy");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = enemySprite ?? GetFallbackEnemySprite();
            sr.sortingOrder = 5;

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

        private void OnGUI()
        {
            // Dark background box for clear readability
            GUI.Box(new Rect(15f, 15f, 340f, 115f), "");

            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 22;
            labelStyle.fontStyle = FontStyle.Bold;

            labelStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(25f, 22f, 320f, 30f), $"Time Left: {Mathf.CeilToInt(timer)}s", labelStyle);

            labelStyle.normal.textColor = Color.cyan;
            int currentHp = player != null ? player.CurrentHealth : 0;
            int maxHp = player != null ? player.MaxHealth : 100;
            GUI.Label(new Rect(25f, 55f, 320f, 30f), $"Health: {currentHp}/{maxHp}", labelStyle);

            bool rapid = player != null && player.IsRapidFire;
            labelStyle.normal.textColor = rapid ? Color.green : Color.yellow;
            string weaponMode = rapid ? "Weapon: Rapid Fire" : "Weapon: Single Shot";
            GUI.Label(new Rect(25f, 88f, 320f, 30f), weaponMode, labelStyle);

            if (gameOver || gameWon)
            {
                GUI.Box(new Rect(Screen.width / 2f - 280f, Screen.height / 2f - 60f, 560f, 120f), "");
                GUIStyle endStyle = new GUIStyle(GUI.skin.label);
                endStyle.fontSize = 36;
                endStyle.fontStyle = FontStyle.Bold;
                endStyle.alignment = TextAnchor.MiddleCenter;
                endStyle.normal.textColor = gameWon ? Color.green : Color.red;

                string endMessage = gameWon ? "YOU WIN!\nPress 'R' to Restart" : "GAME OVER!\nPress 'R' to Restart";
                GUI.Label(new Rect(Screen.width / 2f - 280f, Screen.height / 2f - 60f, 560f, 120f), endMessage, endStyle);
            }
        }
    }
}
