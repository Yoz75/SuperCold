using UnityEngine;
using UnityEngine.InputSystem;

namespace SuperCold
{
    public class GunRotator : MonoBehaviour
    {
        [SerializeField] private Camera Camera;
        [SerializeField] private InputActionReference PointerPositionAction;

        void Update()
        {
            var screenPosition = PointerPositionAction.action.ReadValue<Vector2>();
            Vector3 worldPosition = Camera.ScreenToWorldPoint(screenPosition);
            worldPosition.z = transform.position.z;

            Vector2 direction = worldPosition - transform.position;
            float rotationAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
        }
    }
}
