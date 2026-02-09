using CSC;
using UnityEngine;

namespace SuperCold
{
    public class GameTimer : MonoBehaviour
    {
        public float Value => Value_;
        [SerializeField] private float Value_ = 60f;
        [SerializeField] private string LoseReason;

        private void Update()
        {
            Value_ -= Time.deltaTime;
            if(Value_ <= 0)
            {
                GameState.Instance.Lose(LoseReason);
            }
        }
    }
}