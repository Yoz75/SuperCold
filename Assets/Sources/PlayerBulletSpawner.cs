using CSC;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SuperCold
{
    [RequireComponent(typeof(Spawner))]
    public class PlayerBulletSpawner : MonoBehaviour
    {
        public int BulletsCount => BulletsCount_;
        [SerializeField] private int BulletsCount_;
        [SerializeField] private InputActionReference SpawnAction;
        [SerializeField] private string NoBulletsLoseReason;

        private int InitBulletsCount;

        public void AddBullet()
        {
            BulletsCount_++;
        }

        private void Start()
        {
            InitBulletsCount = BulletsCount_;
            SpawnAction.action.performed += OnPerformed;
        }

        private void OnPerformed(InputAction.CallbackContext _)
        {
            if(BulletsCount_ > 0)
            {
                GetComponent<Spawner>().Spawn();
                BulletsCount_--;
            }
            else
            {
                SpawnAction.action.performed -= OnPerformed;
                GameState.Instance.Lose(NoBulletsLoseReason);
                BulletsCount_ = InitBulletsCount; //IDK why, but scene state doesn't reloads after re-entering menu
            }
        }
    }
}