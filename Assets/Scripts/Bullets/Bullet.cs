using System.Collections.Generic;
using Casino.Enemies;
using UnityEngine;

namespace Casino.Bullets
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] public float damage = 5f;
        [SerializeField] public float speed;

        public bool jackpot;

        protected bool Hit;
        private readonly List<Enemy> _piercedEnemies = new List<Enemy>();

        protected virtual void OnEnable()
        {
            Destroy(gameObject, 5f);
        }

        protected virtual void Update()
        {
            transform.position += transform.up * (speed * Time.deltaTime);
        }

        protected virtual void OnTriggerEnter2D(Collider2D col)
        {
            if (Hit)
                return;

            if (col.TryGetComponent(out Enemy enemy))
            {
                if (jackpot)
                {
                    Pierce(enemy);
                    return;
                }

                Hit = true;
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (col.CompareTag("Obstructive"))
            {
                Hit = true;
                Destroy(gameObject);
            }
        }

        private void Pierce(Enemy enemy)
        {
            if (_piercedEnemies.Contains(enemy))
                return;

            _piercedEnemies.Add(enemy);
            enemy.TakeDamage(damage);
        }
    }
}
