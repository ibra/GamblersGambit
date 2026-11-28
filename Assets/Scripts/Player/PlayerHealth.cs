using System.Collections;
using Casino.General;
using UnityEngine;
using UnityEngine.UI;

namespace Casino.Player
{


    public class PlayerHealth : MonoBehaviour
    {
        private float _health;
        private float _healthWheelTimer;
        private Camera _camera;
        private RectTransform _healthWheel;
        private Image _healthWheelBackground;
        private SpriteRenderer[] _spriteRenderers;

        [SerializeField] private Image healthBar;
        [SerializeField] private float maxHealth = 30f;
        [SerializeField] private AudioSource damageSound;
        [SerializeField] private GameObject gameOverScreen;

        [Header("Health Wheel")]
        [SerializeField] private Vector2 healthWheelOffset = new Vector2(0.55f, 0.6f);
        [SerializeField] private float healthDrainSpeed = 1.2f;
        [SerializeField] private float healthWheelShowTime = 2f;
        [SerializeField] private float healthWheelFadeSpeed = 4f;

        [Header("Damage Flash")]
        [SerializeField] private Color damageColor = new Color(1f, 0.35f, 0.35f);
        [SerializeField] private float damageFlashTime = 0.12f;

        private void Awake()
        {
            _camera = Camera.main;
            _healthWheel = (RectTransform)healthBar.transform.parent;
            _healthWheelBackground = _healthWheel.GetComponent<Image>();
            _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        private void Start()
        {
            _health = maxHealth;
            healthBar.fillAmount = _health / maxHealth;
            SetHealthWheelAlpha(0f);
        }

        private void Update()
        {
            healthBar.fillAmount = Mathf.MoveTowards(healthBar.fillAmount, _health / maxHealth, healthDrainSpeed * Time.unscaledDeltaTime);
            UpdateHealthWheelVisibility();
        }

        private void LateUpdate()
        {
            _healthWheel.position = _camera.WorldToScreenPoint(transform.position + (Vector3)healthWheelOffset);
        }

        private void UpdateHealthWheelVisibility()
        {
            _healthWheelTimer -= Time.unscaledDeltaTime;

            float alpha = _healthWheelTimer > 0f ? 1f : 0f;
            SetHealthWheelAlpha(Mathf.MoveTowards(healthBar.color.a, alpha, healthWheelFadeSpeed * Time.unscaledDeltaTime));
        }

        private void SetHealthWheelAlpha(float alpha)
        {
            healthBar.color = new Color(1f, 1f, 1f, alpha);
            _healthWheelBackground.color = new Color(1f, 1f, 1f, alpha);
        }

        public void TakeDamage(float damage)
        {
            if (_health <= 0)
                return;

            _health -= damage;
            _healthWheelTimer = healthWheelShowTime;
            if(!damageSound.isPlaying)
                damageSound.Play();
            CameraShake.Shake(0.2f, 0.1f);
            StartCoroutine(DamageFlash());
            if (_health <= 0)
                Die();
        }

        private IEnumerator DamageFlash()
        {
            foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
                spriteRenderer.color = damageColor;

            yield return new WaitForSecondsRealtime(damageFlashTime);

            foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
                spriteRenderer.color = Color.white;
        }

        private void Die()
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
