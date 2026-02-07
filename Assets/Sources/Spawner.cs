using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Spawns a prefab when Spawn() called
    /// </summary>
    public class Spawner : MonoBehaviour
    {
        [SerializeField] GameObject SpawnedPrefab;

        public void Spawn()
        {
            var obj = Instantiate(SpawnedPrefab);
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;
        }
    }
}