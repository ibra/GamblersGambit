using UnityEngine;

namespace Casino.Bullets
{
    public class YellowBullet : Bullet
    {
        public bool recursive; 
        [SerializeField] private GameObject bulletPrefab;

        private void Start()
        {
            if(recursive)
                return;
            
            SpawnSideBullet(35f);
            SpawnSideBullet(-35f);
        }

        private void SpawnSideBullet(float angle)
        {
            // spread is relative to the direction this bullet was fired in
            YellowBullet sideBullet = Instantiate(bulletPrefab, transform.position, transform.rotation * Quaternion.Euler(0, 0, angle)).GetComponent<YellowBullet>();
            sideBullet.recursive = true;
            sideBullet.damage = damage;
        }
    }
}
