using CSC;
using TMPro;
using UnityEngine;

namespace SuperCold
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject UIPanel;
        [SerializeField] private KilledEnemiesCounter EnemiesCounter; 
        [SerializeField] private TMP_Text GameOverReason, EnemiesCounterText;

        private void Start()
        {
            UIPanel.SetActive(false);
            GameState.Instance.StateChanged += (state) =>
            { 
                if (state == State.Defeat)
                {
                    UIPanel.SetActive(true);
                    GameOverReason.text = GameState.Instance.CauseOfLose;
                    EnemiesCounterText.text = EnemiesCounter.Count.ToString();
                }
            };
        }
    }
}