using TMPro;
using UnityEngine;

namespace SuperCold
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text Text;
        [SerializeField] private Health Health;

        private void OnGUI()
        {
            Text.text = Health.Value.ToString();
        }
    }
}