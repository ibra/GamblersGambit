using UnityEngine;

namespace Casino.Bullets
{
    public class YellowBullet : Bullet
    {
        public bool recursive; 
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private float spreadAngle = 15f;

        private void Start()
        {
            if(recursive)
                return;
            
            SpawnSideBullet(spreadAngle);
            SpawnSideBullet(-spreadAngle);

            if (!jackpot)
                return;

            SpawnSideBullet(spreadAngle * 2f);
            SpawnSideBullet(-spreadAngle * 2f);
            jackpot = false;
        }

        private void SpawnSideBullet(float angle)
        {
            YellowBullet sideBullet = Instantiate(bulletPrefab, transform.position, transform.rotation * Quaternion.Euler(0, 0, angle)).GetComponent<YellowBullet>();
            sideBullet.recursive = true;
            sideBullet.jackpot = false;
            sideBullet.damage = damage;
        }
    }
}
