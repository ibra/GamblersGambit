using System;
using System.Collections;
using Casino.Audio;
using UnityEngine;

namespace Casino.Enemies
{
    public class Enemy : MonoBehaviour
    {
        protected float Health;
        protected GameObject Player;
        private SpriteRenderer _spriteRenderer;

        [SerializeField] protected float damage;
        [SerializeField] protected float maxHealth;
        [SerializeField] protected AudioClip hitSound;
        [SerializeField] protected AudioClip deathSound;
        [SerializeField] protected Color hitColor = new Color(1f, 0.45f, 0.45f);

        protected virtual void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            Health = maxHealth;
        }

        protected virtual void Start()
        {
            Player = GameObject.FindWithTag("Player");
            EnemyManager.Enemies.Add(this);
        }

        public virtual void Die()
        {
            AudioManager.PlaySound(deathSound);
            EnemyManager.Enemies.Remove(this);
            Destroy(gameObject);
        }

        public virtual void TakeDamage(float damage)
        {
            if (Health <= 0)
                return;

            Health -= damage;
            if(Health <= 0)
            {
                Die();
            }
            else
            {
                AudioManager.PlaySound(hitSound);
                StartCoroutine(HitFlash());
            }
        }

        private IEnumerator HitFlash()
        {
            _spriteRenderer.color = hitColor;
            yield return new WaitForSeconds(0.08f);
            _spriteRenderer.color = Color.white;
        }
    }
}
