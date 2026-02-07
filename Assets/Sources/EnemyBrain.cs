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
        private float Timer = 0;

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
                
                while(Timer < 1)
                {
                    yield return null;
                    Timer += UnityEngine.Time.deltaTime;
                }
                Timer = 0;

                var hit = Physics2D.Raycast(transform.position, transform.right, MaxShotDistance, Mask.value);

                if(hit.collider != null && hit.collider.CompareTag("Player"))
                {
                    BulletSpawner.Spawn();
                }
            }
        }
    }
}