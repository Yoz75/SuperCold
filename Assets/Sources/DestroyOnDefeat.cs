using CSC;
using UnityEngine;

namespace SuperCold
{
    public class DestroyOnDefeat : MonoBehaviour
    {
        private void Start()
        {
            GameState.Instance.StateChanged += (state) =>
            {
                if(state == State.Defeat) Destroy(gameObject);
            };
        }
    }
}