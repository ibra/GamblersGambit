using Casino.Bullets;
using Casino.Player;
using UnityEngine;

namespace Casino
{
    public class RouletteBullet : Bullet
    {
        protected override void OnTriggerEnter2D(Collider2D col)
        {
            if (Hit)
                return;

            if (col.TryGetComponent(out PlayerHealth health))
            {
                Hit = true;
                health.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (col.CompareTag("Obstructive"))
            {
                Hit = true;
                Destroy(gameObject);
            }
        }
    }
}
