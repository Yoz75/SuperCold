using UnityEngine;

namespace SuperCold
{
    public class BulletsAdder : MonoBehaviour
    {
        private const string GunTag = "Gun";

        public void Add()
        {
            var player = GameObject.FindGameObjectWithTag(GunTag);
            if (player != null)
            {
                var spawner = player.GetComponent<PlayerBulletSpawner>();
                if (spawner != null)
                {
                    spawner.AddBullet();
                }
            }
        }
    }
}