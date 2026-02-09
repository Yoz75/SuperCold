using TMPro;
using UnityEngine;

namespace SuperCold
{
    public class GameTimerUI : MonoBehaviour
    {
        [SerializeField] private GameTimer GameTimer;
        [SerializeField] private TMP_Text Text;

        private void OnGUI()
        {
            Text.text = GameTimer.Value.ToString("0.00");
        }
    }
}