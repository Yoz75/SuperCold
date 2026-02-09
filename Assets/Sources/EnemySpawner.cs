using CSC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SuperCold
{
    [Serializable] public struct WeightedGameobject : IWeighted
    {
        public GameObject Obj;
        public int Weight_;
        public int Weight => Weight_;
    }

    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Transform Player;
        [SerializeField] private float Cooldown = 1;
        [SerializeField] private float MaxSpawnDistance, MinSpawnDistance;
        [SerializeField] private List<WeightedGameobject> EnemyPrefabs;

        private bool CanSpawn = true;
        private int SpawnedCount = 0;

        private void Start()
        {
            StartCoroutine(SpawnCoroutine());
        }

        private IEnumerator SpawnCoroutine()
        {
            while(true)
            {
                float distance = Vector3.Distance(transform.position, Player.position);

                if(distance < MaxSpawnDistance && distance > MinSpawnDistance)
                {
                    var prefab = WeightedSelect<List<WeightedGameobject>, WeightedGameobject>.SelectRandom(EnemyPrefabs).Obj;

                    var enemy = Instantiate(prefab, transform.position, Quaternion.identity);
                    enemy.GetComponent<Health>().Died.AddListener(() => CanSpawn = true);
                    CanSpawn = false;

                    while(!CanSpawn) yield return null;
                    SpawnedCount++;
                }

                if(SpawnedCount > 0) yield return new WaitForSeconds(Cooldown);
                else yield return null;
            }
        }
    }
}
