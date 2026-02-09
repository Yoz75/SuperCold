using TMPro;
using UnityEngine;

namespace SuperCold
{
    public class BulletsUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text Text;
        [SerializeField] private PlayerBulletSpawner Spawner;

        private void OnGUI()
        {
            Text.text = Spawner.BulletsCount.ToString();
        }
    }
}