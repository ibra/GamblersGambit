using Casino.General;
using UnityEngine;
using UnityEngine.UI;

namespace Casino.Player
{

    
    public class PlayerHealth : MonoBehaviour
    {
        private float _health;
    
        [SerializeField] private Image healthBar;
        [SerializeField] private float maxHealth = 30f;
        [SerializeField] private AudioSource damageSound;
        [SerializeField] private GameObject gameOverScreen;
        
        private void Start()
        {
            _health = maxHealth;
            healthBar.fillAmount = _health / maxHealth;
        }
        

        public void TakeDamage(float damage)
        {
            if (_health <= 0)
                return;

            _health -= damage;
            if(!damageSound.isPlaying)
                damageSound.Play();
            CameraShake.Shake(0.2f, 0.1f);
            healthBar.fillAmount = _health / maxHealth;
            if (_health <= 0)
                Die();
        }

        private void Die()
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
