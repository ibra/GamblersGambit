using System.Collections.Generic;
using Casino.Enemies;
using UnityEngine;

namespace Casino.Bullets
{
    public class BlueBullet : Bullet
    {
        [SerializeField] private float splashRadius = 1.5f;
        [SerializeField] private GameObject blueExplosion;

        protected override void OnTriggerEnter2D(Collider2D col)
        {
            if (Hit)
                return;

            if (col.TryGetComponent(out Enemy _) || col.CompareTag("Obstructive"))
            {
                Hit = true;
                DoSplashDamage();
                Destroy(gameObject);
            }
        }

        private void DoSplashDamage()
        {
            GameObject explosion = Instantiate(blueExplosion, transform.position, Quaternion.identity);
            Destroy(explosion, 0.8f);

            // enemies can have more than one collider, each enemy only takes the splash once
            List<Enemy> damagedEnemies = new List<Enemy>();
            Collider2D[] collidedObjects = Physics2D.OverlapCircleAll(transform.position, splashRadius);
            foreach (Collider2D collider in collidedObjects)
            {
                if (collider.TryGetComponent(out Enemy splashEnemy) && !damagedEnemies.Contains(splashEnemy))
                {
                    damagedEnemies.Add(splashEnemy);
                    splashEnemy.TakeDamage(damage);
                }
            }
        }
    }
}
