using UnityEngine;

namespace SuperCold
{
    public class KilledEnemiesCounterUpdater : MonoBehaviour
    {
        private const string EnemiesCounterTag = "KilledEnemiesCounter";

        private KilledEnemiesCounter Counter;

        private void Start()
        {
            //Kostyl!
            Counter = GameObject.FindGameObjectWithTag(EnemiesCounterTag).GetComponent<KilledEnemiesCounter>();
        }

        public void UpdateCounter()
        {
            Counter.Add();
        }
    }
}
