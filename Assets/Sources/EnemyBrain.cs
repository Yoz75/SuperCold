using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

namespace SuperCold
{
    [RequireComponent(typeof(Spawner))]
    public class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private float ShotsPerSecond = 1f;
        [SerializeField] private float ShotsPerSecondError = 0.2f;
        [SerializeField] private float MaxShotDistance = 5f;
        [SerializeField] private LayerMask Mask;

        private Spawner BulletSpawner;

        private void Start()
        {
            BulletSpawner = GetComponent<Spawner>();
            StartCoroutine(ShotCoroutine());
        }

        private IEnumerator ShotCoroutine()
        {
            while (true)
            {
                float resultSPS = ShotsPerSecond + ShotsPerSecondError * (Random.value * 2 - 1f);
                
                yield return new WaitForSeconds(1f / resultSPS);

                var hit = Physics2D.Raycast(transform.position, transform.right, MaxShotDistance, Mask.value);

                if(hit.collider != null && hit.collider.CompareTag("Player"))
                {
                    BulletSpawner.Spawn();
                }
            }
        }
    }
}