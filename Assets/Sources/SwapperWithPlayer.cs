using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Swaps gameobject and player
    /// </summary>
    public class SwapperWithPlayer : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        private Transform Player;

        private void Start()
        {
            Player = GameObject.FindGameObjectWithTag(PlayerTag).transform;
        }

        public void Swap()
        {
            var temp = Player.position;
            Player.position = transform.position;
            transform.position = temp;
        }
    }
}