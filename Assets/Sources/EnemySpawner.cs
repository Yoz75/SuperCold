using CSC;
using System;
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
        [SerializeField] private float MaxSpawnDistance, MinSpawnDistance;
        [SerializeField] private List<WeightedGameobject> EnemyPrefabs;

        private bool CanSpawn = true;

        private void Update()
        {
            float distance = Vector3.Distance(transform.position, Player.position);

            if (distance < MaxSpawnDistance && distance > MinSpawnDistance && CanSpawn)
            {
                var prefab = WeightedSelect<List<WeightedGameobject>, WeightedGameobject>.SelectRandom(EnemyPrefabs).Obj;

                var enemy = Instantiate(prefab, transform.position, Quaternion.identity);
                enemy.GetComponent<Health>().Died.AddListener(() => CanSpawn = true);
                CanSpawn = false;
            }
        }
    }
}
