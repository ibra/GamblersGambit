using Casino.Enemies;
using UnityEngine;

namespace Casino.Bullets
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] public float damage = 5f;
        [SerializeField] public float speed;

        protected bool Hit;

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
    }
}
