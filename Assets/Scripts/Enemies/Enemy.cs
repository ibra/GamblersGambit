using System;
using Casino.Audio;
using UnityEngine;

namespace Casino.Enemies
{
    public class Enemy : MonoBehaviour
    {
        protected float Health;
        protected GameObject Player;
        
        [SerializeField] protected float damage;
        [SerializeField] protected float maxHealth;
        [SerializeField] protected AudioClip hitSound;
        [SerializeField] protected AudioClip deathSound;

        protected virtual void Awake()
        {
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
                Die();
            else
                AudioManager.PlaySound(hitSound);
        }
    }
}
