using UnityEngine;

namespace SuperCold
{
    // TODO after jam: rework gun rotators, extract same code to base class (?)
    public class EnemyGunRotator : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private Transform Player;

        private void Start()
        {
            Player = GameObject.FindGameObjectWithTag(PlayerTag).transform;
        }

        void FixedUpdate()
        {
            Rotator.RotateTo(transform, Player.position);
        }
    }
}
